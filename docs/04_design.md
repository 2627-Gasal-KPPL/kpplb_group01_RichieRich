# Design: RichieRich

## A. Command Design

Aplikasi berjalan dalam mode interaktif di terminal lintas sistem operasi (Windows, Linux, dan macOS) dengan prompt `>`. Saat start, aplikasi menampilkan lokasi data dan petunjuk `help`. Pengguna mengetik perintah satu baris hingga mengetik `exit`.

| Command | Fungsi | Contoh Penggunaan |
| :--- | :--- | :--- |
| `topup <nominal>` | Menambah saldo dompet alokasi | `topup 1.000.000` |
| `plan <kategori> <nama_unik> <target> <nominal_rutin> [<n> <satuan>]` | Membuat rencana target tabungan baru. Frekuensi opsional, default `1 bulan` | `plan emas emas_antam 900000 100000 2 minggu` |
| `deposit <nama_unik>` | Setor rutin sebesar nominal rutin (atau sisa target jika lebih kecil) | `deposit emas_antam` |
| `edit <nama_unik> target <nominal>` | Mengubah target rencana | `edit emas_antam target 1200000` |
| `edit <nama_unik> rutin <nominal>` | Mengubah nominal setor rutin | `edit emas_antam rutin 150000` |
| `edit <nama_unik> frekuensi <n> <satuan>` | Mengubah frekuensi setor | `edit emas_antam frekuensi 1 minggu` |
| `list` | Menampilkan rencana `Aktif` | `list` |
| `list all` | Menampilkan seluruh rencana (`Aktif`, `Tercapai`, `Dihapus`) | `list all` |
| `search <kata_kunci>` | Mencari rencana (selain `Dihapus`) berdasarkan nama unik atau kategori | `search emas` |
| `delete <nama_unik>` | Menghapus rencana setelah konfirmasi `y/N`, mengembalikan dana terkumpul ke dompet, riwayat setoran tetap disimpan | `delete emas_antam` |
| `summary` | Menampilkan ringkasan saldo, total dana, jumlah rencana, jumlah setoran, rencana terlambat, rekap 6 kategori, dan progres serta jadwal tiap rencana | `summary` |
| `export all` | Mengekspor seluruh riwayat ke `export_all.csv` | `export all` |
| `export <YYYY-MM>` | Mengekspor riwayat satu bulan ke `report_<YYYY>_<MM>.csv` | `export 2026-12` |
| `help [command]` | Menampilkan seluruh perintah, atau format satu perintah | `help edit` |
| `exit` | Menyimpan data dan keluar dari aplikasi CLI | `exit` |

**Aturan Input Command:**
- Nama command tidak membedakan huruf besar/kecil dan toleran terhadap spasi berlebih.
- Kategori valid pada `plan`: `emas`, `obligasi`, `reksadana`, `deposito`, `dana_darurat`, dan `agenda_lain`.
- `<nama_unik>` ditulis tanpa spasi (hanya huruf, angka, `_`, atau `-`) dan pencocokan nama tidak membedakan huruf besar/kecil. Nama harus unik di antara rencana yang belum berstatus `Dihapus`; nama rencana yang sudah dihapus boleh dipakai lagi.
- Nominal berupa bilangan bulat positif (`> 0`) dalam Rupiah. Input boleh memakai pemisah ribuan `.` atau `_` dan awalan `Rp` (`1.000.000`, `1_000_000`, `Rp1000000`). Koma ditolak karena ambigu dengan desimal. Nilai di luar jangkauan `long` ditolak.
- Pada `plan` dan `edit`, `nominal_rutin` tidak boleh melebihi `target`.
- Frekuensi berbentuk `<n> <satuan>` dengan `n` bilangan bulat 1–999 dan satuan `hari`, `minggu`, `bulan`, atau `tahun`.
- `edit target` tidak boleh lebih kecil dari dana terkumpul. Jika target diubah menjadi sama dengan dana terkumpul, status menjadi `Tercapai`. Jika target dinaikkan pada rencana `Tercapai`, status kembali `Aktif`.
- Parameter `<YYYY-MM>` pada `export` menggunakan tahun 4 digit dan bulan `01`–`12`.

