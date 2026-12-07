# Use Cases: RichieRich

## Aktor
- **Pengguna:** Mahasiswa atau pengguna terminal yang mengelola tabungan rutin (DCA) melalui aplikasi CLI interaktif RichieRich.

## Aturan Umum
- Nominal berupa bilangan bulat positif dalam Rupiah. Input boleh memakai pemisah ribuan `.` atau `_` dan awalan `Rp`; koma ditolak.
- Nama rencana tidak membedakan huruf besar/kecil. Rencana berstatus `Dihapus` tidak dapat dipilih oleh perintah apa pun, dan namanya boleh dipakai ulang.
- Frekuensi berbentuk `<n> <satuan>` dengan `n` 1–999 dan satuan `hari`, `minggu`, `bulan`, atau `tahun`.
- Setiap pesan kesalahan menyebut penyebab dan format yang benar.

---

## Daftar Use Case

### UC1: Menambah Saldo Dompet
- **ID Requirement:** R1, R9, N1
- **Deskripsi:** Pengguna menambahkan dana ke saldo dompet alokasi.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah tambah saldo beserta nominal.
  2. Sistem membersihkan format nominal (pemisah ribuan, awalan `Rp`) dan memvalidasi hasilnya bilangan bulat positif (`> 0`).
  3. Sistem menambahkan nominal ke saldo dompet dan menyimpan perubahan ke file CSV.
  4. Sistem menampilkan konfirmasi penambahan saldo dan total saldo terbaru dalam format `Rp1.000.000`.
- **Alur Alternatif / Exception (N1):**
  - Jika nominal kosong, bukan angka, mengandung koma, atau bernilai `<= 0`, sistem menampilkan pesan kesalahan beserta format yang benar tanpa mengubah saldo.
  - Jika nominal atau hasil penjumlahan melebihi batas angka yang dapat disimpan, sistem membatalkan operasi dan menampilkan pesan nominal terlalu besar.

---

### UC2: Membuat Rencana Tabungan Baru
- **ID Requirement:** R2, R9, R13, N1
- **Deskripsi:** Pengguna membuat rencana tabungan baru dengan kategori valid, nama unik, target, setor rutin, dan frekuensi setor.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah buat rencana dengan kategori, nama rencana, nominal target, nominal setor rutin, dan (opsional) frekuensi.
  2. Sistem memvalidasi kategori termasuk dalam enam kategori valid (`emas`, `obligasi`, `reksadana`, `deposito`, `dana_darurat`, `agenda_lain`).
  3. Sistem memvalidasi nama rencana valid dan belum dipakai oleh rencana lain yang belum dihapus.
  4. Sistem memvalidasi target `> 0`, setor rutin `> 0` dan tidak melebihi target.
  5. Sistem memvalidasi frekuensi. Jika tidak diisi, sistem memakai default `1 bulan`.
  6. Sistem menghasilkan ID rencana, mencatat tanggal pembuatan otomatis, dengan dana terkumpul awal `0` dan status `Aktif`.
  7. Sistem menyimpan rencana ke file CSV dan menampilkan detail rencana beserta jatuh tempo setor pertama (tanggal pembuatan + frekuensi).
- **Alur Alternatif / Exception (N1):**
  - Jika kategori tidak valid, sistem menampilkan pesan kesalahan dan daftar kategori yang diizinkan.
  - Jika nama sudah dipakai oleh rencana yang belum dihapus, sistem menolak dan menampilkan pesan bahwa nama harus unik.
  - Jika target atau setor rutin tidak valid (`<= 0`, atau setor rutin `> target`), sistem menampilkan pesan kesalahan.
  - Jika frekuensi tidak valid (interval di luar 1–999, atau satuan tidak dikenal), sistem menampilkan pesan kesalahan dan daftar satuan yang diizinkan.

---

