# Use Cases: RichieRich

## Aktor
- **Pengguna:** Mahasiswa atau pengguna terminal yang mengelola tabungan rutin (DCA) melalui aplikasi CLI interaktif RichieRich.

---

## Daftar Use Case

### UC1: Menambah Saldo Dompet
- **ID Requirement:** R1, R9, N1
- **Deskripsi:** Pengguna menambahkan dana ke saldo dompet alokasi.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah tambah saldo beserta nominal.
  2. Sistem memvalidasi bahwa nominal berupa angka positif (`> 0`).
  3. Sistem menambahkan nominal ke saldo dompet dan menyimpan perubahan ke file CSV.
  4. Sistem menampilkan konfirmasi penambahan saldo dan total saldo terbaru.
- **Alur Alternatif / Exception (N1):**
  - Jika argumen nominal kosong, bukan angka, atau bernilai `<= 0`, sistem melempar exception dan menampilkan pesan kesalahan tanpa mengubah saldo.

---

### UC2: Membuat Rencana Tabungan Baru
- **ID Requirement:** R2, R9, N1
- **Deskripsi:** Pengguna membuat rencana tabungan baru dengan kategori valid, nama unik, target, dan setor rutin.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah buat rencana dengan parameter kategori, nama rencana, nominal target, dan nominal setor rutin.
  2. Sistem memvalidasi kategori termasuk dalam enam kategori valid (`emas`, `obligasi`, `reksadana`, `deposito`, `dana_darurat`, `agenda_lain`).
  3. Sistem memvalidasi nama rencana belum digunakan oleh rencana lain.
  4. Sistem memvalidasi nominal target `> 0` dan setor rutin `> 0` serta tidak melebihi nominal target.
  5. Sistem menghasilkan ID rencana dan mencatat tanggal pembuatan secara otomatis dengan dana terkumpul awal `0` dan status `Aktif`.
  6. Sistem menyimpan rencana baru ke file CSV dan menampilkan detail rencana yang berhasil dibuat.
- **Alur Alternatif / Exception (N1):**
  - Jika kategori tidak termasuk dalam enam kategori valid, sistem menampilkan pesan kesalahan dan daftar kategori yang diizinkan.
  - Jika nama rencana sudah dipakai, sistem menolak pembuatan rencana dan menampilkan pesan bahwa nama harus unik.
  - Jika nominal target atau setor rutin tidak valid (`<= 0` atau setor rutin `> target`), sistem menampilkan pesan kesalahan.

---

### UC3: Menyetor ke Rencana Tabungan (DCA)
- **ID Requirement:** R3, R9, N1
- **Deskripsi:** Pengguna melakukan penyetoran dana ke rencana tabungan tertentu berdasarkan namanya.
- **Precondition:** Rencana tabungan tersedia dengan status `Aktif` dan saldo dompet mencukupi.
- **Alur Utama:**
  1. Pengguna memasukkan perintah setor dengan menyebutkan nama rencana.
  2. Sistem mencari rencana berdasarkan nama dan memastikan statusnya masih `Aktif`.
  3. Sistem menghitung nominal setor aktual sebesar `setor_rutin`, atau sebesar `sisa_target` (`target - dana_terkumpul`) jika `sisa_target < setor_rutin`.
  4. Sistem memvalidasi saldo dompet cukup untuk menutup nominal setor aktual.
  5. Sistem memotong saldo dompet, menambah `dana_terkumpul` pada rencana, dan mencatat transaksi ke riwayat setoran beserta tanggalnya.
  6. Jika `dana_terkumpul == target`, sistem mengubah status rencana menjadi `Tercapai`.
  7. Sistem menyimpan seluruh perubahan ke file CSV dan menampilkan rincian setoran.
- **Alur Alternatif / Exception (N1):**
  - Jika nama rencana tidak ditemukan, sistem menampilkan pesan kesalahan bahwa rencana tidak ada.
  - Jika rencana sudah berstatus `Tercapai`, sistem menolak setoran dan memberi tahu bahwa target telah terpenuhi.
  - Jika saldo dompet kurang dari nominal setor aktual, sistem membatalkan transaksi dan menampilkan pesan saldo tidak mencukupi.