**Perilaku Frekuensi dan Jatuh Tempo:**
- Frekuensi adalah jadwal, bukan setoran otomatis. Aplikasi CLI tidak berjalan di latar belakang, jadi setoran tetap dilakukan pengguna lewat `deposit`.
- Tanggal acuan = tanggal setoran (`SETOR`) terakhir rencana tersebut, atau `created_date` jika belum pernah menyetor. Jatuh tempo = tanggal acuan + `n` satuan (`AddDays`, `AddDays(7n)`, `AddMonths`, `AddYears`).
- `list` dan `summary` menampilkan `Jatuh tempo: yyyy-MM-dd` dan, jika tanggal hari ini sudah melewatinya, `TERLAMBAT n hari`. Hanya rencana `Aktif` yang punya jadwal.
- `deposit` sebelum jatuh tempo tetap diperbolehkan. Mengubah frekuensi tidak mengubah tanggal acuan.

---

## B. Data Storage

### Format dan Lokasi Penyimpanan
- **Format:** CSV (*Comma-Separated Values*) menggunakan pustaka standar C# (.NET SDK) `System.IO` (`File`, `StreamReader`, `StreamWriter`, `Path.Combine`) tanpa library eksternal agar berjalan offline, lintas sistem operasi, dan mudah dibuka di Microsoft Excel atau Google Sheets. Angka ditulis dengan `CultureInfo.InvariantCulture`.
- **Mekanisme Persistensi:** Seluruh file CSV dimuat otomatis saat aplikasi dimulai (atau dibuat dengan nilai awal kosong jika belum tersedia, disertai pesan "File data baru dibuat"), dan ditulis ulang setiap kali terjadi perubahan data (`topup`, `plan`, `deposit`, `edit`, `delete`).
- **Penulisan Atomik:** Setiap file ditulis ke `<nama>.tmp` lalu dipindahkan dengan `File.Move(tmp, tujuan, overwrite: true)`. Perubahan yang menyentuh lebih dari satu file (`deposit`, `delete`) menulis semua file `.tmp` lebih dulu, baru memindahkannya berurutan, sehingga kegagalan di tengah proses tidak meninggalkan file setengah tertulis.
- **Perlindungan File Rusak:** Jika file CSV rusak saat dimuat, aplikasi menampilkan nama file dan baris bermasalah lalu berhenti (exit code non-nol). Aplikasi tidak pernah melanjutkan dengan data kosong dan tidak menimpa file tersebut.
- **Lokasi File:** Direktori kerja tempat aplikasi dijalankan. Path lengkap ditampilkan saat startup:
  - `account.csv` — saldo dompet, `next_plan_id`, `next_log_id`.
  - `plans.csv` — seluruh rencana tabungan, termasuk yang `Dihapus`.
  - `deposits.csv` — seluruh riwayat setoran dan pengembalian dana.
  - `export_all.csv` dan `report_<YYYY>_<MM>.csv` — hasil perintah `export`.

### Struktur Data dan Contoh CSV

**1. `account.csv`**
- `balance` (`long`): saldo dompet saat ini dalam Rupiah.
- `next_plan_id` (`int`): ID unik berikutnya untuk rencana baru; ID tidak dipakai ulang.
- `next_log_id` (`int`): ID unik berikutnya untuk catatan riwayat.

```csv
balance,next_plan_id,next_log_id
800000,4,6
```

**2. `plans.csv`**
- `id` (`int`): ID unik rencana dari `next_plan_id`.
- `name` (`string`): nama rencana. Unik di antara rencana non-`Dihapus`.
- `category` (`string`): kode salah satu dari enam kategori valid.
- `target_amount` (`long`): nominal target.
- `routine_amount` (`long`): nominal setoran rutin per transaksi.
- `current_amount` (`long`): dana terkumpul. Pada rencana `Dihapus`, nilai ini menjadi catatan dana yang dikembalikan ke dompet.
- `freq_interval` (`int`): jumlah satuan antar setoran (1–999).
- `freq_unit` (`string`): `hari`, `minggu`, `bulan`, atau `tahun`.
- `created_date` (`string`): tanggal pembuatan, format `yyyy-MM-dd`.
- `status` (`string`): `Aktif`, `Tercapai`, atau `Dihapus`. Nilai `Aktif`/`Tercapai` dihitung ulang saat load dari `current_amount` dan `target_amount`, dan nilai di file diabaikan bila berbeda. Hanya `Dihapus` yang tersimpan sebagai state.
- `deleted_date` (`string`): tanggal penghapusan, kosong jika belum dihapus.

