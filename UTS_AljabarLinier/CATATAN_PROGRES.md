# Catatan Progres – UTS Aljabar Linier (ALIN)

Catatan ini dipakai agar pengerjaan bisa dilanjutkan di sesi baru. Hanya untuk mata kuliah ini.

## Info ujian
- Dosen: Ir. Endah Tri Esthi H., MMSI · Kelas IF102 · Sifat: Essay
- Waktu: 7 Des 2026 08.00 s/d **20 Des 2026 23.59 WIB**
- Aturan penting:
  - Isi identitas pada "Lembar Jawaban UTS yang tersedia".
  - **Maksimal 2 halaman**, huruf **Times New Roman 12 pt**, **spasi 1,0**, format **PDF**.
  - Nama file: `Nama_NIM_jenis soal` (contoh `Fesa_123_ganjil`).

## Bahan
- `bahan/Soal_UTS_ALIN.pdf` – soal (2 set: **Ganjil** hal. 1, **Genap** hal. 2)
- `bahan/RPS_ALIN.docx` – RPS (ref.: Suryadi & Harini; Sutojo dkk. *Teori dan Aplikasi Aljabar Linier dan Matriks*)

## X dan Y dari NIM
Kotak NIM di soal ada 12; **X = kotak ke-11 (kuning)**, **Y = kotak ke-12 (hijau)** = dua digit terakhir NIM.

**NIM: 250401010361** (12 digit, pas 12 kotak; diberikan pengguna 8 Des 2026)
→ **X = 6, Y = 1, X + Y = 7** · digit terakhir 1 (ganjil) → kerjakan **set Ganjil**.
→ NIM diisi di lembar jawaban & nama file; **nama tetap dikosongkan**.

Soal Ganjil no 4–5 setelah substitusi (sudah dicek ulang 8 Des 2026):
- No 4: A = [[2, −5, 6], [8, −7, −10], [1, 8, 3]], B = [[−6, 4, 8], [−6, 12, 10], [7, −15, −1]] → Aᵀ − B
- No 5: A = [[2, −5, 6], [1, −7, −10], [8, 7, 9]] → det A (minor–kofaktor)

## Ringkasan soal (disalin dari PDF, sudah dicek dengan gambar)

> 8 Des 2026: transkrip set Ganjil dicek ulang angka per angka dengan render PDF hal. 1 (150 & 300 dpi),
> termasuk notasi no 2 `B₃⁽²⁾₂⁽⁻³⁾` → **cocok, tidak ada perbedaan**.

### Set Ganjil
1. A = [[1, 1], [−1, 1]], B = [[1, 0], [0, 1]] → (A+B)(A−B) − (A−B)(A+B)
2. Transformasi linier B₃⁽²⁾₂⁽⁻³⁾ pada A = [[2, −1, 3], [1, 4, −2], [−3, 2, 5]]
3. A = [[1,2,3],[6,4,3],[2,5,4]], B = [[3,5,2],[4,3,3],[5,4,4]], C = [[4,2,1],[3,2,1],[4,1,1]] → det(AB + C), minor–kofaktor
4. A = [[2, −5, X], [8, −7, −10], [Y, 8, 3]], B = [[−X, 4, 8], [−6, 12, 10], [7, −15, −Y]] → Aᵀ − B
5. det A, minor–kofaktor, A = [[2, −5, X], [Y, −7, −10], [8, X+Y, 9]]

### Set Genap
1. A = [[2, 1], [−1, 2]], B = [[1, 0], [0, 1]] → (A+B)(A−B) − (A−B)(A+B)
2. Transformasi linier B₃⁽²⁾₂⁽⁻³⁾ pada A = [[3, 2, −1], [−2, 5, 1], [4, −3, 2]]
3. A = [[1,2,3],[6,4,1],[2,5,4]], B = [[3,5,2],[4,2,3],[5,4,4]], C = [[4,2,1],[3,3,1],[4,1,1]] → det(AB + C), minor–kofaktor
4. det A, minor–kofaktor, A = [[2, −5, X], [Y, −6, −10], [7, X+Y, 9]]
5. A = [[2, 5, X], [8, −7, −18], [Y, 8, 3]], B = [[−X, 4, 8], [−6, 12, 10], [7, −14, −Y]] → Aᵀ − B

