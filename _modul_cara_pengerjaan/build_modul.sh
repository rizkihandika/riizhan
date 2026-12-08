#!/usr/bin/env bash
# Gabungkan semua bab menjadi satu PDF: Modul_Cara_Pengerjaan_UTS.pdf
set -euo pipefail
cd "$(dirname "$0")"
tmp="$(mktemp -d)"
{
  cat <<'FM'
---
title: "Cara Pengerjaan Tugas UTS"
subtitle: "Panduan langkah demi langkah untuk 6 mata kuliah"
matkul: "Pemrograman Visual · Arsitektur dan Organisasi Komputer · Pemrograman Dasar · Aljabar Linier · Algoritma dan Pemrograman · PTKI"
semester: "Informatika PJJ UNSIA · Semester Ganjil 2026/2027"
sumber: "Disusun berdasarkan soal, RPS, dan lembar jawaban di repo"
toc: true
---
FM
  for f in bab_*.md; do printf '\n\n'; cat "$f"; done
} > "$tmp/modul.md"
python3 ../_modul_tools/build.py "$tmp/modul.md" Modul_Cara_Pengerjaan_UTS.pdf
rm -rf "$tmp"
