# Testing: RichieRich

## Test Cases (Run 1)

| ID | Req | Input | Expected | Actual | Result |
| :--- | :--- | :--- | :--- | :--- | :--- |
| T1 | R1 | \[P0\] `topup 500000` | Saldo menjadi Rp500.000 | `Saldo bertambah Rp500.000. Saldo sekarang: Rp500.000` | `Pass` |
| T2 | R1 | \[P0\] `topup Rp1.000_000` | Saldo menjadi Rp1.000.000 | `Saldo bertambah Rp1.000.000. Saldo sekarang: Rp1.000.000` | `Pass` |
| T3 | R1, N1 | \[P0\] `topup 0` | Ditolak dengan pesan dan format benar; saldo tetap 0 | `[!] Nominal harus lebih dari 0.`<br>`Format: topup <nominal>` | `Pass` |
| T4 | R1 | \[P0\] `topup 1` | Saldo menjadi Rp1 | `Saldo bertambah Rp1. Saldo sekarang: Rp1` | `Pass` |
| T5 | R1, N1 | \[P0\] `topup -2` | Ditolak; saldo tidak menjadi negatif | `[!] Nominal harus bilangan bulat positif. Contoh: 1.000.000, 1_000_000, atau Rp1000000.` | `Pass` |
| T6 | R1, N1 | \[P0\] `topup abc` | Ditolak dengan contoh format benar | `[!] Nominal harus bilangan bulat positif. Contoh: 1.000.000, 1_000_000, atau Rp1000000.` | `Pass` |
| T7 | R1, N1 | \[P0\] `topup 1,5` | Ditolak dengan contoh format benar | `[!] Nominal tidak boleh memakai koma. Contoh: 1.000.000, 1_000_000, atau Rp1000000.` | `Pass` |
| T8 | R1, N1 | \[P0\] `topup` | Pesan kesalahan dan baris usage `topup` | `[!] Jumlah argumen salah.`<br>`Format: topup <nominal>` | `Pass` |
| T9 | R1, N1 | \[P0\] `topup 99999999999999999999` | Pesan nominal terlalu besar; aplikasi tetap berjalan | `[!] Nominal terlalu besar. Operasi dibatalkan, data tidak berubah.` | `Pass` |
| T10 | R1 | \[P0\] `topup 100` dua kali | Keduanya diterima; saldo Rp200 | `Saldo bertambah Rp100. Saldo sekarang: Rp100`<br>`Saldo bertambah Rp100. Saldo sekarang: Rp200` | `Pass` |
| T11 | R2, R13 | \[P0\] `plan emas antam 900000 100000` | Rencana Aktif, terkumpul 0, frekuensi 1 bulan, jatuh tempo H + 1 bulan | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp900.000 \| Setor rutin Rp100.000 \| Frekuensi 1 bulan \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2027-01-13` | `Pass` |
| T12 | R2, R13 | \[P0\] `plan emas antam 900000 100000 2 minggu` | Frekuensi 2 minggu, jatuh tempo H + 14 hari | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp900.000 \| Setor rutin Rp100.000 \| Frekuensi 2 minggu \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2026-12-27` | `Pass` |
| T13 | R2, N1 | \[P0\] `plan saham antam 900000 100000` | Ditolak; enam kategori yang diizinkan ditampilkan | `[!] Kategori 'saham' tidak valid. Kategori yang diizinkan: emas, obligasi, reksadana, deposito, dana_darurat, agenda_lain.`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T14 | R2 | \[P0\] `plan emas antam 100 100` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp100 \| Frekuensi 1 bulan \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2027-01-13` | `Pass` |
| T15 | R2, N1 | \[P0\] `plan emas antam 100 101` | Ditolak; rencana tidak dibuat | `[!] Setor rutin tidak boleh melebihi target. (Parameter 'routineAmount')`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T16 | R2, N1 | \[P0\] `plan emas antam 0 1` | Ditolak; rencana tidak dibuat | `[!] Nominal harus lebih dari 0.`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T17 | R2, N1 | \[P0\] `plan emas antam 100 10 1 abad` | Ditolak; satuan yang diizinkan ditampilkan | `[!] Satuan 'abad' tidak valid. Satuan yang diizinkan: hari, minggu, bulan, tahun.`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T18 | R2, R9 | \[P0\] `plan emas <300 huruf a> 100 10`; `exit`; buka lagi; `list` | Aplikasi tidak crash; nama tersimpan utuh (spesifikasi tidak membatasi panjang) | `Rencana dibuat: ID 1, 'aaa...<ada 300>' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 1 bulan \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2027-01-13`<br>`list` setelah buka ulang: `1   aaa...<ada 300>  emas      Rp10   1 bulan    2027-01-13   Rp0        Rp100   [----------] 0%  Aktif` | `Pass` |
| T19 | R2, N1 | \[P0\] `plan emas antam 100 10 0 hari` | Ditolak; batas 1 sampai 999 dan daftar satuan ditampilkan | `[!] Interval frekuensi harus bilangan bulat 1-999. (Parameter 'interval')`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Fail` |
| T20 | R2 | \[P0\] `plan emas antam 100 10 1 hari` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 1 hari \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2026-12-14` | `Pass` |
| T21 | R2 | \[P0\] `plan emas antam 100 10 2 hari` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 2 hari \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2026-12-15` | `Pass` |
| T22 | R2 | \[P0\] `plan emas antam 100 10 998 hari` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 998 hari \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2029-09-06` | `Pass` |
| T23 | R2 | \[P0\] `plan emas antam 100 10 999 hari` | Diterima | `Rencana dibuat: ID 1, 'antam' (Emas)`<br>`Target Rp100 \| Setor rutin Rp10 \| Frekuensi 999 hari \| Dibuat 2026-12-13`<br>`Jatuh tempo setor pertama: 2029-09-07` | `Pass` |
| T24 | R2, N1 | \[P0\] `plan emas antam 100 10 1000 hari` | Ditolak; batas 1 sampai 999 dan daftar satuan ditampilkan | `[!] Interval frekuensi harus bilangan bulat 1-999. (Parameter 'interval')`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Fail` |
| T25 | R2, N1 | \[P0\] `plan emas antam 100 10 2.5 hari` | Ditolak; rencana tidak dibuat | `[!] Interval frekuensi harus bilangan bulat 1-999, contoh: 2 minggu.` | `Pass` |
| T26 | R4 | \[P0\] `list` | Informasi daftar kosong | `Belum ada rencana Aktif.` | `Pass` |
| T27 | R4, N1 | \[P0\] `list semua` | Pesan kesalahan dan format perintah benar | `[!] Opsi 'semua' tidak dikenal. Gunakan 'list' atau 'list all'.`<br>`Format: list [all]` | `Pass` |
| T28 | R5, N1 | \[P0\] `search` | Pesan kesalahan dan format perintah | `[!] Jumlah argumen salah.`<br>`Format: search <kata_kunci>` | `Pass` |
| T29 | R7 | \[P0\] `summary` | Semua nilai 0, tanpa error | `=== Ringkasan RichieRich ===`<br>`Saldo dompet      : Rp0`<br>`Total dana        : Rp0`<br>`Jumlah rencana    : 0 (aktif 0, tercapai 0, dihapus 0)`<br>`Jumlah setoran    : 0`<br>`Rencana terlambat : 0`<br>`emas Rp0, obligasi Rp0, reksadana Rp0, deposito Rp0, dana_darurat Rp0, agenda_lain Rp0` | `Pass` |
| T30 | R8, N1 | \[P0\] `export all` | Pesan riwayat kosong; file tidak dibuat | `[!] Tidak ada riwayat pada cakupan tersebut. File ekspor tidak dibuat.` | `Pass` |
| T31 | R10 | \[P0\] `help` | Semua perintah, sintaks, kategori, dan satuan ditampilkan | `topup`, `plan`, `deposit`, `edit`, `list`, `search`, `delete`, `summary`, `export`, `help`, `exit`<br>`Kategori valid : emas, obligasi, reksadana, deposito, dana_darurat, agenda_lain`<br>`Satuan frekuensi: hari, minggu, bulan, tahun`<br>`Nominal: boleh memakai pemisah . atau _ dan awalan Rp (contoh 1.000.000), tanpa koma.` | `Pass` |
| T32 | R10 | \[P0\] `help edit` | Hanya format perintah `edit` | `edit <nama_unik> target\|rutin <nominal>  \|  edit <nama_unik> frekuensi <n> <satuan>`<br>`Mengubah target, setor rutin, atau frekuensi rencana`<br>`Contoh: edit emas_antam target 1200000` | `Pass` |
| T33 | R10, N1 | \[P0\] `abc` | Pesan kesalahan dan saran `help` | `[!] Perintah 'abc' tidak dikenal. Ketik 'help' untuk daftar perintah.` | `Pass` |
| T34 | R2, N1 | \[P1\] `plan emas ANTAM 900000 100000` | Ditolak; pesan nama harus unik | `[!] Nama 'ANTAM' sudah dipakai rencana lain. Nama rencana harus unik.`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T35 | R3, R13 | \[P1\] `deposit antam` | Saldo Rp900.000, terkumpul Rp100.000, jatuh tempo berikutnya H + 1 bulan | `Setor ke 'antam': Rp100.000. Saldo dompet: Rp900.000`<br>`Terkumpul Rp100.000 dari Rp900.000  [#---------] 11%`<br>`Jatuh tempo setor berikutnya: 2027-01-13` | `Pass` |
| T36 | R3, N1 | \[P1\] `deposit ant` | Pesan rencana tidak ada, menyarankan `antam` | `[!] Rencana 'ant' tidak terdaftar. Mungkin maksud Anda, antam.` | `Pass` |
| T37 | R4 | \[P1\] `list` | Hanya `antam`, lengkap dengan ID, kategori, jadwal, progres, status | `ID  Nama   Kategori  Rutin      Frekuensi  Jatuh tempo  Terkumpul  Target     Progres           Status`<br>`------------------------------------------------------------------------------------------------------`<br>`1   antam  emas      Rp100.000  1 bulan    2027-01-13   Rp100.000  Rp900.000  [#---------] 11%  Aktif` | `Pass` |
| T38 | R12, N1 | \[P1\] `edit antam target 50000` | Ditolak; saran ubah `rutin` lebih dulu | `[!] Target tidak boleh lebih kecil dari setor rutin (Rp100.000). Ubah setor rutin lebih dulu, edit antam rutin <nominal>. (Parameter 'target')`<br>`Format: edit <nama_unik> target\|rutin <nominal>  \|  edit <nama_unik> frekuensi <n> <satuan>` | `Pass` |
| T39 | R12 | \[P1\] `edit antam rutin 900000` | Diterima; tampil nilai sebelum dan sesudah | `Rencana 'antam' diubah: rutin Rp100.000 -> Rp900.000`<br>`Status: Aktif. Jatuh tempo: 2027-01-13` | `Pass` |
| T40 | R12, N1 | \[P1\] `edit antam rutin 900001` | Ditolak; data tidak berubah | `[!] Setor rutin tidak boleh melebihi target (Rp900.000). (Parameter 'routine')`<br>`Format: edit <nama_unik> target\|rutin <nominal>  \|  edit <nama_unik> frekuensi <n> <satuan>` | `Pass` |
| T41 | R12, N1 | \[P1\] `edit antam warna 1` | Pesan kesalahan dan usage `edit` | `[!] Bidang 'warna' tidak dikenal. Pilihan, target, rutin, frekuensi.`<br>`Format: edit <nama_unik> target\|rutin <nominal>  \|  edit <nama_unik> frekuensi <n> <satuan>` | `Pass` |
| T42 | R11 | \[P1\] `exit` | Pesan penutup; aplikasi berhenti; data tersimpan | `Data sudah tersimpan. Sampai jumpa!` | `Pass` |
| T43 | R11 | \[P1\] Ctrl+D (Windows: Ctrl+Z lalu Enter) | Sama seperti `exit` | `Data sudah tersimpan. Sampai jumpa!` | `Pass` |
| T44 | R6 | \[P2\] `delete antam`, jawab `y` | Status Dihapus; saldo Rp1.000.000; riwayat `SETOR` tetap ada, baris `REFUND` Rp200.000 dicatat | `Rencana 'antam' dihapus. Dana Rp200.000 dikembalikan. Saldo dompet: Rp1.000.000`<br>`Jumlah rencana    : 1 (aktif 0, tercapai 0, dihapus 1)`<br>`deposits.csv`: `1,1,antam,emas,SETOR,100000,2026-12-13`; `2,1,antam,emas,SETOR,100000,2026-12-13`; `3,1,antam,emas,REFUND,200000,2026-12-13` | `Pass` |
| T45 | R6 | \[P2\] `delete antam`, jawab `n` | Pesan pembatalan; data tidak berubah | `Penghapusan dibatalkan.`<br>`1   antam  emas      Rp100.000  1 bulan    2027-01-13   Rp200.000  Rp900.000  [##--------] 22%  Aktif` | `Pass` |
| T46 | R6, N1 | \[P2\] `delete antam`, `y`; `delete antam` | Perintah kedua: tidak ditemukan; dana tidak dikembalikan dua kali | `[!] Rencana 'antam' tidak terdaftar.`<br>`Saldo dompet      : Rp1.000.000` (hanya 1 baris `REFUND` Rp200.000) | `Pass` |
| T47 | R12, N1 | \[P2\] `edit antam target 199999` | Ditolak; batas dijelaskan; data tidak berubah | `[!] Target tidak boleh lebih kecil dari dana terkumpul (Rp200.000). (Parameter 'target')`<br>`Format: edit <nama_unik> target\|rutin <nominal>  \|  edit <nama_unik> frekuensi <n> <satuan>` | `Pass` |
| T48 | R12 | \[P2\] `edit antam target 200000` | Diterima; status Tercapai | `Rencana 'antam' diubah: target Rp900.000 -> Rp200.000`<br>`Status: Tercapai. Jatuh tempo: -`<br>`1   antam  emas      Rp100.000  1 bulan    -            Rp200.000  Rp200.000  [##########] 100%  Tercapai` | `Pass` |
| T49 | R12, R13 | \[P2\] `edit antam frekuensi 10 hari` | Jatuh tempo H + 10 (dari setoran terakhir); riwayat tidak bertambah | `Rencana 'antam' diubah: frekuensi 1 bulan -> 10 hari`<br>`Status: Aktif. Jatuh tempo: 2026-12-23`<br>`deposits.csv`: tetap 2 baris `SETOR` | `Pass` |
| T50 | R8, N4 | \[P2\] `export all` | File CSV dibuat dan namanya ditampilkan; `TOTAL_SETOR` 200000, `TOTAL_REFUND` 0 | `Riwayat diekspor ke C:\Users\Ben\kpplb_group01_RichieRich\src\RichieRich\RichieRich\export_all.csv`<br>`TOTAL_SETOR,,,,,200000,`<br>`TOTAL_REFUND,,,,,0,` | `Pass` |
| T51 | R8 | \[P2\] `export <YYYY-MM dari H>` | File berisi riwayat bulan tersebut beserta total | `Riwayat diekspor ke C:\Users\Ben\kpplb_group01_RichieRich\src\RichieRich\RichieRich\report_2026_12.csv`<br>`1,1,antam,emas,SETOR,100000,2026-12-13`<br>`2,1,antam,emas,SETOR,100000,2026-12-13`<br>`TOTAL_SETOR,,,,,200000,`<br>`TOTAL_REFUND,,,,,0,` | `Pass` |
| T52 | R8, N1 | \[P2\] `export 2026-13` | Ditolak; format `YYYY-MM` ditampilkan | `[!] Format bulan '2026-13' tidak valid. Gunakan YYYY-MM, contoh, 2026-12.`<br>`Format: export all\|<YYYY-MM>` | `Pass` |
| T53 | R9 | \[P2\] `exit`; buka lagi; `summary` | Saldo Rp800.000, total dana Rp200.000 | `Saldo dompet      : Rp800.000`<br>`Total dana        : Rp200.000`<br>`Jumlah rencana    : 1 (aktif 1, tercapai 0, dihapus 0)`<br>`Jumlah setoran    : 2` | `Pass` |
| T54 | R3, N1 | \[P3\] `deposit depo` | Ditolak; pesan target telah terpenuhi | `[!] Rencana 'depo' sudah Tercapai, target telah terpenuhi.` | `Pass` |
| T55 | R4 | \[P3\] `list` | Informasi daftar kosong dan saran `list all` | `Belum ada rencana Aktif.`<br>`Ada rencana Tercapai atau Dihapus, gunakan 'list all'.` | `Pass` |
| T56 | R12 | \[P3\] `edit depo target 80000` | Status kembali Aktif | `Rencana 'depo' diubah: target Rp50.000 -> Rp80.000`<br>`Status: Aktif. Jatuh tempo: 2027-01-13`<br>`1   depo  deposito  Rp50.000  1 bulan    2027-01-13   Rp50.000   Rp80.000  [######----] 62%  Aktif` | `Pass` |
| T57 | R3 | \[P4\] `deposit depo` | Disetor Rp50.000 saja; saldo Rp750.000; status Tercapai | `Setor ke 'depo': Rp50.000. Saldo dompet: Rp750.000`<br>`Terkumpul Rp250.000 dari Rp250.000  [##########] 100%`<br>`Target tercapai! Status rencana: Tercapai.` | `Pass` |
| T58 | R5 | \[P5\] `search alfa` | Hanya `alfa` | `1   alfa  emas      Rp10   1 bulan    2027-01-13   Rp0        Rp100   [----------] 0%  Aktif` | `Pass` |
| T59 | R5 | \[P5\] `search BETA` | Hanya `beta` | `2   beta  obligasi  Rp10   1 bulan    2027-01-13   Rp0        Rp100   [----------] 0%  Aktif` | `Pass` |
| T60 | R5 | \[P5\] `search gama` | Hanya `gama` | `3   gama  reksadana  Rp10   1 bulan    2027-01-13   Rp0        Rp100   [----------] 0%  Aktif` | `Pass` |
| T61 | R5 | \[P5\] `search obligasi` | Hanya `beta` | `2   beta  obligasi  Rp10   1 bulan    2027-01-13   Rp0        Rp100   [----------] 0%  Aktif` | `Pass` |
| T62 | R5, N1 | \[P5\] `search zzz` | Pesan rencana tidak ditemukan | `Rencana dengan kata kunci 'zzz' tidak ditemukan.` | `Pass` |
| T63 | R4 | \[P6\] `list` | Hanya `jalan` | `1   jalan  emas      Rp100.000  1 bulan    2027-01-13   Rp0        Rp900.000  [----------] 0%  Aktif` | `Pass` |
| T64 | R4 | \[P6\] `list all` | `jalan`, `lunas`, `buang`; `buang` memuat tanggal hapus dan dana dikembalikan Rp10.000 | `1   jalan  emas      Rp100.000  1 bulan    2027-01-13   Rp0        Rp900.000  [----------] 0%    Aktif`<br>`2   lunas  deposito  Rp50.000   1 bulan    -            Rp50.000   Rp50.000   [##########] 100%  Tercapai`<br>`3   buang  obligasi  Rp10.000   1 bulan    -            Rp10.000   Rp70.000   [#---------] 14%   Dihapus 2026-12-13, dikembalikan Rp10.000` | `Pass` |
| T65 | R7 | \[P6\] `summary` | Saldo Rp100.000; total dana Rp50.000; 3 rencana (1 aktif, 1 tercapai, 1 dihapus); 2 setoran; dana enam kategori | `Saldo dompet      : Rp100.000`<br>`Total dana        : Rp50.000`<br>`Jumlah rencana    : 3 (aktif 1, tercapai 1, dihapus 1)`<br>`Jumlah setoran    : 2`<br>`Rencana terlambat : 0`<br>`emas Rp0, obligasi Rp0, reksadana Rp0, deposito Rp50.000, dana_darurat Rp0, agenda_lain Rp0` | `Pass` |
| T66 | N5, N1 | \[P7\] Jalankan aplikasi | Nama file dan masalahnya ditampilkan; aplikasi keluar; file tidak ditimpa | `Gagal memuat data: account.csv, header tidak sesuai (seharusnya 'balance,next_plan_id,next_log_id').`<br>`File tidak diubah. Perbaiki file tersebut lalu jalankan ulang aplikasi.`<br>Isi `account.csv` tetap: `salah` / `1000000,2,1` | `Pass` |
| T67 | N5, N1 | \[P8\] `topup 100` | Peringatan tampil; operasi batal; file lama utuh | `[!] Peringatan: Gagal menyimpan data, Access to the path '<folder data>/account.csv.tmp' is denied. Operasi dibatalkan, data sebelumnya tetap utuh.`<br>`summary` sesudahnya: `Saldo dompet      : Rp1.000.000` (`topup 100` tidak masuk)<br>Isi `account.csv` tetap: `balance,next_plan_id,next_log_id` / `1000000,2,1` (dijalankan di Linux) | `Pass` |
| T68 | N2 | \[P9\] `deposit antam`; `summary` | Berjalan normal | `Setor ke 'antam': Rp100.000. Saldo dompet: Rp900.000`<br>`Saldo dompet      : Rp900.000`<br>`Total dana        : Rp100.000`<br>`Jumlah rencana    : 1 (aktif 1, tercapai 0, dihapus 0)`<br>`Jumlah setoran    : 1` | `Pass` |
| T69 | R3, N1 | \[P10\] `deposit antam` | Ditolak; tampil saldo, kebutuhan, selisih Rp1, saran `topup 1`; saldo tidak negatif | `[!] Saldo tidak cukup. Saldo Rp99.999, dibutuhkan Rp100.000, kurang Rp1. Saran: topup 1` | `Pass` |
| T70 | R3 | \[P11\] `deposit antam` | Diterima; saldo Rp0 | `Setor ke 'antam': Rp100.000. Saldo dompet: Rp0`<br>`Terkumpul Rp100.000 dari Rp900.000  [#---------] 11%`<br>`Jatuh tempo setor berikutnya: 2027-01-13` | `Pass` |
| T71 | R13 | \[P12\] `list` | Jatuh tempo H + 1, tanpa `TERLAMBAT` | `1   antam  emas      Rp100.000  1 minggu   2026-12-14   Rp0        Rp900.000  [----------] 0%  Aktif` | `Pass` |
| T72 | R13 | \[P13\] `list` | Jatuh tempo H, tanpa `TERLAMBAT` | `1   antam  emas      Rp100.000  1 minggu   2026-12-13   Rp0        Rp900.000  [----------] 0%  Aktif` | `Pass` |
| T73 | R13 | \[P14\] `list`; `summary` | `TERLAMBAT 1 hari`; jumlah rencana terlambat 1 | `1   antam  emas      Rp100.000  1 minggu   2026-12-12 TERLAMBAT 1 hari  Rp0        Rp900.000  [----------] 0%  Aktif`<br>`Rencana terlambat : 1` | `Pass` |
| T74 | R9, N4 | \[P15\] Jalankan aplikasi | Lokasi data ditampilkan; file CSV baru dibuat; ada pesan file baru | `Data: C:\Users\Ben\AppData\Local\Temp\richierich_p15_20261213143821`<br>`File data baru dibuat.`<br>`Selamat datang di RichieRich. Ketik 'help' untuk daftar perintah.`<br>File dibuat: `account.csv`, `deposits.csv`, `plans.csv` | `Pass` |
| T75 | N3 | \[P16\] `help`; `list` | Tampilan dan fungsi sama di kedua OS | Linux (Ubuntu 24.04, .NET 10): `help` menampilkan tabel Perintah/Fungsi (11 perintah), `Kategori valid : emas, obligasi, reksadana, deposito, dana_darurat, agenda_lain`, `Satuan frekuensi: hari, minggu, bulan, tahun`, dan baris `Nominal: ...`; `list` menampilkan `Belum ada rencana Aktif.`<br>Windows: teks sama dengan hasil T26 dan T31 | `Pass` |

