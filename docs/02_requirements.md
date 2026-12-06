# Requirements: RichieRich

## Kebutuhan Fungsional

| ID | Requirement |
| :--- | :--- |
| R1 | Pengguna dapat menambah saldo dompet dengan nominal tertentu. |
| R2 | Pengguna dapat membuat rencana tabungan baru dengan kategori, nama unik, nominal target, dan setor rutin, dengan ID dan tanggal dicatat otomatis. |
| R3 | Pengguna dapat menyetor ke rencana dengan menyebut namanya, lalu saldo dipotong sebesar setor rutin (atau sisa target jika lebih kecil) dan setoran tercatat di riwayat. |
| R4 | Pengguna dapat melihat daftar rencana yang belum tercapai atau seluruh rencana beserta ID, nama, kategori, setor rutin, dana terkumpul, target, progres, dan status (`Aktif`/`Tercapai`). |
| R5 | Pengguna dapat mencari rencana berdasarkan kata kunci pada nama atau kategori. |
| R6 | Pengguna dapat menghapus rencana berdasarkan namanya, dengan dana terkumpul dikembalikan ke saldo dan riwayat setorannya ikut dihapus. |
| R7 | Pengguna dapat melihat ringkasan saldo, total dana, jumlah rencana (total, aktif, tercapai), frekuensi setor, dana per kategori, dan progres tiap rencana. |
| R8 | Pengguna dapat mengekspor riwayat setoran beserta totalnya ke file CSV, untuk seluruh riwayat atau satu bulan tertentu. |
| R9 | Data saldo, rencana, dan riwayat setoran tersimpan permanen setiap ada perubahan dan dimuat kembali saat aplikasi dijalankan. |
| R10 | Pengguna dapat melihat daftar perintah beserta format penggunaannya. |
| R11 | Pengguna dapat keluar dari aplikasi CLI. |

## Kebutuhan Non-Fungsional

| ID | Requirement |
| :--- | :--- |
| N1 | Menggunakan exception handler untuk menangkap kesalahan input atau aksi pengguna lalu mengeluarkan pesan sesuai exception yang terjadi untuk menghindari crash. |
| N2 | Aplikasi dapat berjalan tanpa koneksi internet. |
| N3 | Aplikasi dapat dijalankan pada lingkungan terminal lintas sistem operasi (Windows, Linux, dan macOS) yang memiliki .NET SDK. |
| N4 | Setiap eksekusi perintah CLI dan penyimpanan data lokal selesai diproses dalam waktu kurang dari 1 detik. |

## Daftar Kategori Valid

Kategori pada R2 dibatasi pada enam pilihan berikut:
- `emas`
- `obligasi`
- `reksadana`
- `deposito`
- `dana_darurat`
- `agenda_lain`

Aturan input yang salah (misalnya kategori tidak valid, nama sudah dipakai, saldo kurang) dijelaskan di `docs/03_use_case/use_cases.md` dan diuji di `docs/05_testing.md`.