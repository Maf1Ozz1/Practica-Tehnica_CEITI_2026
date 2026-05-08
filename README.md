# ScoalaApp — Practica Tehnologică P-2331
## Setup complet în Rider + Avalonia

---

## 1. CERINTE SISTEM
- .NET 8 SDK (https://dotnet.microsoft.com/download/dotnet/8.0)
- Rider 2024+ (JetBrains)
- SQL Server 2019+ sau SQL Server Express
- SSMS 19+

---

## 2. CREARE PROIECT IN RIDER

Deschide Rider → New Solution:
```
Template : Avalonia Application (MVVM)
Name     : ScoalaApp
Framework: .NET 8
```

Dupa creare, **inlocuieste** fisierele din proiect cu cele din acest folder.

---

## 3. STRUCTURA PROIECTULUI

```
ScoalaApp/
├── Program.cs               ← Entry point
├── App.axaml                ← Aplicatie root
├── App.axaml.cs             ← Startup: Splash → Login → Main
│
├── Models/
│   └── Models.cs            ← Toate modelele de date
│
├── Services/
│   ├── DatabaseService.cs   ← Toate query-urile SQL via Dapper
│   └── ExportService.cs     ← Export Excel (ClosedXML) + Word (OpenXml)
│
├── ViewModels/
│   ├── LoginViewModel.cs    ← Autentificare cu SHA-256
│   ├── MainViewModel.cs     ← Navigare intre module
│   └── ModuleViewModels.cs  ← VM pentru fiecare din cele 10 functionalitati
│
├── Views/
│   ├── SplashWindow.axaml   ← SplashScreen animat (3 sec)
│   ├── LoginWindow.axaml    ← Login glass-card
│   ├── MainWindow.axaml     ← Dashboard cu sidebar
│   └── Charts/
│       └── ChartControls.cs ← BarChart, PieChart, LineChart (SkiaSharp)
│
└── Themes/
    ├── Colors.axaml         ← Paleta de culori dark theme
    └── Controls.axaml       ← Stiluri butoane, inputuri, carduri
```

---

## 4. CONFIGURARE BAZA DE DATE

### 4.1 Ruleaza scriptul SQL
In SSMS: deschide `Scoala_DB_P2331.sql` si apasa F5.

### 4.2 Modifica connection string
In `Services/DatabaseService.cs`, linia 16:
```csharp
private const string ConnStr =
    "Server=NUMELE_TAU_SERVER\\SQLEXPRESS;Database=ScoalaDB;" +
    "Trusted_Connection=True;TrustServerCertificate=True;";
```

Inlocuieste `NUMELE_TAU_SERVER` cu numele calculatorului tau.
Poti gasi numele in SSMS la conectare (ex: `LAPTOP-ABC123\SQLEXPRESS`).

---

## 5. INSTALARE NUGET PACKAGES

In Rider → Terminal:
```bash
dotnet add package Avalonia                          --version 11.1.4
dotnet add package Avalonia.Desktop                 --version 11.1.4
dotnet add package Avalonia.Themes.Fluent           --version 11.1.4
dotnet add package Avalonia.Fonts.Inter             --version 11.1.4
dotnet add package Avalonia.ReactiveUI              --version 11.1.4
dotnet add package Avalonia.Controls.DataGrid       --version 11.1.4
dotnet add package CommunityToolkit.Mvvm            --version 8.3.2
dotnet add package Microsoft.Data.SqlClient         --version 5.2.2
dotnet add package Dapper                           --version 2.1.35
dotnet add package SkiaSharp                        --version 2.88.8
dotnet add package SkiaSharp.Views.Avalonia         --version 2.88.8
dotnet add package ClosedXML                        --version 0.102.3
dotnet add package DocumentFormat.OpenXml           --version 3.1.0
dotnet add package BCrypt.Net-Next                  --version 4.0.3
```

Sau le gasesti toate in `ScoalaApp.csproj`.

---

## 6. CREDENTIALE TEST (din baza de date demo)

| Username   | Parola    | Rol      |
|------------|-----------|----------|
| admin      | admin123  | Admin    |
| profesor1  | prof123   | Profesor |
| secretar1  | sec123    | Secretar |

**Nota**: Parolele sunt stocate ca SHA-256 hash in DB.

---

## 7. FUNCTIONALITATI IMPLEMENTATE

| Nr. | Functionalitate                              | Modul               | Status |
|-----|----------------------------------------------|---------------------|--------|
| F1  | Inregistrare student nou                     | Studenti            | ✓ SP   |
| F2  | Excludere student → arhiva                   | Studenti            | ✓ SP   |
| F3  | Lista restantieri alfabetic                  | Restantieri         | ✓ View |
| F4  | Medii + absente nemotivate                   | Medii Semestriale   | ✓ View |
| F5  | Medie > 8.5 si absente ≤ 40                  | Studenti Excelenti  | ✓ View |
| F6  | Media semestriala per grupa                  | Statistici Grupe    | ✓ View |
| F7  | Total absente per grupa                      | Statistici Grupe    | ✓ View |
| F8  | Export Word / Excel cu filtrare              | Rapoarte & Export   | ✓ Srv  |
| F9  | Top studenti descrescator                    | Clasament           | ✓ View |
| F10 | Evidenta purtare                             | Purtare             | ✓ View |

---

## 8. PASII URMATORI (de implementat)

Urmatoarele fisiere AXAML (interfata vizuala pentru fiecare modul)
trebuie create de tine in Views/:

- `Views/Modules/DashboardView.axaml`     — carduri statistici + grafice
- `Views/Modules/StudentiView.axaml`      — DataGrid + form adaugare/editare
- `Views/Modules/MediiView.axaml`         — DataGrid cu filtrare
- `Views/Modules/RestantieriView.axaml`   — DataGrid cu badge-uri
- `Views/Modules/ExcelentiView.axaml`     — DataGrid cu filtre
- `Views/Modules/StatisticiView.axaml`    — DataGrid + SkiaSharp BarChart
- `Views/Modules/ClasamentView.axaml`     — Top list cu medal icons
- `Views/Modules/PurtareView.axaml`       — DataGrid + calificative colorate
- `Views/Modules/ArhivaView.axaml`        — DataGrid readonly
- `Views/Modules/RapoarteView.axaml`      — 3 grafice SkiaSharp + butoane export

---

## 9. COMPILARE SI RULARE

```bash
dotnet build
dotnet run
```

Sau in Rider: Ctrl+F5 (Run fara debug) / F5 (Run cu debug).

---

*Practica Tehnologică | Grupa P-2331 | An III | 2024-2025*