---

### UC4: Melihat Daftar Rencana Tabungan
- **ID Requirement:** R4, N1
- **Deskripsi:** Pengguna melihat daftar rencana yang belum tercapai (`Aktif`) atau seluruh rencana (`Aktif` dan `Tercapai`).
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah lihat daftar rencana (default menampilkan rencana belum tercapai, atau dengan opsi menampilkan seluruh rencana).
  2. Sistem mengambil data rencana sesuai filter yang diminta.
  3. Sistem menampilkan daftar rencana memuat ID, nama, kategori, setor rutin, dana terkumpul, target, persentase progres, dan status (`Aktif`/`Tercapai`).
- **Alur Alternatif / Exception (N1):**
  - Jika belum ada rencana yang sesuai filter, sistem menampilkan informasi bahwa daftar rencana masih kosong.
  - Jika opsi parameter filter tidak dikenali, sistem menampilkan pesan kesalahan format perintah.

---

### UC5: Mencari Rencana Tabungan
- **ID Requirement:** R5, N1
- **Deskripsi:** Pengguna mencari rencana tabungan berdasarkan kata kunci pada nama atau kategori.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah cari beserta kata kunci.
  2. Sistem mencocokkan kata kunci (case-insensitive) terhadap atribut nama maupun kategori pada seluruh rencana.
  3. Sistem menampilkan daftar rencana yang cocok beserta detail progres dan statusnya.
- **Alur Alternatif / Exception (N1):**
  - Jika kata kunci tidak disertakan, sistem melempar exception dan meminta kata kunci pencarian.
  - Jika tidak ada rencana yang cocok dengan kata kunci, sistem menampilkan pesan bahwa rencana tidak ditemukan.

---

### UC6: Menghapus Rencana Tabungan
- **ID Requirement:** R6, R9, N1
- **Deskripsi:** Pengguna menghapus rencana berdasarkan namanya, mengembalikan dana terkumpul ke saldo dompet, dan menghapus riwayat setorannya.
- **Precondition:** Rencana dengan nama yang dimaksud terdaftar di sistem.
- **Alur Utama:**
  1. Pengguna memasukkan perintah hapus rencana dengan menyebutkan nama rencana.
  2. Sistem memverifikasi keberadaan rencana berdasarkan nama.
  3. Sistem mengembalikan seluruh `dana_terkumpul` rencana tersebut ke saldo dompet.
  4. Sistem menghapus seluruh catatan riwayat setoran yang terkait dengan rencana tersebut.
  5. Sistem menghapus rencana dari daftar rencana dan menyimpan perubahan ke file CSV.
  6. Sistem menampilkan konfirmasi penghapusan beserta nominal dana yang dikembalikan ke saldo.
- **Alur Alternatif / Exception (N1):**
  - Jika nama rencana kosong atau tidak ditemukan, sistem menampilkan pesan kesalahan tanpa mengubah saldo maupun data CSV.

---

### UC7: Melihat Ringkasan Tabungan
- **ID Requirement:** R7, N1
- **Deskripsi:** Pengguna melihat rekapitulasi menyeluruh kondisi saldo, distribusi kategori, dan progres seluruh rencana.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah ringkasan.
  2. Sistem menghitung saldo dompet saat ini, total dana terkumpul di seluruh rencana, jumlah rencana (total, aktif, dan tercapai), serta total frekuensi setor.
  3. Sistem menghitung akumulasi dana pada masing-masing dari enam kategori valid dan progres tiap rencana.
  4. Sistem menampilkan seluruh hasil ringkasan secara terstruktur di terminal.
- **Alur Alternatif / Exception (N1):**
  - Jika belum ada rencana maupun transaksi setoran, sistem tetap menampilkan ringkasan dengan nilai `0` tanpa mengalami error.

---

