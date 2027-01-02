# Library System (`library-reem`)

Choose your language: [English](#english) | [العربية](#العربية) | [Français](#français)

---

## English

ASP.NET Core 10 + EF Core + SQL Server library management system.

### Prerequisites
- .NET SDK 10.0
- SQL Server / SQL Server Express (`localhost\SQLEXPRESS05` or your configured connection string)

### Setup & Run
```powershell
git clone [https://github.com/rayanzaatari/library-reem.git](https://github.com/rayanzaatari/library-reem.git)
cd library-reem
dotnet restore
dotnet ef database update --startup-project LibrarySystem.Web --project LibrarySystem.Infrastructure
dotnet test
dotnet run --project LibrarySystem.Web
```

### Demo Data (Development Only)
In `Development`, startup runs `IdentitySeeder` and `DemoDataSeeder` (idempotent; skips if books already exist). Set `DemoData:Enabled` to `false` in configuration to disable it.

### Database Diagram
![Database Diagram](docs/screenshots/diagram-0.png)

---

## العربية

نظام إدارة مكتبة مبني على ASP.NET Core 10 و EF Core و SQL Server.

### المتطلبات
- .NET SDK 10.0
- SQL Server / SQL Server Express (`localhost\SQLEXPRESS05` أو سلسلة الاتصال الخاصة بك)

### التثبيت والتشغيل
```powershell
git clone [https://github.com/rayanzaatari/library-reem.git](https://github.com/rayanzaatari/library-reem.git)
cd library-reem
dotnet restore
dotnet ef database update --startup-project LibrarySystem.Web --project LibrarySystem.Infrastructure
dotnet test
dotnet run --project LibrarySystem.Web
```

### بيانات تجريبية (للتطوير فقط)
في بيئة `Development` يتم تشغيل `IdentitySeeder` و `DemoDataSeeder` بشكل آمن ومتكرر دون تكرار الكتب. اضبط `DemoData:Enabled` على `false` لتعطيلها.

### مخطط قاعدة البيانات
![مخطط قاعدة البيانات](docs/screenshots/diagram-0.png)

---

## Français

Système de gestion de bibliothèque basé sur ASP.NET Core 10, EF Core et SQL Server.

### Prérequis
- .NET SDK 10.0
- SQL Server / SQL Server Express (`localhost\SQLEXPRESS05` ou votre chaîne de connexion)

### Installation et exécution
```powershell
git clone [https://github.com/rayanzaatari/library-reem.git](https://github.com/rayanzaatari/library-reem.git)
cd library-reem
dotnet restore
dotnet ef database update --startup-project LibrarySystem.Web --project LibrarySystem.Infrastructure
dotnet test
dotnet run --project LibrarySystem.Web
```

### Données de démonstration (Développement uniquement)
En environnement `Development`, le démarrage exécute `IdentitySeeder` et `DemoDataSeeder` de manière idempotente. Définissez `DemoData:Enabled` sur `false` pour désactiver.

### Schéma de base de données
![Schéma de base de données](docs/screenshots/diagram-0.png)
