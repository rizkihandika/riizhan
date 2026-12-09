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

Soal Ganjil no 4–5 setelah substitusi (cek ulang saat sesi):
- No 4: A = [[2, −5, 6], [8, −7, −10], [1, 8, 3]], B = [[−6, 4, 8], [−6, 12, 10], [7, −15, −1]] → Aᵀ − B
- No 5: A = [[2, −5, 6], [1, −7, −10], [8, 7, 9]] → det A (minor–kofaktor)

## Ringkasan soal (disalin dari PDF, sudah dicek dengan gambar)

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

## Pertanyaan terbuka
- Tidak ada.

## Status
- [x] Bahan disalin, soal ditranskrip, rencana dibuat
- [x] Dapat NIM + set soal (X = 6, Y = 1, set Ganjil)
- [ ] Hitung & verifikasi no 1–5
- [ ] Lembar jawaban `.docx` (≤ 2 halaman)
- [ ] Ekspor PDF

## Tugas mahasiswa
1. Isi identitas, ekspor PDF dengan nama `Nama_NIM_jenis soal`, unggah ke LMS.

## Modul belajar
- `Modul_AljabarLinier.pdf` (sumber `modul/Modul_AljabarLinier.md`): modul berbasis RPS, fokus sesi 1–7 + prasyarat + gambaran sesi 9–15. Dibuat 9 Des 2026; tidak berisi jawaban soal UTS.