### UC3: Menyetor ke Rencana Tabungan (DCA)
- **ID Requirement:** R3, R9, R13, N1
- **Deskripsi:** Pengguna melakukan penyetoran dana ke rencana tertentu berdasarkan namanya.
- **Precondition:** Rencana dengan nama yang dimaksud terdaftar di sistem.
- **Alur Utama:**
  1. Pengguna memasukkan perintah setor dengan menyebutkan nama rencana.
  2. Sistem mencari rencana berdasarkan nama dan memastikan statusnya `Aktif`.
  3. Sistem menghitung nominal setor aktual sebesar `setor_rutin`, atau `sisa_target` (`target - dana_terkumpul`) jika `sisa_target < setor_rutin`.
  4. Sistem memvalidasi saldo dompet cukup untuk nominal setor aktual.
  5. Sistem memotong saldo dompet, menambah `dana_terkumpul`, dan mencatat transaksi bertipe `SETOR` beserta tanggalnya ke riwayat.
  6. Jika `dana_terkumpul == target`, sistem mengubah status menjadi `Tercapai`.
  7. Sistem menyimpan seluruh perubahan ke file CSV secara atomik dan menampilkan rincian setoran serta jatuh tempo setor berikutnya (jika masih `Aktif`).
- **Alur Alternatif / Exception (N1):**
  - Jika nama rencana tidak ditemukan, sistem menampilkan pesan rencana tidak ada beserta saran nama yang mirip.
  - Jika rencana sudah `Tercapai`, sistem menolak setoran dan memberi tahu bahwa target telah terpenuhi.
  - Jika saldo kurang, sistem membatalkan transaksi dan menampilkan saldo, kebutuhan, selisih, serta saran `topup <selisih>`.
  - Setoran sebelum jatuh tempo tetap diizinkan.

---

### UC4: Melihat Daftar Rencana Tabungan
- **ID Requirement:** R4, R13, N1
- **Deskripsi:** Pengguna melihat daftar rencana `Aktif`, atau seluruh rencana (`Aktif`, `Tercapai`, `Dihapus`).
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah lihat daftar (default hanya rencana `Aktif`, atau dengan opsi `all` untuk seluruh rencana).
  2. Sistem mengambil data rencana sesuai filter.
  3. Sistem menampilkan tabel berisi ID, nama, kategori, setor rutin, frekuensi, jatuh tempo, dana terkumpul, target, progres, dan status. Untuk rencana `Aktif` yang melewati jatuh tempo, sistem menambahkan `TERLAMBAT n hari`. Untuk rencana `Dihapus`, sistem menampilkan tanggal penghapusan dan dana yang dikembalikan.
- **Alur Alternatif / Exception (N1):**
  - Jika tidak ada rencana yang sesuai filter, sistem menampilkan informasi daftar kosong. Jika ada rencana `Tercapai` atau `Dihapus`, sistem menyarankan `list all`.
  - Jika opsi filter tidak dikenali, sistem menampilkan pesan kesalahan dan format perintah yang benar.

---

### UC5: Mencari Rencana Tabungan
- **ID Requirement:** R5, N1
- **Deskripsi:** Pengguna mencari rencana berdasarkan kata kunci pada nama atau kategori.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah cari beserta kata kunci.
  2. Sistem mencocokkan kata kunci (case-insensitive) terhadap nama maupun kategori seluruh rencana yang belum dihapus.
  3. Sistem menampilkan rencana yang cocok beserta progres, jadwal, dan statusnya.
- **Alur Alternatif / Exception (N1):**
  - Jika kata kunci tidak disertakan, sistem menampilkan pesan dan format perintah yang benar.
  - Jika tidak ada rencana yang cocok, sistem menampilkan pesan bahwa rencana tidak ditemukan.

---

### UC6: Menghapus Rencana Tabungan
- **ID Requirement:** R6, R9, N1
- **Deskripsi:** Pengguna menghapus rencana berdasarkan namanya. Dana terkumpul dikembalikan ke saldo, sedangkan riwayat setoran tetap tersimpan dan penghapusan dicatat.
- **Precondition:** Rencana dengan nama yang dimaksud terdaftar dan belum dihapus.
- **Alur Utama:**
  1. Pengguna memasukkan perintah hapus rencana dengan menyebutkan nama rencana.
  2. Sistem memverifikasi keberadaan rencana.
  3. Sistem menampilkan konfirmasi berisi nama rencana dan nominal dana yang akan dikembalikan, lalu meminta jawaban `y/N`.
  4. Jika pengguna menjawab `y`, sistem mengembalikan seluruh `dana_terkumpul` ke saldo dompet.
  5. Sistem menandai rencana berstatus `Dihapus` dengan tanggal penghapusan. Rencana dan seluruh riwayat setorannya tidak dihapus dari file.
  6. Jika `dana_terkumpul > 0`, sistem mencatat transaksi bertipe `REFUND` sebesar dana yang dikembalikan ke riwayat sebagai catatan penghapusan.
  7. Sistem menyimpan perubahan ke file CSV secara atomik dan menampilkan konfirmasi beserta nominal yang dikembalikan.