### UC8: Mengekspor Riwayat Setoran ke CSV
- **ID Requirement:** R8, N1
- **Deskripsi:** Pengguna mengekspor riwayat setoran beserta baris total nominal setoran ke file CSV, baik untuk seluruh riwayat maupun satu bulan tertentu.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah ekspor (tanpa filter bulan untuk seluruh riwayat, atau dengan parameter bulan tertentu).
  2. Sistem menyaring data riwayat setoran sesuai cakupan yang diminta.
  3. Sistem menghitung total nominal setoran dari data yang diekspor.
  4. Sistem menulis data riwayat beserta totalnya ke file CSV tujuan dan menampilkan lokasi/nama file hasil ekspor.
- **Alur Alternatif / Exception (N1):**
  - Jika format bulan tidak valid, sistem melempar exception dan menampilkan format bulan yang benar.
  - Jika tidak ada riwayat setoran pada periode yang diminta, sistem membatalkan pembuatan file dan menampilkan pesan bahwa data riwayat kosong.

---

### UC9: Memuat dan Menyimpan Data Otomatis
- **ID Requirement:** R9, N1, N2
- **Deskripsi:** Sistem memuat data secara otomatis saat aplikasi dimulai dan menyimpan setiap perubahan data ke penyimpanan lokal CSV secara permanen.
- **Precondition:** Aplikasi dijalankan di perangkat lokal.
- **Alur Utama:**
  1. Saat aplikasi dimulai, sistem membaca file CSV saldo, rencana, dan riwayat setoran ke memori.
  2. Setiap kali terjadi perubahan data (melalui UC1, UC2, UC3, atau UC6), sistem langsung menulis ulang state terbaru ke file CSV lokal secara otomatis.
- **Alur Alternatif / Exception (N1):**
  - Jika file CSV belum tersedia saat aplikasi pertama kali dijalankan, sistem membuat file CSV baru dengan nilai awal default (`saldo = 0`, daftar kosong) tanpa crash.
  - Jika terjadi kesalahan format saat membaca file CSV, sistem menangkap exception dan menampilkan pesan peringatan yang jelas.

---

### UC10: Melihat Bantuan Perintah
- **ID Requirement:** R10, N1
- **Deskripsi:** Pengguna melihat daftar seluruh perintah yang tersedia beserta format dan contoh penggunaannya.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah bantuan.
  2. Sistem menampilkan daftar seluruh perintah (untuk `R1`–`R11`) beserta sintaks parameter dan keterangan fungsinya.
- **Alur Alternatif / Exception (N1):**
  - Jika pengguna mengetik perintah yang tidak dikenal di prompt CLI, sistem menampilkan pesan kesalahan dan menyarankan penggunaan perintah bantuan.

---

### UC11: Keluar dari Aplikasi CLI
- **ID Requirement:** R11, R9
- **Deskripsi:** Pengguna mengakhiri sesi interaktif aplikasi CLI RichieRich.
- **Precondition:** Aplikasi RichieRich sedang berjalan dalam loop prompt CLI.
- **Alur Utama:**
  1. Pengguna mengetikkan perintah keluar (`exit`).
  2. Sistem memastikan seluruh data telah tersimpan dan menutup sesi aplikasi CLI dengan pesan penutup.

## Ringkasan Keterkaitan

| Requirement | Use Case |
| :--- | :--- |
| R1 | UC1 |
| R2 | UC2 |
| R3 | UC3 |
| R4 | UC4 |
| R5 | UC5 |
| R6 | UC6 |
| R7 | UC7 |
| R8 | UC8 |
| R9 | UC1, UC2, UC3, UC6, UC9 |
| R10 | UC10 |
| R11 | UC11 |
| N1 | Seluruh bagian Wrong input (UC1–UC11), penanganan perintah tidak dikenal, dan file CSV rusak (UC9) |
| N2 | Seluruh use case (tidak ada yang membutuhkan internet) |
| N3 | Seluruh use case (dijalankan melalui terminal tanpa fitur khusus sistem operasi) |
| N4 | Seluruh use case, terutama yang menyimpan atau memuat data (UC1, UC2, UC3, UC6, UC9) dan ekspor (UC8) |