Keterangan precondition (dimulai dari folder data kosong, `H` = tanggal pengujian):

* `P0`: tanpa langkah awal (saldo 0, tanpa rencana).
* `P1`: `topup 1000000`; `plan emas antam 900000 100000`.
* `P2`: `P1`; `deposit antam` dua kali.
* `P3`: `topup 50000`; `plan deposito depo 50000 50000`; `deposit depo`.
* `P4`: `topup 1000000`; `plan deposito depo 250000 100000`; `deposit depo` dua kali.
* `P5`: `plan emas alfa 100 10`; `plan obligasi beta 100 10`; `plan reksadana gama 100 10`.
* `P6`: `topup 150000`; `plan emas jalan 900000 100000`; `plan deposito lunas 50000 50000`; `deposit lunas`; `plan obligasi buang 70000 10000`; `deposit buang`; `delete buang` lalu `y`.
* `P7`: `P1`, lalu ubah header `account.csv` menjadi `salah`.
* `P8`: `P1`, aplikasi terbuka; buat folder `account.csv.tmp` di folder data.
* `P9`: `P1`, jaringan dimatikan.
* `P10`: `topup 99999`; `plan emas antam 900000 100000`.
* `P11`: `topup 100000`; `plan emas antam 900000 100000`.
* `P12`: `plan emas antam 900000 100000 1 minggu`, ubah `created_date` = H - 6 di `plans.csv`, buka lagi.
* `P13`: `plan emas antam 900000 100000 1 minggu`, ubah `created_date` = H - 7 di `plans.csv`, buka lagi.
* `P14`: `plan emas antam 900000 100000 1 minggu`, ubah `created_date` = H - 8 di `plans.csv`, buka lagi.
* `P15`: folder data belum ada.
* `P16`: terminal Windows dan Linux/macOS.

## Run 2 (after fixing failed tests)

| ID | Actual | Result |
| :--- | :--- | :--- |
| T19 | `[!] Interval frekuensi harus bilangan bulat 1-999. Satuan yang diizinkan: hari, minggu, bulan, tahun. (Parameter 'interval')`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |
| T24 | `[!] Interval frekuensi harus bilangan bulat 1-999. Satuan yang diizinkan: hari, minggu, bulan, tahun. (Parameter 'interval')`<br>`Format: plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | `Pass` |

## Summary

75 test cases. Run 1: 73 pass, 2 fail (T19, T24). Run 2: T19 dan T24 diuji ulang setelah perbaikan pesan di `Frequency.cs`, keduanya pass; seluruh 75 test case pass.