- **Alur Alternatif / Exception (N1):**
  - Jika pengguna menjawab selain `y`/`ya`, sistem membatalkan penghapusan tanpa mengubah data dan menampilkan pesan pembatalan.
  - Jika nama kosong atau tidak ditemukan, sistem menampilkan pesan kesalahan beserta saran nama yang mirip, tanpa mengubah saldo maupun data.

---

### UC7: Melihat Ringkasan Tabungan
- **ID Requirement:** R7, R13, N1
- **Deskripsi:** Pengguna melihat rekapitulasi saldo, distribusi kategori, jadwal, dan progres seluruh rencana.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah ringkasan.
  2. Sistem menghitung saldo dompet, total dana terkumpul pada rencana yang belum dihapus, jumlah rencana (total, aktif, tercapai, dihapus), jumlah setoran (baris `SETOR` pada riwayat), dan jumlah rencana `Aktif` yang terlambat setor.
  3. Sistem menghitung akumulasi dana pada masing-masing dari enam kategori valid serta progres dan jatuh tempo tiap rencana yang belum dihapus.
  4. Sistem menampilkan seluruh hasil secara terstruktur di terminal.
- **Alur Alternatif / Exception (N1):**
  - Jika belum ada rencana maupun transaksi, sistem tetap menampilkan ringkasan dengan nilai `0` tanpa error.

---

### UC8: Mengekspor Riwayat ke CSV
- **ID Requirement:** R8, N1
- **Deskripsi:** Pengguna mengekspor riwayat setoran dan pengembalian dana beserta total nominalnya ke file CSV, untuk seluruh riwayat atau satu bulan tertentu.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah ekspor (tanpa filter untuk seluruh riwayat, atau dengan bulan `YYYY-MM`).
  2. Sistem menyaring riwayat sesuai cakupan.
  3. Sistem menghitung `TOTAL_SETOR` (jumlah baris `SETOR`) dan `TOTAL_REFUND` (jumlah baris `REFUND`).
  4. Sistem menulis data beserta kedua baris total ke file CSV tujuan dan menampilkan nama file hasil ekspor.
- **Alur Alternatif / Exception (N1):**
  - Jika format bulan tidak valid, sistem menampilkan format yang benar (`YYYY-MM`).
  - Jika tidak ada riwayat pada periode tersebut, sistem membatalkan pembuatan file dan menampilkan pesan riwayat kosong.

---

### UC9: Memuat dan Menyimpan Data Otomatis
- **ID Requirement:** R9, N1, N2, N5
- **Deskripsi:** Sistem memuat data saat aplikasi dimulai dan menyimpan setiap perubahan ke penyimpanan lokal CSV secara aman.
- **Precondition:** Aplikasi dijalankan di perangkat lokal.
- **Alur Utama:**
  1. Saat aplikasi dimulai, sistem menampilkan lokasi folder data dan membaca file CSV saldo, rencana, dan riwayat ke memori. Status `Aktif`/`Tercapai` dihitung ulang dari dana terkumpul dan target.
  2. Setiap kali terjadi perubahan data (UC1, UC2, UC3, UC6, UC12), sistem menulis state terbaru ke file sementara (`.tmp`), lalu menggantinya ke file tujuan sehingga tidak ada file yang tertulis setengah.
- **Alur Alternatif / Exception (N1):**
  - Jika file CSV belum ada saat pertama kali dijalankan, sistem membuat file baru dengan nilai awal (`saldo = 0`, daftar kosong) dan menampilkan pesan bahwa file data baru dibuat.
  - Jika file CSV rusak (header salah, baris tidak sesuai tipe), sistem menampilkan nama file dan baris bermasalah lalu keluar tanpa menimpa file tersebut.
  - Jika penulisan gagal saat sesi berjalan, sistem membatalkan operasi dan menampilkan peringatan; file sebelumnya tetap utuh.

---

