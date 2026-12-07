# Requirements: RichieRich

## Kebutuhan Fungsional

| ID | Requirement |
| :--- | :--- |
| R1 | Pengguna dapat menambah saldo dompet dengan nominal tertentu. |
| R2 | Pengguna dapat membuat rencana tabungan baru dengan kategori, nama unik, nominal target, setor rutin, dan frekuensi setor (setiap N hari, minggu, bulan, atau tahun, bawaan 1 bulan), dengan ID dan tanggal dicatat otomatis. |
| R3 | Pengguna dapat menyetor ke rencana dengan menyebut namanya, sehingga saldo dipotong sebesar setor rutin (atau sisa target jika lebih kecil) dan setoran tercatat di riwayat. |
| R4 | Pengguna dapat melihat daftar rencana yang belum tercapai atau seluruh rencana beserta ID, nama, kategori, setor rutin, frekuensi, jatuh tempo, dana terkumpul, target, progres, dan status (`Aktif`/`Tercapai`/`Dihapus`). |
| R5 | Pengguna dapat mencari rencana berdasarkan kata kunci pada nama atau kategori. |
| R6 | Pengguna dapat menghapus rencana berdasarkan namanya setelah konfirmasi, dengan dana terkumpul dikembalikan ke saldo dan riwayat setorannya tetap tersimpan bersama catatan penghapusan. |
| R7 | Pengguna dapat melihat ringkasan saldo, total dana, jumlah rencana (total, aktif, tercapai, dihapus), jumlah setoran, jumlah rencana terlambat, dana per kategori, serta progres dan jadwal tiap rencana. |
| R8 | Pengguna dapat mengekspor riwayat setoran dan pengembalian dana beserta totalnya ke file CSV, untuk seluruh riwayat atau satu bulan tertentu. |
| R9 | Data saldo, rencana, dan riwayat tersimpan permanen setiap ada perubahan dan dimuat kembali saat aplikasi dijalankan. |
| R10 | Pengguna dapat melihat daftar perintah beserta format penggunaannya. |
| R11 | Pengguna dapat keluar dari aplikasi CLI, termasuk saat input ditutup dengan Ctrl+D. |
| R12 | Pengguna dapat mengubah target, setor rutin, atau frekuensi setor sebuah rencana tanpa menghapusnya. |
| R13 | Sistem menghitung jatuh tempo setor berikutnya dari frekuensi rencana dan menandai rencana `Aktif` yang terlambat tanpa menyetor otomatis. |

## Kebutuhan Non-Fungsional

| ID | Requirement |
| :--- | :--- |
| N1 | Aplikasi menangkap kesalahan input atau aksi pengguna dengan exception handler dan menampilkan pesan yang sesuai jenis kesalahannya tanpa crash. |
| N2 | Aplikasi dapat berjalan tanpa koneksi internet. |
| N3 | Aplikasi dapat dijalankan pada terminal lintas sistem operasi (Windows, Linux, dan macOS) yang memiliki .NET SDK. |
| N4 | Setiap eksekusi perintah CLI dan penyimpanan data lokal selesai diproses dalam waktu kurang dari 1 detik per perintah. |
| N5 | Penyimpanan data ditulis secara atomik dan file CSV yang rusak tidak pernah ditimpa. |

## Daftar Kategori Valid

Kategori pada R2 dibatasi pada enam pilihan berikut:
- `emas`
- `obligasi`
- `reksadana`
- `deposito`
- `dana_darurat`
- `agenda_lain`

## Daftar Satuan Frekuensi Valid

Satuan frekuensi pada R2 dan R12: `hari`, `minggu`, `bulan`, `tahun`.

Aturan input yang salah (misalnya kategori tidak valid, nama sudah dipakai, saldo kurang) dijelaskan di `docs/03_use_case/use_cases.md` dan diuji di `docs/05_testing.md`.