# Project Plan: RichieRich

## Informasi Aplikasi
- **Nama Aplikasi:** RichieRich
- **Jenis Aplikasi:** Aplikasi pencatat tabungan rutin (DCA) berbasis CLI interaktif dengan perintah satu baris
- **Bahasa Pemrograman:** C# (.NET SDK, pendekatan OOP)

## Permasalahan, Target Pengguna, dan Tujuan
**Permasalahan:**
Banyak mahasiswa dan pemula kesulitan menabung secara konsisten karena alokasi dana untuk berbagai tujuan masih tercampur, target tidak tercatat dengan jelas, dan nominal setoran rutin sering berubah-ubah.

**Target Pengguna:**
Mahasiswa dan pengguna laptop yang terbiasa bekerja di terminal serta membutuhkan pencatat tabungan rutin yang cepat, ringan, dan berjalan secara offline.

**Tujuan Aplikasi:**
Menyediakan aplikasi terminal interaktif berbasis perintah satu baris untuk mengelola saldo dompet alokasi, membuat rencana target tabungan pada enam kategori terstandar dengan nama unik dan nominal setor rutin tetap, memotong saldo otomatis saat menabung (menyesuaikan sisa target), memantau daftar rencana (belum tercapai maupun seluruh rencana), mencari dan menghapus rencana, melihat ringkasan progres, mengekspor riwayat setoran ke CSV, mengelola sesi melalui perintah bantuan dan keluar, serta menyimpan data secara permanen di perangkat lokal.

## Metode SDLC
**Metode yang dipilih:** Waterfall.

**Alasan pemilihan:**
Lingkup fitur RichieRich terfokus, sudah jelas sejak awal, dan tidak ada perubahan kebutuhan dari klien di tengah pengerjaan. Dengan Waterfall, tim dapat menyelesaikan perencanaan, spesifikasi kebutuhan, use case, dan rancangan kelas OOP secara berurutan sebelum masuk ke tahap penulisan kode C# dan pengujian sehingga seluruh dokumen tetap konsisten.

## Anggota dan Pembagian Tugas

| Anggota | NRP / GitHub | Tugas Utama |
| :--- | :--- | :--- |
| Wanhardo Jawak | 5025251155 / `wanhardojawak` | Menyusun `01_plan.md` dan `02_requirements.md`, mereview `03_use_case/`, menyusun bagian rancangan command CLI pada `04_design.md`, mengimplementasikan struktur kelas OOP kategori tabungan, validasi input dan exception handling, serta fitur manajemen saldo, pembuatan rencana, setor rutin (DCA), daftar, pencarian, bantuan, dan keluar aplikasi di `src/RichieRich/RichieRich/`, menulis panduan instalasi dan daftar perintah di `README.md`, serta menguji fitur yang dikerjakan Benedictus. |
| Benedictus Imanuel Wicaksono | 5025251039 / `xbggnr` | Mereview `01_plan.md` dan `02_requirements.md`, membuat diagram dan deskripsi pada `03_use_case/`, menyusun bagian rancangan penyimpanan CSV, exception handler, dan arsitektur kode pada `04_design.md`, menyiapkan konfigurasi proyek `src/RichieRich.csproj`, mengimplementasikan validasi input, exception handling, penyimpanan dan pemuatan data CSV otomatis, serta fitur hapus rencana, ringkasan tabungan, dan ekspor laporan di `src/RichieRich/RichieRich/`, melengkapi contoh penggunaan dan output di `README.md`, serta menguji fitur yang dikerjakan Wanhardo. |

*Catatan kerja tim: Kedua anggota mengerjakan dokumen dan kode, saling mereview setiap tahap sebelum commit, menyusun `docs/slides.pdf` bersama, dan memahami keseluruhan proyek untuk presentasi.*

## Jadwal Pengerjaan

| Hari | Tanggal | Tahapan | Target Output |
| :--- | :--- | :--- | :--- |
| 1–2 | 3–4 Des 2026 | Plan | Struktur folder repository, `.gitignore`, `docs/01_plan.md` |
| 3–4 | 5–6 Des 2026 | Requirements & Use Case | `docs/02_requirements.md`, `docs/03_use_case/use_case_diagram.png`, `docs/03_use_case/use_cases.md` |
| 5–6 | 7–8 Des 2026 | Design | `docs/04_design.md` (command CLI, format data CSV, struktur kelas OOP) |
| 7–10 | 9–12 Des 2026 | Code | `src/RichieRich.csproj`, `src/RichieRich/RichieRich/`, `README.md` |
| 11–12 | 13–14 Des 2026 | Test & Fix | `docs/05_testing.md` (Run 1, perbaikan bug, Run 2) |
| 13 | 15 Des 2026 | Persiapan Presentasi | `docs/slides.pdf`, pengecekan checklist akhir, latihan demo |
| 14 | 16 Des 2026 | Presentasi | Presentasi dan live demo |

## Tools

| Kebutuhan | Pilihan |
| :--- | :--- |
| Bahasa | C# (.NET SDK) |
| CLI & Build Tool | `dotnet` CLI |
| Version control | Git dan GitHub |
| Format dokumen | Markdown |