## Peta ke RPS
| Soal | Materi RPS |
|---|---|
| Operasi matriks (no 1), transpose (Aᵀ − B) | Sesi 3: definisi & operasi matriks, transpose |
| Transformasi elementer (no 2) | Sesi 5: transformasi elementer baris/kolom |
| Determinan minor–kofaktor (no 3, det A) | Sesi 7: determinan orde 2–3, minor/kofaktor, ekspansi Laplace |

## Rencana jawaban
- Output: `Jawaban_UTS_ALIN_ganjil.docx` → PDF `<Nama>_250401010361_ganjil.pdf` (nama diisi mahasiswa).
- Langkah ringkas tapi lengkap (karena dinilai cara), muat **≤ 2 halaman**, TNR 12, spasi 1.
- Semua hasil dihitung ulang dengan skrip Python (pecahan eksak) sebelum ditulis.
- No 3: hitung AB dulu, lalu AB + C, lalu ekspansi kofaktor baris 1.
- Cek panjang halaman dengan konversi ke PDF (LibreOffice) sebelum selesai.

## Keputusan / asumsi (disetujui pengguna, 8 Des 2026)
- Notasi **B₃⁽²⁾₂⁽⁻³⁾** dipakai arti default: dua operasi baris elementer berurutan —
  B₃⁽²⁾ = baris ke-3 dikali 2, lalu B₂⁽⁻³⁾ = baris ke-2 dikali −3. Asumsi ditulis satu kalimat di jawaban.
- Set soal ditentukan dari **digit terakhir NIM**: ganjil → set Ganjil, genap → set Genap
  (kecuali dosen menetapkan lain).
- Tidak ada template dari LMS → buat **lembar jawaban sederhana**: kop (Mata Kuliah, Kelas, Dosen,
  Nama: …, NIM: …, Jenis soal), lalu jawaban per nomor.
- Nama dikosongkan, diisi sendiri. NIM tetap dibutuhkan untuk menghitung X dan Y.

### Keputusan tambahan (diputuskan agen, 8 Des 2026 – pengguna minta agen memutuskan sendiri bila ragu)
- Matriks ditulis dengan **tabel kecil tanpa border** (kurung siku/garis det dari border sel), bukan persamaan
  OMML, supaya semua teks tetap Times New Roman 12 dan tampil sama di Word maupun LibreOffice.
- Determinan no 3 & no 5 dengan **ekspansi kofaktor baris ke-1** (M₁₁, M₁₂, M₁₃ → C₁₁, C₁₂, C₁₃).
- No 1 ditulis sampai entri perkalian 2×2; no 3 entri AB ditulis lengkap (mis. 1·3 + 2·4 + 3·5).
- **Pemisah halaman** dipasang sebelum no 3 (hal. 1 = kop + no 1–2, hal. 2 = no 3–5) agar tidak ada nomor
  terpotong antarhalaman; kedua halaman masih punya sisa ruang (aman bila nama panjang).
- Pemisah antar-tabel = paragraf kosong 12 pt dengan tinggi baris kecil (exact 2–3 pt), hanya untuk jarak.

## Pertanyaan terbuka
- Tidak ada.

## Status
- [x] Bahan disalin, soal ditranskrip, rencana dibuat
- [x] Dapat NIM + set soal (X = 6, Y = 1, set Ganjil)
- [x] Hitung & verifikasi no 1–5 (skrip sympy, eksak; det kofaktor = det sympy)
- [x] Lembar jawaban `Jawaban_UTS_ALIN_ganjil.docx` (A4, margin 2 cm, TNR 12, spasi 1,0; lolos validasi OOXML)
- [x] Cek PDF hasil konversi LibreOffice: **2 halaman** (uji nama panjang + pemisah setinggi 1 baris: tetap 2 halaman)
- [ ] PDF final (menunggu nama diisi mahasiswa)

