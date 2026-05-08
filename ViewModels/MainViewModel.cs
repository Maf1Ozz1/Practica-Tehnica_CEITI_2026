using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScoalaApp.Models;
using ScoalaApp.Services;

namespace ScoalaApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _db = new();

    [ObservableProperty] private string  currentUsername     = "";
    [ObservableProperty] private string  currentRole         = "";
    [ObservableProperty] private string  userInitials        = "";
    [ObservableProperty] private string  currentDate         = "";
    [ObservableProperty] private string  activeModuleTitle   = "Dashboard";
    [ObservableProperty] private string  activeModuleSubtitle = "Vizualizare generala a sistemului";
    [ObservableProperty] private object? activeView;

    public ObservableCollection<MenuItem> MenuItems { get; } = new();

    public MainViewModel(string username = "admin", string role = "Admin")
    {
        CurrentUsername = username;
        CurrentRole     = role;
        UserInitials    = username.Length >= 2
            ? username[..2].ToUpper()
            : username.ToUpper();

        CurrentDate = DateTime.Now.ToString("dd MMMM yyyy");

        BuildMenu();
        LoadDashboard();
    }

    private void BuildMenu()
    {
        MenuItems.Add(new MenuItem { Icon = "🏠", IconBackground = "#00D4FF18", Title = "Dashboard",           ModuleKey = "dashboard" });
        MenuItems.Add(new MenuItem { Icon = "👤", IconBackground = "#7C3AED18", Title = "Studenti",            ModuleKey = "studenti" });
        MenuItems.Add(new MenuItem { Icon = "📋", IconBackground = "#10B98118", Title = "Medii Semestriale",   ModuleKey = "medii" });
        MenuItems.Add(new MenuItem { Icon = "⚠️", IconBackground = "#EF444418", Title = "Restanțieri",         ModuleKey = "restantieri" });
        MenuItems.Add(new MenuItem { Icon = "⭐", IconBackground = "#F59E0B18", Title = "Studenți Excelenți",  ModuleKey = "excelenti" });
        MenuItems.Add(new MenuItem { Icon = "📊", IconBackground = "#00D4FF18", Title = "Statistici Grupe",    ModuleKey = "statistici" });
        MenuItems.Add(new MenuItem { Icon = "🏆", IconBackground = "#7C3AED18", Title = "Clasament",           ModuleKey = "clasament" });
        MenuItems.Add(new MenuItem { Icon = "🛡️", IconBackground = "#10B98118", Title = "Purtare",             ModuleKey = "purtare" });
        MenuItems.Add(new MenuItem { Icon = "🗄️", IconBackground = "#EF444418", Title = "Arhivă Excluși",      ModuleKey = "arhiva" });
        MenuItems.Add(new MenuItem { Icon = "📄", IconBackground = "#F59E0B18", Title = "Rapoarte & Export",   ModuleKey = "rapoarte" });
    }

    [RelayCommand]
    private void SelectModule(MenuItem item)
    {
        ActiveModuleTitle = item.Title;

        switch (item.ModuleKey)
        {
            case "dashboard":
                ActiveModuleSubtitle = "Vizualizare generala a sistemului";
                LoadDashboard();
                break;
            case "studenti":
                ActiveModuleSubtitle = "Gestiunea inregistrarilor studentilor";
                ActiveView = new StudentiViewModel(_db);
                break;
            case "medii":
                ActiveModuleSubtitle = "Medii semestriale si absente nemotivate";
                ActiveView = new MediiViewModel(_db);
                break;
            case "restantieri":
                ActiveModuleSubtitle = "F3 — Lista restantierilor ordonati alfabetic";
                ActiveView = new RestantieriViewModel(_db);
                break;
            case "excelenti":
                ActiveModuleSubtitle = "F5 — Studenti cu medie > 8.5 si absente ≤ 40";
                ActiveView = new ExcelentiViewModel(_db);
                break;
            case "statistici":
                ActiveModuleSubtitle = "F6 & F7 — Statistici per grupe";
                ActiveView = new StatisticiViewModel(_db);
                break;
            case "clasament":
                ActiveModuleSubtitle = "F9 — Top studenti, ordine descrescatoare";
                ActiveView = new ClasamentViewModel(_db);
                break;
            case "purtare":
                ActiveModuleSubtitle = "F10 — Evidenta purtarii studentilor";
                ActiveView = new PurtareViewModel(_db);
                break;
            case "arhiva":
                ActiveModuleSubtitle = "Studenti exclusi si arhivati";
                ActiveView = new ArhivaViewModel(_db);
                break;
            case "rapoarte":
                ActiveModuleSubtitle = "F8 — Rapoarte cu grafice, export Word/Excel";
                ActiveView = new RapoarteViewModel(_db);
                break;
        }
    }

    private void LoadDashboard()
    {
        ActiveView = new DashboardViewModel(_db);
    }
}