```csv
id,name,category,target_amount,routine_amount,current_amount,freq_interval,freq_unit,created_date,status,deleted_date
1,emas_antam,emas,900000,100000,200000,2,minggu,2026-12-09,Aktif,
2,dana_jaga,dana_darurat,300000,150000,300000,1,bulan,2026-12-09,Tercapai,
3,liburan,agenda_lain,500000,100000,100000,1,minggu,2026-12-10,Dihapus,2026-12-12
```

**3. `deposits.csv`**
- `id` (`int`): ID unik dari `next_log_id`.
- `plan_id` (`int`): ID rencana terkait.
- `plan_name` (`string`): nama rencana saat transaksi dicatat.
- `category` (`string`): kode kategori rencana.
- `type` (`string`): `SETOR` untuk setoran rutin, `REFUND` untuk pengembalian dana ke dompet saat rencana dihapus.
- `amount` (`long`): nominal transaksi (selalu positif).
- `deposit_date` (`string`): tanggal transaksi, format `yyyy-MM-dd`.

```csv
id,plan_id,plan_name,category,type,amount,deposit_date
1,1,emas_antam,emas,SETOR,100000,2026-12-09
2,2,dana_jaga,dana_darurat,SETOR,150000,2026-12-10
3,3,liburan,agenda_lain,SETOR,100000,2026-12-11
4,3,liburan,agenda_lain,REFUND,100000,2026-12-12
```

Riwayat tidak pernah dihapus. Untuk rencana yang dihapus, riwayat `SETOR` tetap ada dan baris `REFUND` menjadi catatan penghapusan beserta dana yang dikembalikan. Perubahan `edit` tidak dicatat di riwayat.

**4. `export_all.csv` dan `report_<YYYY>_<MM>.csv`**
- Kolom sama dengan `deposits.csv`, ditambah dua baris ringkasan di akhir: `TOTAL_SETOR` (jumlah seluruh baris `SETOR`) dan `TOTAL_REFUND` (jumlah seluruh baris `REFUND`) pada cakupan ekspor tersebut.

```csv
id,plan_id,plan_name,category,type,amount,deposit_date
1,1,emas_antam,emas,SETOR,100000,2026-12-09
3,3,liburan,agenda_lain,SETOR,100000,2026-12-11
4,3,liburan,agenda_lain,REFUND,100000,2026-12-12
TOTAL_SETOR,,,,,200000,
TOTAL_REFUND,,,,,100000,
```

---

## C. Struktur Kelas OOP

Seluruh kode sumber ditempatkan di `src/Program.cs` dengan konfigurasi proyek pada `src/RichieRich.csproj`, menerapkan prinsip enkapsulasi, pewarisan (*inheritance*), dan polimorfisme:

