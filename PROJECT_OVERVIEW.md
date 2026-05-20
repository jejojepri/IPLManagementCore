# IPLManagementCore

## Ringkasan Proyek
IPLManagementCore adalah aplikasi ASP.NET Core MVC untuk manajemen iuran lingkungan perumahan. Aplikasi ini menyediakan fitur data warga, data pembayaran, master jenis pembayaran, laporan, dan pengaturan data perumahan.

## Teknologi
- ASP.NET Core MVC (.NET 9.0)
- Entity Framework Core 8.0.20
- SQL Server (via EF Core SqlServer)
- Hangfire untuk job/background processing
- Razor Views untuk UI

## Struktur Utama
- `Controllers/`
  - `AccountController.cs` — login, logout, profil, riwayat pembayaran
  - `DashboardController.cs` — halaman dashboard utama
  - `HousingController.cs` — pengelolaan informasi perumahan dan logo
  - `PaymentController.cs` — pengelolaan pembayaran dan bukti upload
  - `PaymentTypeController.cs` — master jenis pembayaran
  - `ReportController.cs` — laporan
  - `ResidentController.cs` — CRUD data warga

- `Models/`
  - Domain model seperti `Resident`, `Payment`, `Bill`, `PaymentDetail`, `Setting`, `NotificationLog`

- `Data/`
  - `AppDbContext.cs` — konfigurasi EF Core dan DbSet

- `Views/`
  - Razor views untuk masing-masing controller
  - `Views/Shared/_Layout.cshtml` — layout global sidebar dan topbar

- `wwwroot/`
  - Assets statis CSS, JS, dan upload file

- `sql/`
  - Skrip SQL pendukung, termasuk skema dan data awal

## Fitur Utama
- otentikasi dan profil pengguna
- manajemen data warga
- manajemen pembayaran dan upload bukti pembayaran
- master jenis pembayaran untuk admin
- laporan pembayaran
- data perumahan: nama, alamat, logo
- tampilan sidebar responsive dengan tema hijau dan ikon menu

## Konfigurasi dan Build
1. Pastikan .NET SDK 9.0 sudah terpasang.
2. Buka project di Visual Studio atau jalankan dari command line.

```powershell
cd c:\Support\ProjectBelajar\IPL\IPLManagementCore
dotnet restore
dotnet build
```

3. Jalankan aplikasi:

```powershell
dotnet run
```

## Notes
- File upload disimpan di `wwwroot/uploads/` dan path disimpan di database.
- Informasi perumahan (nama, alamat, logo) disimpan dalam tabel `Settings`.
- Repo GitHub: https://github.com/jejojepri/IPLManagementCore
