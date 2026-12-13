# RichieRich

Aplikasi pencatat tabungan rutin (DCA) berbasis CLI interaktif dengan perintah satu baris, ditulis dengan C# (.NET, pendekatan OOP). Aplikasi berjalan offline dan menyimpan data secara permanen di file CSV lokal.

Final Project KPPL B, Kelompok 1.

## Fitur

- Mengelola saldo dompet alokasi (`topup`).
- Membuat rencana tabungan pada enam kategori terstandar dengan nama unik, target, setor rutin, dan frekuensi setor.
- Setor rutin (`deposit`) yang memotong saldo otomatis dan menyesuaikan sisa target.
- Melihat daftar, mencari, mengubah, dan menghapus rencana.
- Jatuh tempo setor dan penanda `TERLAMBAT n hari`.
- Ringkasan saldo, dana per kategori, serta progres dan jadwal tiap rencana.
- Ekspor riwayat setoran ke CSV (seluruhnya atau per bulan).
- Data tersimpan otomatis setiap ada perubahan dan dimuat kembali saat aplikasi dijalankan.

## Prasyarat

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) atau lebih baru.
- Terminal pada Windows, Linux, atau macOS.
- Tidak membutuhkan koneksi internet saat aplikasi berjalan.

Cek instalasi .NET:

```bash
dotnet --version
```

## Instalasi

```bash
git clone git@github.com:2627-Gasal-KPPL/kpplb_group01_RichieRich.git
cd kpplb_group01_RichieRich/src/RichieRich/RichieRich
dotnet build
```

## Menjalankan Aplikasi

Dari folder `src/RichieRich/RichieRich`:

```bash
dotnet run
```

Saat start, aplikasi menampilkan lokasi folder data dan petunjuk `help`. Ketik perintah pada prompt `>`, lalu ketik `exit` untuk keluar.

File data (`account.csv`, `plans.csv`, `deposits.csv`) dibuat di **folder tempat aplikasi dijalankan**. Jalankan aplikasi dari folder yang sama agar data sebelumnya terbaca.

## Daftar Perintah

Nama perintah tidak membedakan huruf besar/kecil dan toleran terhadap spasi berlebih.

| Perintah | Fungsi | Contoh |
| :--- | :--- | :--- |
| `topup <nominal>` | Menambah saldo dompet | `topup 1.000.000` |
| `plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | Membuat rencana baru (frekuensi bawaan `1 bulan`) | `plan emas emas_antam 900000 100000 2 minggu` |
| `deposit <nama_unik>` | Setor rutin (atau sisa target jika lebih kecil) | `deposit emas_antam` |
| `edit <nama_unik> target <nominal>` | Mengubah target | `edit emas_antam target 1200000` |
| `edit <nama_unik> rutin <nominal>` | Mengubah nominal setor rutin | `edit emas_antam rutin 150000` |
| `edit <nama_unik> frekuensi <n> <satuan>` | Mengubah frekuensi setor | `edit emas_antam frekuensi 1 minggu` |
| `list` | Menampilkan rencana `Aktif` | `list` |
| `list all` | Menampilkan seluruh rencana (`Aktif`, `Tercapai`, `Dihapus`) | `list all` |
| `search <kata_kunci>` | Mencari rencana berdasarkan nama atau kategori | `search emas` |
| `delete <nama_unik>` | Menghapus rencana setelah konfirmasi `y/N`, dana dikembalikan ke dompet | `delete emas_antam` |
| `summary` | Ringkasan saldo, dana, rencana, dan jadwal | `summary` |
| `export all` | Ekspor seluruh riwayat ke `export_all.csv` | `export all` |
| `export <YYYY-MM>` | Ekspor riwayat satu bulan ke `report_<YYYY>_<MM>.csv` | `export 2026-12` |
| `help [command]` | Menampilkan semua perintah, atau format satu perintah | `help edit` |
| `exit` | Keluar dari aplikasi (Ctrl+D juga berfungsi) | `exit` |

## Aturan Input

- **Kategori:** `emas`, `obligasi`, `reksadana`, `deposito`, `dana_darurat`, `agenda_lain`.
- **Nama rencana (`<nama_unik>`):** hanya huruf, angka, `_`, atau `-` tanpa spasi. Tidak membedakan huruf besar/kecil dan harus unik di antara rencana yang belum dihapus.
- **Nominal:** bilangan bulat positif dalam Rupiah. Boleh memakai pemisah ribuan `.` atau `_` dan awalan `Rp` (`1.000.000`, `1_000_000`, `Rp1000000`). Koma ditolak.
- **Setor rutin** tidak boleh melebihi target.
- **Frekuensi:** `<n> <satuan>` dengan `n` bilangan bulat 1-999 dan satuan `hari`, `minggu`, `bulan`, atau `tahun`.
- **Jadwal bersifat pengingat:** aplikasi tidak menyetor otomatis. Setoran sebelum jatuh tempo tetap diperbolehkan.

## Contoh Penggunaan

```text
> topup 1.000.000
Saldo bertambah Rp1.000.000. Saldo sekarang: Rp1.000.000
> plan emas emas_antam 900000 100000 2 minggu
Rencana dibuat: ID 1, 'emas_antam' (Emas)
  Target Rp900.000 | Setor rutin Rp100.000 | Frekuensi 2 minggu | Dibuat 2026-12-13
  Jatuh tempo setor pertama: 2026-12-27