## Hasil akhir (X = 6, Y = 1)
1. (A+B)(A−B) − (A−B)(A+B) = [[−1, 2], [−2, −1]] − [[−1, 2], [−2, −1]] = **[[0, 0], [0, 0]]** (matriks nol; B = I)
2. B₃⁽²⁾ → [[2, −1, 3], [1, 4, −2], [−6, 4, 10]]; lalu B₂⁽⁻³⁾ → **[[2, −1, 3], [−3, −12, 6], [−6, 4, 10]]**
3. AB = [[26, 23, 20], [49, 54, 36], [46, 41, 35]]; AB + C = [[30, 25, 21], [52, 56, 37], [50, 42, 36]];
   M₁₁ = 462, M₁₂ = 22, M₁₃ = −616 → C₁₁ = 462, C₁₂ = −22, C₁₃ = −616;
   det = 13860 − 550 − 12936 = **374**
4. Aᵀ = [[2, 8, 1], [−5, −7, 8], [6, −10, 3]]; Aᵀ − B = **[[8, 4, −7], [1, −19, −2], [−1, 5, 4]]**
5. A = [[2, −5, 6], [1, −7, −10], [8, 7, 9]]; M₁₁ = 7, M₁₂ = 89, M₁₃ = 63 → C₁₁ = 7, C₁₂ = −89, C₁₃ = 63;
   det A = 14 + 445 + 378 = **837**

## Tugas mahasiswa
1. Buka `Jawaban_UTS_ALIN_ganjil.docx`, isi **Nama** (ganti titik-titik di kop). NIM & jenis soal sudah terisi.
2. Ekspor ke PDF dengan nama **`<Nama>_250401010361_ganjil.pdf`** (contoh format dosen: `Fesa_123_ganjil`).
3. Cek PDF **masih ≤ 2 halaman** setelah nama diisi, dan matriks tampil rapi (huruf TNR 12, spasi 1,0).
4. Unggah PDF ke LMS sebelum **20 Des 2026 23.59 WIB**, lalu pastikan file yang terunggah benar.

## Review (8 Des 2026)
Hasil review independen: **tidak ada temuan yang perlu diperbaiki**; lembar jawaban tidak diubah.
- **X, Y & set soal:** kotak NIM di soal = 12, X = kotak ke-11 (kuning) = 6, Y = kotak ke-12 (hijau) = 1 → cocok.
  Soal tidak menulis aturan pemilihan set Ganjil/Genap; tetap dipakai keputusan digit terakhir NIM (1 → Ganjil).
- **Transkrip soal:** dibandingkan dengan render PDF hal. 1 → no 1–5 set Ganjil cocok angka per angka (X, Y tersubstitusi benar).
- **Perhitungan:** semua dihitung ulang dengan sympy (eksak), termasuk langkah antara (entri perkalian no 1 & AB no 3,
  hasil B₃⁽²⁾ dan B₂⁽⁻³⁾, M₁₁–M₁₃, C₁₁–C₁₃, Aᵀ dan selisih per entri no 4) → semua benar
  (no 1 = O, no 3 = 374, no 5 = 837).
- **RPS:** metode sesuai sesi 3 (operasi & transpose), sesi 5 (OBE), sesi 7 (determinan minor–kofaktor); ringkas.
- **Format:** A4, margin 2 cm, semua run TNR 12 pt, spasi tunggal (hanya paragraf pemisah antar-tabel exact 2–3 pt);
  PDF LibreOffice = **2 halaman**, kedua halaman dicek visual (matriks & superskrip terbaca, tidak terpotong).
  Kop lengkap & konsisten; nama file kumpul tetap `<Nama>_250401010361_ganjil.pdf`.
- Catatan: tafsiran notasi B₃⁽²⁾₂⁽⁻³⁾ tetap sesuai keputusan yang disetujui pengguna (asumsi ditulis di jawaban).
- Status & tugas mahasiswa tidak berubah.
