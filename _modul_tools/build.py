#!/usr/bin/env python3
"""Bangun modul PDF dari Markdown.
Pakai: python3 build.py <modul.md> <keluaran.pdf>
- Markdown (pandoc) dengan YAML front matter: title, subtitle, matkul, kode, semester, dosen.
- Rumus: $...$ / $$...$$ (dirender MathML oleh Chromium).
- Diagram graphviz: blok ```dot ... ``` otomatis dirender jadi SVG.
- Kotak khusus: ::: catatan / prasyarat / contoh / latihan / ringkasan / peringatan
"""
import os, re, subprocess, sys, tempfile, html

HERE = os.path.dirname(os.path.abspath(__file__))

def render_dot(md):
    def rep(m):
        src = m.group(2)
        cap = (m.group(1) or "").strip()
        try:
            svg = subprocess.run(["dot", "-Tsvg"], input=src.encode(), capture_output=True, check=True).stdout.decode()
        except subprocess.CalledProcessError as e:
            sys.exit("Graphviz error:\n" + e.stderr.decode() + "\n--- sumber ---\n" + src)
        svg = svg[svg.find("<svg"):]
        svg = re.sub(r'<!--.*?-->', '', svg, flags=re.S)
        svg = re.sub(r'\n\s*\n', '\n', svg)
        capt = f"<figcaption>{html.escape(cap)}</figcaption>" if cap else ""
        return f'\n<figure class="dot">\n{svg}\n{capt}</figure>\n'
    return re.sub(r'^```dot(?:[ \t]+"?([^"\n]*)"?)?\n(.*?)^```[ \t]*$', rep, md, flags=re.S | re.M)

def main():
    src, out = sys.argv[1], sys.argv[2]
    md = open(src, encoding="utf-8").read()
    md = render_dot(md)
    meta = {}
    fm = re.match(r'^---\n(.*?)\n---\n', md, re.S)
    if fm:
        for line in fm.group(1).splitlines():
            if ":" in line:
                k, v = line.split(":", 1); meta[k.strip()] = v.strip().strip('"')
    with tempfile.TemporaryDirectory() as td:
        mdp = os.path.join(td, "in.md"); open(mdp, "w", encoding="utf-8").write(md)
        tpl = os.path.join(td, "tpl.html")
        open(tpl, "w", encoding="utf-8").write("""<!DOCTYPE html><html lang="id"><head><meta charset="utf-8"><title>$title$</title>
<style>$css$</style></head><body>
<section class="sampul"><div class="label">MODUL BELAJAR</div><div class="judul">$title$</div>
<div class="sub">$subtitle$</div><div class="garis"></div>
<div class="meta">$if(matkul)$$matkul$<br>$endif$$if(kode)$$kode$<br>$endif$$if(dosen)$Dosen: $dosen$<br>$endif$$if(semester)$$semester$<br>$endif$$if(sumber)$<span style="font-size:9.5pt;color:#777">$sumber$</span>$endif$</div></section>
$if(table-of-contents)$<nav id="TOC">$table-of-contents$</nav>$endif$
$body$
</body></html>""")
        css = open(os.path.join(HERE, "modul.css"), encoding="utf-8").read()
        htmlp = os.path.join(td, "out.html")
        cmd = ["pandoc", mdp, "-f", "markdown+tex_math_dollars+fenced_divs+pipe_tables+grid_tables+raw_html",
               "-t", "html5", "--mathml", "--toc", "--toc-depth=2", "--template", tpl,
               "-V", "css=" + css, "-o", htmlp]
        subprocess.run(cmd, check=True)
        js = f"""
const {{ chromium }} = require('playwright');
(async () => {{
  const b = await chromium.launch();
  const p = await b.newPage();
  await p.goto('file://{htmlp}', {{waitUntil: 'load'}});
  await p.pdf({{ path: {out!r}, format: 'A4', printBackground: true, displayHeaderFooter: true,
    headerTemplate: '<div></div>',
    footerTemplate: '<div style="font-size:8px;width:100%;text-align:center;color:#888;font-family:sans-serif">{html.escape(meta.get("title",""))} — <span class="pageNumber"></span>/<span class="totalPages"></span></div>',
    margin: {{ top: '18mm', bottom: '18mm', left: '17mm', right: '17mm' }} }});
  await b.close();
}})();"""
        jsp = os.path.join(td, "r.js"); open(jsp, "w").write(js)
        env = dict(os.environ, NODE_PATH=subprocess.run(["npm", "root", "-g"], capture_output=True, text=True).stdout.strip())
        subprocess.run(["node", jsp], check=True, env=env)
    print("OK ->", out)

if __name__ == "__main__":
    main()
