# Testing: RichieRich

## Test Cases (Run 1)

| ID | Req | Input | Expected | Actual | Result |
| :--- | :--- | :--- | :--- | :--- | :--- |
| T1 | R1 | \[P0\] `topup 500000` | Saldo menjadi Rp500.000 | `Saldo bertambah Rp500.000. Saldo sekarang: Rp500.000` | `Pass` |
| T2 | R1 | \[P0\] `topup Rp1.000_000` | Saldo menjadi Rp1.000.000 | `Saldo bertambah Rp1.000.000. Saldo sekarang: Rp1.000.000` | `Pass` |
| T3 | R1, N1 | \[P0\] `topup 0` | Ditolak dengan pesan dan format benar; saldo tetap 0 | `[!] Nominal harus lebih dari 0.`<br>`Format: topup <nominal>` | `Pass` |
| T4 | R1 | \[P0\] `topup 1` | Saldo menjadi Rp1.500.001 | `Saldo bertambah Rp1. Saldo sekarang: Rp1` | `Pass` |
| T5 | R1, N1 | \[P0\] `topup -2` | Ditolak; saldo tidak menjadi negatif | `[!] Nominal harus bilangan bulat positif. Contoh: 1.000.000, 1_000_000, atau Rp1000000.` | `Pass` |
| T6 | R1, N1 | \[P0\] `topup abc` | Ditolak dengan contoh format benar | `[!] Nominal harus bilangan bulat positif. Contoh: 1.000.000, 1_000_000, atau Rp1000000.` | `Pass` |
| T7 | R1, N1 | \[P0\] `topup 1,5` | Ditolak dengan contoh format benar | `[!] Nominal tidak boleh memakai koma. Contoh: 1.000.000, 1_000_000, atau Rp1000000.` | `Pass` |
| T8 | R1, N1 | \[P0\] `topup` | Pesan kesalahan dan baris usage `topup` | `[!] Jumlah argumen salah.`<br>`Format: topup <nominal>` | `Pass` |
| T9 | R1, N1 | \[P0\] `topup 99999999999999999999` | Pesan nominal terlalu besar; aplikasi tetap berjalan | `[!] Nominal terlalu besar. Operasi dibatalkan, data tidak berubah.` | `Pass` |
| T10 | R1 | \[P0\] `topup 100` dua kali | Keduanya diterima; saldo Rp200 | `Saldo bertambah Rp100. Saldo sekarang: Rp100`<br>`Saldo bertambah Rp100. Saldo sekarang: Rp200` | `Pass` |
| T11 | R2, R13 | \[P0\] `plan emas antam 900000 100000` | Rencana Aktif, terkumpul 0, frekuensi 1 bulan, jatuh tempo H + 1 bulan | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp900.000 \| Setor rutin Rp100.000 \| Frekuensi 1 bulan \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2027-01-13` | `Pass` |
| T12 | R2, R13 | \[P0\] `plan emas antam 900000 100000 2 minggu` | Frekuensi 2 minggu, jatuh tempo H + 14 hari | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp900.000 \| Setor rutin Rp100.000 \| Frekuensi 2 minggu \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2026-12-27` | `Pass` |
| T13 | R2, N1 | \[P0\] `plan saham antam 900000 100000` | Ditolak; enam kategori yang diizinkan ditampilkan | `[!] Kategori 'saham' tidak valid. Kategori yang diizinkan: emas, obligasi, reksadana, deposito, dana_darurat, agenda_lain.`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T15 | R2 | \[P0\] `plan emas antam 100 100` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp100 \| Frekuensi 1 bulan \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2027-01-13` | `Pass` |
| T16 | R2, N1 | \[P0\] `plan emas antam 100 101` | Ditolak; rencana tidak dibuat | `[!] Setor rutin tidak boleh melebihi target. (Parameter 'routineAmount')`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T17 | R2, N1 | \[P0\] `plan emas antam 0 1` | Ditolak; rencana tidak dibuat | `[!] Nominal harus lebih dari 0.`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T18 | R2, N1 | \[P0\] `plan emas antam 100 10 1 abad` | Ditolak; satuan yang diizinkan ditampilkan | `[!] Satuan 'abad' tidak valid. Satuan yang diizinkan: hari, minggu, bulan, tahun.`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T19 | R2, R9 | \[P0\] `plan emas <300 huruf a> 100 10`; `exit`; buka lagi; `list` | Aplikasi tidak crash; nama tersimpan utuh (spesifikasi tidak membatasi panjang) | `Rencana dibuat: ID 2, 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 1 bulan \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2027-01-13` | `Pass` |
| T20 | R2, N1 | \[P0\] `plan emas antam 100 10 0 hari` | Ditolak; batas 1 sampai 999 dan daftar satuan ditampilkan | `[!] Interval frekuensi harus bilangan bulat 1-999. (Parameter 'interval')`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Fail` |
| T21 | R2 | \[P0\] `plan emas antam 100 10 1 hari` | Diterima | `Rencana dibuat: ID 3, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 1 hari \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2026-12-14` | `Pass` |
| T22 | R2 | \[P0\] `plan emas antam 100 10 2 hari` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 2 hari \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2026-12-15` | `Pass` |
| T23 | R2 | \[P0\] `plan emas antam 100 10 998 hari` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 998 hari \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2029-09-06` | `Pass` |
| T24 | R2 | \[P0\] `plan emas antam 100 10 999 hari` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 999 hari \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2029-09-07` | `Pass` |
| T25 | R2, N1 | \[P0\] `plan emas antam 100 10 1000 hari` | Ditolak; batas 1 sampai 999 dan daftar satuan ditampilkan | `[!] Interval frekuensi harus bilangan bulat 1-999. (Parameter 'interval')`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Fail` |
| T26 | R2, N1 | \[P0\] `plan emas antam 100 10 2.5 hari` | Ditolak; rencana tidak dibuat | `[!] Interval frekuensi harus bilangan bulat 1-999, contoh: 2 minggu.` | `Pass` |
| T33 | R4 | \[P0\] `list` | Informasi daftar kosong | `` | `` |
| T38 | R4, N1 | \[P0\] `list semua` | Pesan kesalahan dan format perintah benar | `` | `` |
| T44 | R5, N1 | \[P0\] `search` | Pesan kesalahan dan format perintah | `` | `` |
| T59 | R7 | \[P0\] `summary` | Semua nilai 0, tanpa error | `` | `` |
| T64 | R8, N1 | \[P0\] `export all` | Pesan riwayat kosong; file tidak dibuat | `` | `` |
| T69 | R10 | \[P0\] `help` | Semua perintah, sintaks, kategori, dan satuan ditampilkan | `` | `` |
| T70 | R10 | \[P0\] `help edit` | Hanya format perintah `edit` | `` | `` |
| T71 | R10, N1 | \[P0\] `abc` | Pesan kesalahan dan saran `help` | `` | `` |
| T14 | R2, N1 | \[P1\] `plan emas ANTAM 900000 100000` | Ditolak; pesan nama harus unik | `[!] Nama 'ANTAM' sudah dipakai rencana lain. Nama rencana harus unik.`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T27 | R3, R13 | \[P1\] `deposit antam` | Saldo Rp900.000, terkumpul Rp100.000, jatuh tempo berikutnya H + 1 bulan | `Setor ke 'antam': Rp100.000. Saldo dompet: Rp900.000`<br>`Terkumpul Rp100.000 dari Rp900.000  [#---------] 11%`<br>`Jatuh tempo setor berikutnya: 2027-01-13` | `Pass` |
| T32 | R3, N1 | \[P1\] `deposit ant` | Pesan rencana tidak ada, menyarankan `antam` | `[!] Rencana 'ant' tidak terdaftar. Mungkin maksud Anda, antam.` | `Pass` |
| T34 | R4 | \[P1\] `list` | Hanya `antam`, lengkap dengan ID, kategori, jadwal, progres, status | `ID  Nama   Kategori  Rutin      Frekuensi  Jatuh tempo  Terkumpul  Target     Progres           Status`<br>`------------------------------------------------------------------------------------------------------`<br>`1   antam  emas      Rp100.000  1 bulan    2027-01-13   Rp100.000  Rp900.000  [#---------] 11%  Aktif` | `Pass` |
| T51 | R12, N1 | \[P1\] `edit antam target 50000` | Ditolak; saran ubah `rutin` lebih dulu | `` | `` |
| T52 | R12 | \[P1\] `edit antam rutin 900000` | Diterima; tampil nilai sebelum dan sesudah | `` | `` |
| T53 | R12, N1 | \[P1\] `edit antam rutin 900001` | Ditolak; data tidak berubah | `` | `` |
| T55 | R12, N1 | \[P1\] `edit antam warna 1` | Pesan kesalahan dan usage `edit` | `` | `` |
| T72 | R11 | \[P1\] `exit` | Pesan penutup; aplikasi berhenti; data tersimpan | `` | `` |
| T73 | R11 | \[P1\] Ctrl+D (Windows: Ctrl+Z lalu Enter) | Sama seperti `exit` | `` | `` |
| T45 | R6 | \[P2\] `delete antam`, jawab `y` | Status Dihapus; saldo Rp1.000.000; riwayat `SETOR` tetap ada, baris `REFUND` Rp200.000 dicatat | `` | `` |
| T46 | R6 | \[P2\] `delete antam`, jawab `n` | Pesan pembatalan; data tidak berubah | `` | `` |
| T47 | R6, N1 | \[P2\] `delete antam`, `y`; `delete antam` | Perintah kedua: tidak ditemukan; dana tidak dikembalikan dua kali | `` | `` |
| T48 | R12, N1 | \[P2\] `edit antam target 199999` | Ditolak; batas dijelaskan; data tidak berubah | `` | `` |
| T49 | R12 | \[P2\] `edit antam target 200000` | Diterima; status Tercapai | `` | `` |
| T54 | R12, R13 | \[P2\] `edit antam frekuensi 10 hari` | Jatuh tempo H + 10 (dari setoran terakhir); riwayat tidak bertambah | `` | `` |
| T61 | R8, N4 | \[P2\] `export all` | File CSV dibuat dan namanya ditampilkan; `TOTAL_SETOR` 200000, `TOTAL_REFUND` 0 | `` | `` |
| T62 | R8 | \[P2\] `export <YYYY-MM dari H>` | File berisi riwayat bulan tersebut beserta total | `` | `` |
| T63 | R8, N1 | \[P2\] `export 2026-13` | Ditolak; format `YYYY-MM` ditampilkan | `` | `` |
| T66 | R9 | \[P2\] `exit`; buka lagi; `summary` | Saldo Rp800.000, total dana Rp200.000 | `` | `` |
| T29 | R3, N1 | \[P3\] `deposit depo` | Ditolak; pesan target telah terpenuhi | `[!] Rencana 'depo' sudah Tercapai, target telah terpenuhi.` | `Pass` |
| T37 | R4 | \[P3\] `list` | Informasi daftar kosong dan saran `list all` | `` | `` |
| T50 | R12 | \[P3\] `edit depo target 80000` | Status kembali Aktif | `` | `` |
| T28 | R3 | \[P4\] `deposit depo` | Disetor Rp50.000 saja; saldo Rp750.000; status Tercapai | `Setor ke 'depo': Rp50.000. Saldo dompet: Rp750.000`<br>`Terkumpul Rp250.000 dari Rp250.000  [##########] 100%`<br>`Target tercapai! Status rencana: Tercapai.` | `Pass` |
| T39 | R5 | \[P5\] `search alfa` | Hanya `alfa` | `` | `` |
| T40 | R5 | \[P5\] `search BETA` | Hanya `beta` | `` | `` |
| T41 | R5 | \[P5\] `search gama` | Hanya `gama` | `` | `` |
| T42 | R5 | \[P5\] `search obligasi` | Hanya `beta` | `` | `` |
| T43 | R5, N1 | \[P5\] `search zzz` | Pesan rencana tidak ditemukan | `` | `` |
| T35 | R4 | \[P6\] `list` | Hanya `jalan` | `` | `` |
| T36 | R4 | \[P6\] `list all` | `jalan`, `lunas`, `buang`; `buang` memuat tanggal hapus dan dana dikembalikan Rp10.000 | `` | `` |
| T60 | R7 | \[P6\] `summary` | Saldo Rp100.000; total dana Rp50.000; 3 rencana (1 aktif, 1 tercapai, 1 dihapus); 2 setoran; dana enam kategori | `` | `` |
| T67 | N5, N1 | \[P1, lalu ubah header `account.csv` menjadi `salah`\] Jalankan aplikasi | Nama file dan masalahnya ditampilkan; aplikasi keluar; file tidak ditimpa | `` | `` |
| T68 | N5, N1 | \[P1, aplikasi terbuka; buat folder `account.csv.tmp` di folder data\] `topup 100` | Peringatan tampil; operasi batal; file lama utuh | `` | `` |
| T74 | N2 | \[P1, jaringan dimatikan\] `deposit antam`; `summary` | Berjalan normal | `` | `` |
| T30 | R3, N1 | \[`topup 99999`; `plan emas antam 900000 100000`\] `deposit antam` | Ditolak; tampil saldo, kebutuhan, selisih Rp1, saran `topup 1`; saldo tidak negatif | `` | `` |
| T31 | R3 | \[`topup 100000`; `plan emas antam 900000 100000`\] `deposit antam` | Diterima; saldo Rp0 | `` | `` |
| T56 | R13 | \[`plan emas antam 900000 100000 1 minggu`, ubah `created_date` = H - 6 di `plans.csv`, buka lagi\] `list` | Jatuh tempo H + 1, tanpa `TERLAMBAT` | `` | `` |
| T57 | R13 | \[`plan emas antam 900000 100000 1 minggu`, ubah `created_date` = H - 7 di `plans.csv`, buka lagi\] `list` | Jatuh tempo H, tanpa `TERLAMBAT` | `` | `` |
| T58 | R13 | \[`plan emas antam 900000 100000 1 minggu`, ubah `created_date` = H - 8 di `plans.csv`, buka lagi\] `list`; `summary` | `TERLAMBAT 1 hari`; jumlah rencana terlambat 1 | `` | `` |
| T65 | R9, N4 | \[Folder data belum ada\] Jalankan aplikasi | Lokasi data ditampilkan; file CSV baru dibuat; ada pesan file baru | `` | `` |
| T75 | N3 | \[Terminal Windows dan Linux/macOS\] `help`; `list` | Tampilan dan fungsi sama di kedua OS | `` | `` |


Keterangan precondition (dimulai dari folder data kosong, `H` = tanggal pengujian):

* `P0`: tanpa langkah awal (saldo 0, tanpa rencana).
* `P1`: `topup 1000000`; `plan emas antam 900000 100000`.
* `P2`: `P1`; `deposit antam` dua kali.
* `P3`: `topup 50000`; `plan deposito depo 50000 50000`; `deposit depo`.
* `P4`: `topup 1000000`; `plan deposito depo 250000 100000`; `deposit depo` dua kali.
* `P5`: `plan emas alfa 100 10`; `plan obligasi beta 100 10`; `plan reksadana gama 100 10`.
* `P6`: `topup 150000`; `plan emas jalan 900000 100000`; `plan deposito lunas 50000 50000`; `deposit lunas`; `plan obligasi buang 70000 10000`; `deposit buang`; `delete buang` lalu `y`.

## Run 2 (after fixing failed tests)

| ID | Actual | Result |
| :--- | :--- | :--- |
|  |  |  |

## Summary

75 test cases. Run 1: \[X\] pass, \[Y\] fail. Run 2: \[isi hasil uji ulang jika ada perbaikan\].