> deposit emas_antam
Setor ke 'emas_antam': Rp100.000. Saldo dompet: Rp900.000
  Terkumpul Rp100.000 dari Rp900.000  [#---------] 11%
  Jatuh tempo setor berikutnya: 2026-12-27
> list
ID  Nama        Kategori  Rutin      Frekuensi  Jatuh tempo  Terkumpul  Target     Progres           Status
-----------------------------------------------------------------------------------------------------------
1   emas_antam  emas      Rp100.000  2 minggu   2026-12-27   Rp100.000  Rp900.000  [#---------] 11%  Aktif
> exit
Data sudah tersimpan. Sampai jumpa!
```

Kesalahan input ditampilkan sebagai pesan beserta format yang benar, tanpa menutup aplikasi:

```text
> topup 1,5
[!] Nominal tidak boleh memakai koma. Contoh: 1.000.000, 1_000_000, atau Rp1000000.
> topup
[!] Jumlah argumen salah.
  Format: topup <nominal>
```

## Penyimpanan Data

| File | Isi |
| :--- | :--- |
| `account.csv` | Saldo dompet dan counter ID |
| `plans.csv` | Seluruh rencana, termasuk yang `Dihapus` |
| `deposits.csv` | Riwayat setoran (`SETOR`) dan pengembalian dana (`REFUND`) |
| `export_all.csv`, `report_<YYYY>_<MM>.csv` | Hasil perintah `export`, ditambah baris `TOTAL_SETOR` dan `TOTAL_REFUND` |

- Penulisan bersifat atomik (ditulis ke `.tmp` lalu dipindahkan), sehingga tidak ada file yang tertulis setengah.
- Jika file CSV rusak, aplikasi menampilkan nama file dan penyebabnya lalu berhenti **tanpa menimpa file**. Perbaiki file tersebut, atau hapus untuk memulai dari data kosong (seluruh data lama hilang).

## Struktur Proyek

```text
kpplb_group01_RichieRich/
├── docs/                      # plan, requirements, use case, design, testing
├── src/RichieRich/
│   ├── RichieRich.slnx
│   └── RichieRich/
│       ├── Models/            # Account, SavingsPlan, DepositLog, Frequency, kategori
│       ├── Services/          # CsvStorageService, SavingsManager
│       ├── Helpers/           # MoneyFormat
│       ├── Cli/               # Command, CommandRegistry, CliApp
│       ├── Program.cs         # entry point
│       └── RichieRich.csproj
└── README.md
```

## Dokumentasi

- [Plan](docs/01_plan.md)
- [Requirements](docs/02_requirements.md)
- [Use Case](docs/03_use_case/use_cases.md)
- [Design](docs/04_design.md)
- [Testing](docs/05_testing.md)

## Tim

| Anggota | NRP | GitHub |
| :--- | :--- | :--- |
| Wanhardo Jawak | 5025251155 | `wanhardojawak` |
| Benedictus Imanuel Wicaksono | 5025251039 | `xbggnr` |