### UC10: Melihat Bantuan Perintah
- **ID Requirement:** R10, N1
- **Deskripsi:** Pengguna melihat daftar seluruh perintah yang tersedia beserta format dan contoh penggunaannya.
- **Precondition:** Aplikasi RichieRich sedang berjalan di sesi CLI.
- **Alur Utama:**
  1. Pengguna memasukkan perintah bantuan, dengan atau tanpa nama perintah.
  2. Sistem menampilkan seluruh perintah beserta sintaks, kategori valid, dan satuan frekuensi valid. Jika nama perintah disertakan, sistem hanya menampilkan format perintah tersebut.
- **Alur Alternatif / Exception (N1):**
  - Jika pengguna mengetik perintah tidak dikenal, sistem menampilkan pesan kesalahan dan menyarankan `help`.
  - Jika jumlah argumen salah pada perintah apa pun, sistem menampilkan baris usage perintah tersebut.

---

### UC11: Keluar dari Aplikasi CLI
- **ID Requirement:** R11, R9
- **Deskripsi:** Pengguna mengakhiri sesi interaktif aplikasi CLI RichieRich.
- **Precondition:** Aplikasi RichieRich sedang berjalan dalam loop prompt CLI.
- **Alur Utama:**
  1. Pengguna mengetikkan `exit`.
  2. Sistem memastikan seluruh data telah tersimpan dan menutup sesi dengan pesan penutup.
- **Alur Alternatif:**
  - Jika input ditutup (Ctrl+D / EOF), sistem memperlakukannya sama dengan `exit`.

---

### UC12: Mengubah Rencana Tabungan
- **ID Requirement:** R12, R13, R9, N1
- **Deskripsi:** Pengguna mengubah target, nominal setor rutin, atau frekuensi setor sebuah rencana tanpa menghapusnya.
- **Precondition:** Rencana dengan nama yang dimaksud terdaftar dan belum dihapus.
- **Alur Utama:**
  1. Pengguna memasukkan perintah ubah dengan nama rencana, bidang (`target`, `rutin`, atau `frekuensi`), dan nilai baru.
  2. Sistem mencari rencana dan memvalidasi nilai baru:
     - `target`: `> 0`, tidak lebih kecil dari dana terkumpul, dan tidak lebih kecil dari setor rutin.
     - `rutin`: `> 0` dan tidak melebihi target.
     - `frekuensi`: interval 1–999 dengan satuan valid.
  3. Sistem menerapkan perubahan. Jika target baru sama dengan dana terkumpul, status menjadi `Tercapai`. Jika target dinaikkan pada rencana `Tercapai`, status kembali `Aktif`.
  4. Sistem menghitung ulang jatuh tempo setor berikutnya. Tanggal acuan tidak berubah, yaitu setoran terakhir atau tanggal pembuatan.
  5. Sistem menyimpan perubahan ke file CSV dan menampilkan nilai sebelum dan sesudah beserta jatuh tempo terbaru.
- **Alur Alternatif / Exception (N1):**
  - Jika nama tidak ditemukan, sistem menampilkan pesan kesalahan dan saran nama yang mirip.
  - Jika bidang tidak dikenal atau jumlah argumen salah, sistem menampilkan usage perintah.
  - Jika nilai baru melanggar aturan validasi (misalnya target lebih kecil dari dana terkumpul), sistem menolak dan menjelaskan batas yang berlaku tanpa mengubah data. Jika target baru lebih kecil dari setor rutin, sistem menyarankan mengubah `rutin` lebih dulu.
  - Perubahan tidak dicatat di riwayat setoran.

---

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
| R9 | UC1, UC2, UC3, UC6, UC9, UC11, UC12 |
| R10 | UC10 |
| R11 | UC11 |
| R12 | UC12 |
| R13 | UC2, UC3, UC4, UC7, UC12 |
| N1 | Seluruh use case, termasuk perintah tidak dikenal, nominal di luar jangkauan, dan file CSV rusak (UC9) |
| N2 | Seluruh use case (tidak ada yang membutuhkan internet) |
| N3 | Seluruh use case (dijalankan melalui terminal tanpa fitur khusus sistem operasi) |
| N4 | Seluruh use case, terutama yang menyimpan atau memuat data (UC1, UC2, UC3, UC6, UC9, UC12) dan ekspor (UC8) |
| N5 | UC9 (penulisan atomik dan perlindungan file rusak), UC3 dan UC6 (perubahan multi-file) |