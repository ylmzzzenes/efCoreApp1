# efCoreApp1

## Türkçe

ASP.NET Core MVC ve Entity Framework Core öğrenmek için geliştirilmiş küçük bir kurs kayıt uygulaması.

### Özellikler

- Öğrenci, öğretmen, kurs ve kurs kayıtları için CRUD işlemleri
- Öğretmen–kurs ve öğrenci–kurs kayıt ilişkileri
- `Include` / `ThenInclude` ile ilişkili verileri sorgulama
- Model binding ve ViewModel kullanımı
- Dependency injection ile `DataContext` kullanımı
- Asenkron veritabanı işlemleri ve EF Core migrations

## English

A small course enrollment application built to learn ASP.NET Core MVC and Entity Framework Core.

### Features

- CRUD operations for students, teachers, courses, and enrollments
- Teacher–course and student–enrollment relationships
- Related data queries using `Include` / `ThenInclude`
- Model binding and view models
- An injected `DataContext`
- Asynchronous database operations and EF Core migrations

## Teknolojiler / Technologies

C# · .NET 8 · ASP.NET Core MVC · Entity Framework Core 9 · SQL Server · Bootstrap 5

## Proje Yapısı / Project Structure

| Klasör / Folder | Görevi / Purpose |
| --- | --- |
| `Controllers` | HTTP istekleri ve işlem akışları / HTTP requests and action flows |
| `Data` | Entity sınıfları ve DataContext / Entities and DataContext |
| `Models` | ViewModel sınıfları / View models |
| `Views` | Razor görünümleri / Razor views |
| `Migrations` | Veritabanı şeması değişiklikleri / Database schema changes |

Tek bir MVC projesidir. Controller'lar, dependency injection üzerinden aldıkları `DataContext` ile veritabanına erişir ve sonuçları Razor View'larına gönderir.

The application uses a single MVC project. Controllers access the database through an injected `DataContext` and pass results to Razor views.

## Çalıştırma / Getting Started

**Gereksinimler:** .NET 8 SDK, SQL Server ve EF Core CLI (`dotnet-ef` 9.x).

**Prerequisites:** .NET 8 SDK, SQL Server, and EF Core CLI (`dotnet-ef` 9.x).

Varsayılan bağlantı Windows üzerindeki SQL Server LocalDB'yi kullanır. Farklı bir SQL Server kullanıyorsanız `appsettings.json` içindeki `ConnectionStrings:efCoreApp1` değerini düzenleyin.

The default connection uses SQL Server LocalDB on Windows. To use another SQL Server instance, update `ConnectionStrings:efCoreApp1` in `appsettings.json`.

```bash
git clone https://github.com/ylmzzzenes/efCoreApp1.git
cd efCoreApp1
dotnet restore
dotnet ef database update
dotnet run
```

Terminalde gösterilen adresi tarayıcıda açın.

Open the URL shown in the terminal.