| Kelas | Jenis | Tanggung Jawab Utama |
| :--- | :--- | :--- |
| `SavingsCategory` | Abstract Base Class | Merepresentasikan kategori tabungan terstandar (`Code`, `DisplayName`, `Description`) serta *factory method* `FromCode(string)` untuk validasi dan pemetaan 6 kategori. |
| `EmasCategory`, `ObligasiCategory`, `ReksadanaCategory`, `DepositoCategory`, `DanaDaruratCategory`, `AgendaLainCategory` | Concrete Subclasses | Mewarisi `SavingsCategory` dan mendefinisikan metadata masing-masing kategori. |
| `FrequencyUnit` | Enum | `Hari`, `Minggu`, `Bulan`, `Tahun`, dengan parsing dari teks. |
| `Frequency` | Value Object | Menyimpan `Interval` dan `Unit`, memvalidasi rentang 1–999, serta menghitung `NextDue(DateTime anchor)`. |
| `DepositType` | Enum | `Setor` dan `Refund`. |
| `Account` | Model Class | Menyimpan `Balance`, `NextPlanId`, `NextLogId`, serta mengelola `TopUp` dan `Deduct` dengan operasi `checked` agar overflow menjadi exception terkendali. |
| `SavingsPlan` | Model Class | Menyimpan atribut rencana (termasuk `Frequency` dan `DeletedDate`), `Status` sebagai properti turunan (`Dihapus` bila `DeletedDate` terisi), persentase progres, `Deposit`, `SetTarget`, `SetRoutine`, `SetFrequency`, `MarkDeleted`, serta `NextDue(lastDepositDate)` dan `DaysOverdue(today)`. |
| `DepositLog` | Model Class | Satu entri riwayat (`Id`, `PlanId`, `PlanName`, `Category`, `Type`, `Amount`, `DepositDate`). |
| `MoneyFormat` | Static Helper | `TryParse` nominal (membuang `.`, `_`, awalan `Rp`, menolak koma dan overflow) serta `Format` ke `Rp1.000.000` dengan format manual agar tidak bergantung ICU tiap OS. |
| `CsvStorageService` | Service Class | Membaca dan menulis `account.csv`, `plans.csv`, `deposits.csv` secara atomik (`.tmp` lalu `File.Move`), inisialisasi file default, validasi struktur CSV (menolak, bukan menimpa, file rusak), dan pembuatan file laporan `export`. |
| `SavingsManager` | Service Class | Logika bisnis inti (`TopUp`, `CreatePlan`, `DepositToPlan`, `EditPlan`, `GetPlans`, `SearchPlans`, `DeletePlan`, `GetSummary`, `ExportDeposits`) dan penyimpanan otomatis lewat `CsvStorageService`. |
| `CommandRegistry` / `Command` | Presentation Helper | Satu daftar `nama → (handler, usage, deskripsi)`. Dispatch, `help`, dan pesan usage saat salah argumen diturunkan dari daftar yang sama sehingga tidak bisa tidak sinkron. |
| `CliApp` | Presentation / Controller Class | Loop prompt `>`, parsing input satu baris, konfirmasi `delete`, pembungkusan `try-catch`, dan output terformat. `ReadLine()` bernilai `null` diperlakukan sebagai `exit`. |


Berikut adalah strukur file dari setiap kelasnya
```
kpplb_group01_RichieRich/
├── docs/
│   ├── 01_plan.md
│   ├── 02_requirements.md
│   ├── 03_use_case/
│   │   ├── use_case_diagram.png
│   │   └── use_cases.md
│   ├── 04_design.md
│   ├── 05_testing.md
│   └── slides.pdf
├── src/
│   └── RichieRich/
│       ├── RichieRich.slnx
│       └── RichieRich/
│           ├── Models/
│           │   ├── Categories/
│           │   │   ├── SavingsCategory.cs          # Abstract base class kategori tabungan
│           │   │   ├── EmasCategory.cs             # Subclass kategori emas
│           │   │   ├── ObligasiCategory.cs         # Subclass kategori obligasi
│           │   │   ├── ReksadanaCategory.cs        # Subclass kategori reksadana
│           │   │   ├── DepositoCategory.cs         # Subclass kategori deposito
│           │   │   ├── DanaDaruratCategory.cs      # Subclass kategori dana_darurat
│           │   │   └── AgendaLainCategory.cs       # Subclass kategori agenda_lain
│           │   ├── Account.cs                      # Model saldo dompet & counter ID
│           │   ├── DepositLog.cs                   # Model entri riwayat SETOR / REFUND
│           │   ├── DepositType.cs                  # Enum: Setor, Refund
│           │   ├── Frequency.cs                    # Value object interval & perhitungan NextDue
│           │   ├── FrequencyUnit.cs                # Enum: Hari, Minggu, Bulan, Tahun
│           │   └── SavingsPlan.cs                  # Model rencana tabungan & status turunan
│           ├── Services/
│           │   ├── CsvStorageService.cs            # Persistensi CSV atomik (.tmp -> File.Move) & export
│           │   └── SavingsManager.cs               # Logika bisnis utama (topup, plan, deposit, dll.)
│           ├── Helpers/
│           │   └── MoneyFormat.cs                  # Parsing & formatting Rupiah (Rp1.000.000)
│           ├── Cli/
│           │   ├── Command.cs                      # Representasi satu perintah (nama, handler, usage, deskripsi)
│           │   ├── CommandRegistry.cs              # Pendaftaran & dispatch daftar perintah CLI
│           │   └── CliApp.cs                       # Loop prompt '>', konfirmasi delete, & try-catch global
│           ├── Program.cs                          # Entry point (Main) & dependency wiring
│           └── RichieRich.csproj                   # Konfigurasi proyek .NET 10.0
├── .gitignore
└── README.md
```
---

## D. Exception Handling

Untuk memenuhi **N1**, `CliApp` menangkap setiap exception dari lapisan validasi, `SavingsManager`, maupun `CsvStorageService` sehingga aplikasi tetap berjalan tanpa *crash*:

| Jenis Exception | Kondisi Pemicu | Penanganan Sistem |
| :--- | :--- | :--- |
| `ArgumentException` | Perintah tidak dikenali, jumlah argumen salah, kategori atau satuan frekuensi di luar daftar valid, format `<nama_unik>` tidak valid, nama sudah terpakai, nominal `<= 0`, `nominal_rutin > target`, target baru `<` dana terkumpul, interval di luar 1–999, atau format `<YYYY-MM>` salah. | Pesan spesifik sesuai parameter yang salah, disertai baris usage perintah tersebut (bukan sekadar "ketik help"). |
| `FormatException` | Nominal atau interval bukan bilangan bulat valid (termasuk koma), atau isi CSV tidak sesuai tipe kolom. | Pesan format angka/data tanpa menghentikan sesi. |
| `OverflowException` | Nominal melebihi jangkauan `long`, atau penjumlahan saldo/dana terkumpul melampaui batas (`checked`). | Operasi dibatalkan, data tidak berubah, pesan "nominal terlalu besar". |
| `KeyNotFoundException` | Nama rencana pada `deposit`, `edit`, atau `delete` tidak ditemukan di antara rencana non-`Dihapus`. | Pesan rencana tidak terdaftar, disertai saran nama yang mengandung teks yang diketik (memakai logika `search`). |
| `InvalidOperationException` | Saldo kurang saat `deposit`, menyetor ke rencana `Tercapai`, atau riwayat kosong saat `export`. | Operasi dibatalkan dan konsistensi data terjaga. Untuk saldo kurang, pesan memuat saldo, kebutuhan, selisih, dan saran `topup <selisih>`. |
| `InvalidDataException` / `IOException` | File CSV rusak, header tidak sesuai, atau gagal diakses saat baca/tulis. | Saat startup: tampilkan file dan baris bermasalah lalu keluar tanpa menimpa file. Saat sesi berjalan: tampilkan peringatan dan batalkan operasi. |
| `Exception` (catch-all) | Kesalahan tak terduga lainnya. | Pesan umum "terjadi kesalahan tak terduga" tanpa menghentikan sesi, sebagai jaring pengaman N1. |

---

## E. Pedoman UX Tampilan

- **Startup:** menampilkan `Data: <path>`, pesan jika file baru dibuat, dan "Ketik `help` untuk daftar perintah".
- **Format uang:** semua output memakai `Rp1.000.000`.
- **Tabel:** lebar kolom dihitung dari isi data (`max(len)` dengan `PadRight`) sehingga nama panjang tidak merusak tata letak.
- **Progres:** bar ASCII `[####------] 40%`, tanpa karakter blok Unicode agar aman di console Windows lama (N3).
- **Jadwal:** kolom `Jatuh tempo` dan penanda `TERLAMBAT n hari` pada `list` dan `summary`.
- **Daftar kosong:** `list` yang kosong padahal ada rencana `Tercapai` atau `Dihapus` menambahkan petunjuk `gunakan 'list all'`.
- **Konfirmasi `delete`:** `Hapus 'emas_antam'? Dana Rp200.000 dikembalikan ke dompet, riwayat setoran tetap tersimpan. (y/N)`. Jawaban selain `y`/`ya` membatalkan operasi dan tidak dianggap error.
- **N4:** batas 1 detik diukur per perintah di dalam sesi, tidak termasuk waktu startup `dotnet run`.