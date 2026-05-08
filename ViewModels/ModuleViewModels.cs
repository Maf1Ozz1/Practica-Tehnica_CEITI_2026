using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScoalaApp.Models;
using ScoalaApp.Services;

namespace ScoalaApp.ViewModels;

// ──────────────────────────────────────────
//  DASHBOARD
// ──────────────────────────────────────────
public partial class DashboardViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private int     totalStudenti = 0;
    [ObservableProperty] private int     totalGrupe    = 0;
    [ObservableProperty] private int     totalExclusi  = 0;
    [ObservableProperty] private decimal mediaGenerala = 0;
    [ObservableProperty] private int     nrRestantieri = 0;
    [ObservableProperty] private bool    isLoading     = true;

    // ── Eveniment pentru navigare din butoanele "Actiuni rapide" ──
    // MainViewModel se aboneaza la el in LoadDashboard()
    public event Action<string>? NavigateRequested;

    public DashboardViewModel(DatabaseService db)
    {
        _db = db;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var s = await _db.GetDashboardStatsAsync();
            TotalStudenti = s.TotalStudenti;
            TotalGrupe    = s.TotalGrupe;
            TotalExclusi  = s.TotalExclusi;
            MediaGenerala = s.MediaGenerala;
            NrRestantieri = s.NrRestantieri;
        }
        catch { /* DB offline */ }
        finally { IsLoading = false; }
    }

    // Apelat de butoanele din DashboardView
    [RelayCommand]
    private void Navigate(string moduleKey) => NavigateRequested?.Invoke(moduleKey);
}

// ──────────────────────────────────────────
//  STUDENTI (F1, F2)
// ──────────────────────────────────────────
public partial class StudentiViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty] private ObservableCollection<Student> studenti = new();
    [ObservableProperty] private Student?  selectedStudent;
    [ObservableProperty] private Student   formStudent  = new();
    [ObservableProperty] private bool      isLoading    = false;
    [ObservableProperty] private string    searchText   = "";
    [ObservableProperty] private string    statusMsg    = "";
    [ObservableProperty] private bool      showForm     = false;

    public ObservableCollection<Grupa> Grupe { get; } = new();

    public StudentiViewModel(DatabaseService db)
    {
        _db = db;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        StatusMsg = "";
        try
        {
            Studenti = new(await _db.GetStudentiAsync());
            var grupe = await _db.GetGrupeAsync();
            Grupe.Clear();
            foreach (var g in grupe) Grupe.Add(g);
        }
        catch (Exception ex)
        {
            StatusMsg = $"⚠ Eroare la încărcare: {ex.Message}";
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private void ShowAddForm()
    {
        FormStudent = new Student { DataInregistrare = DateTime.Now };
        ShowForm    = true;
        StatusMsg   = "";
    }

    [RelayCommand]
    private void EditStudent()
    {
        if (SelectedStudent is null) return;
        FormStudent = new Student
        {
            StudentId   = SelectedStudent.StudentId,
            CodStudent  = SelectedStudent.CodStudent,
            Nume        = SelectedStudent.Nume,
            Prenume     = SelectedStudent.Prenume,
            DataNastere = SelectedStudent.DataNastere,
            Email       = SelectedStudent.Email,
            Telefon     = SelectedStudent.Telefon,
            GrupaId     = SelectedStudent.GrupaId
        };
        ShowForm = true;
        StatusMsg = "";
    }

    [RelayCommand]
    private async Task SaveStudentAsync()
    {
        // Validare minima
        if (string.IsNullOrWhiteSpace(FormStudent.CodStudent) ||
            string.IsNullOrWhiteSpace(FormStudent.Nume) ||
            string.IsNullOrWhiteSpace(FormStudent.Prenume) ||
            FormStudent.GrupaId == 0)
        {
            StatusMsg = "⚠ Completează câmpurile obligatorii: Cod, Nume, Prenume, Grupă ID.";
            return;
        }

        try
        {
            if (FormStudent.StudentId == 0)
            {
                await _db.InregistreazaStudentAsync(FormStudent);
                StatusMsg = $"✓ Studentul {FormStudent.Prenume} {FormStudent.Nume} a fost înregistrat.";
            }
            else
            {
                await _db.UpdateStudentAsync(FormStudent);
                StatusMsg = "✓ Datele au fost actualizate cu succes.";
            }
            ShowForm = false;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMsg = $"⚠ Eroare: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task ExcludeStudentAsync()
    {
        if (SelectedStudent is null)
        {
            StatusMsg = "⚠ Selectează mai întâi un student din tabel.";
            return;
        }
        try
        {
            await _db.ExcludeStudentAsync(
                SelectedStudent.CodStudent,
                "Exmatriculat pentru restanțe",
                "admin");
            StatusMsg = $"✓ Studentul {SelectedStudent.NumeComplet} a fost exclus și arhivat.";
            SelectedStudent = null;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            StatusMsg = $"⚠ Eroare la excludere: {ex.Message}";
        }
    }

    [RelayCommand]
    private void CancelForm()
    {
        ShowForm  = false;
        StatusMsg = "";
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        IsLoading = true;
        try
        {
            var all = await _db.GetStudentiAsync();
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var q = SearchText.Trim().ToLower();
                Studenti = new(all.Where(
                    s => s.Nume.Contains(q, StringComparison.OrdinalIgnoreCase)
                      || s.Prenume.Contains(q, StringComparison.OrdinalIgnoreCase)
                      || s.CodStudent.Contains(q, StringComparison.OrdinalIgnoreCase)));
            }
            else
            {
                Studenti = new(all);
            }
        }
        catch (Exception ex)
        {
            StatusMsg = $"⚠ Eroare căutare: {ex.Message}";
        }
        finally { IsLoading = false; }
    }
}

// ──────────────────────────────────────────
//  MEDII SEMESTRIALE (F4)
// ──────────────────────────────────────────
public partial class MediiViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    [ObservableProperty] private ObservableCollection<MedieSemestriala> medii = new();
    [ObservableProperty] private bool   isLoading  = false;
    [ObservableProperty] private string statusMsg  = "";
    [ObservableProperty] private int    semestru   = 5;
    [ObservableProperty] private string anAcademic = "2024-2025";

    public MediiViewModel(DatabaseService db) { _db = db; _ = LoadAsync(); }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        StatusMsg = "";
        try
        {
            Medii = new(await _db.GetMediiAsync(Semestru, AnAcademic));
        }
        catch (Exception ex) { StatusMsg = $"⚠ {ex.Message}"; }
        finally { IsLoading = false; }
    }
}

// ──────────────────────────────────────────
//  RESTANTIERI (F3)
// ──────────────────────────────────────────
public partial class RestantieriViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    [ObservableProperty] private ObservableCollection<MedieSemestriala> restantieri = new();
    [ObservableProperty] private bool   isLoading  = false;
    [ObservableProperty] private string statusMsg  = "";
    [ObservableProperty] private int    semestru   = 5;
    [ObservableProperty] private string anAcademic = "2024-2025";

    public RestantieriViewModel(DatabaseService db) { _db = db; _ = LoadAsync(); }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        StatusMsg = "";
        try { Restantieri = new(await _db.GetRestantieriAsync(Semestru, AnAcademic)); }
        catch (Exception ex) { StatusMsg = $"⚠ {ex.Message}"; }
        finally { IsLoading = false; }
    }
}

// ──────────────────────────────────────────
//  STUDENTI EXCELENTI (F5)
// ──────────────────────────────────────────
public partial class ExcelentiViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    [ObservableProperty] private ObservableCollection<MedieSemestriala> studenti = new();
    [ObservableProperty] private bool   isLoading  = false;
    [ObservableProperty] private string statusMsg  = "";
    [ObservableProperty] private int    semestru   = 5;
    [ObservableProperty] private string anAcademic = "2024-2025";

    public ExcelentiViewModel(DatabaseService db) { _db = db; _ = LoadAsync(); }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        StatusMsg = "";
        try { Studenti = new(await _db.GetStudentiExcelentiAsync(Semestru, AnAcademic)); }
        catch (Exception ex) { StatusMsg = $"⚠ {ex.Message}"; }
        finally { IsLoading = false; }
    }
}

// ──────────────────────────────────────────
//  STATISTICI GRUPE (F6 + F7)
// ──────────────────────────────────────────
public partial class StatisticiViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    [ObservableProperty] private ObservableCollection<StatisticaGrupa> mediiGrupe   = new();
    [ObservableProperty] private ObservableCollection<StatisticaGrupa> absenteGrupe = new();
    [ObservableProperty] private bool   isLoading  = false;
    [ObservableProperty] private string statusMsg  = "";
    [ObservableProperty] private int    semestru   = 5;
    [ObservableProperty] private string anAcademic = "2024-2025";

    public StatisticiViewModel(DatabaseService db) { _db = db; _ = LoadAsync(); }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        StatusMsg = "";
        try
        {
            MediiGrupe   = new(await _db.GetMediaPerGrupaAsync(Semestru, AnAcademic));
            AbsenteGrupe = new(await _db.GetAbsentePerGrupaAsync(Semestru, AnAcademic));
        }
        catch (Exception ex) { StatusMsg = $"⚠ {ex.Message}"; }
        finally { IsLoading = false; }
    }
}

// ──────────────────────────────────────────
//  CLASAMENT (F9)
// ──────────────────────────────────────────
public partial class ClasamentViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    [ObservableProperty] private ObservableCollection<MedieSemestriala> topStudenti = new();
    [ObservableProperty] private bool   isLoading  = false;
    [ObservableProperty] private string statusMsg  = "";
    [ObservableProperty] private int    semestru   = 5;
    [ObservableProperty] private string anAcademic = "2024-2025";
    [ObservableProperty] private int    topN       = 10;

    public ClasamentViewModel(DatabaseService db) { _db = db; _ = LoadAsync(); }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        StatusMsg = "";
        try { TopStudenti = new(await _db.GetTopStudentiAsync(Semestru, AnAcademic, TopN)); }
        catch (Exception ex) { StatusMsg = $"⚠ {ex.Message}"; }
        finally { IsLoading = false; }
    }
}

// ──────────────────────────────────────────
//  PURTARE (F10)
// ──────────────────────────────────────────
public partial class PurtareViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    [ObservableProperty] private ObservableCollection<Purtare> purtare = new();
    [ObservableProperty] private bool   isLoading  = false;
    [ObservableProperty] private string statusMsg  = "";
    [ObservableProperty] private int    semestru   = 5;
    [ObservableProperty] private string anAcademic = "2024-2025";

    public PurtareViewModel(DatabaseService db) { _db = db; _ = LoadAsync(); }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        StatusMsg = "";
        try
        {
            Purtare = new(await _db.GetEvidentaPurtareAsync(
                semestru: Semestru, anAcademic: AnAcademic));
        }
        catch (Exception ex) { StatusMsg = $"⚠ {ex.Message}"; }
        finally { IsLoading = false; }
    }
}

// ──────────────────────────────────────────
//  ARHIVA
// ──────────────────────────────────────────
public partial class ArhivaViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    [ObservableProperty] private ObservableCollection<ArhivaStudent> arhiva = new();
    [ObservableProperty] private bool   isLoading = false;
    [ObservableProperty] private string statusMsg = "";

    public ArhivaViewModel(DatabaseService db) { _db = db; _ = LoadAsync(); }

    private async Task LoadAsync()
    {
        IsLoading = true;
        try { Arhiva = new(await _db.GetArhivaAsync()); }
        catch (Exception ex) { StatusMsg = $"⚠ {ex.Message}"; }
        finally { IsLoading = false; }
    }
}

// ──────────────────────────────────────────
//  RAPOARTE & EXPORT (F8)
// ──────────────────────────────────────────
public partial class RapoarteViewModel : ObservableObject
{
    private readonly DatabaseService _db;
    [ObservableProperty] private ObservableCollection<MedieSemestriala> dataExport = new();
    [ObservableProperty] private bool   isLoading  = false;
    [ObservableProperty] private int    semestru   = 5;
    [ObservableProperty] private string anAcademic = "2024-2025";
    [ObservableProperty] private string statusMsg  = "";

    public RapoarteViewModel(DatabaseService db) { _db = db; _ = LoadAsync(); }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsLoading = true;
        StatusMsg = "";
        try
        {
            DataExport = new(await _db.GetStudentiPentruExportAsync(Semestru, AnAcademic, 5));
        }
        catch (Exception ex) { StatusMsg = $"⚠ {ex.Message}"; }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task ExportExcelAsync()
    {
        StatusMsg = "⏳ Se exportă...";
        try
        {
            var svc  = new ExportService();
            var data = await _db.GetStudentiPentruExportAsync(Semestru, AnAcademic, 5);
            var path = svc.ExportToExcel(data.ToList(), Semestru, AnAcademic);
            StatusMsg = $"✓ Excel salvat: {path}";
        }
        catch (Exception ex) { StatusMsg = $"⚠ Eroare export Excel: {ex.Message}"; }
    }

    [RelayCommand]
    private async Task ExportWordAsync()
    {
        StatusMsg = "⏳ Se exportă...";
        try
        {
            var svc  = new ExportService();
            var data = await _db.GetStudentiPentruExportAsync(Semestru, AnAcademic, 5);
            var path = svc.ExportToWord(data.ToList(), Semestru, AnAcademic);
            StatusMsg = $"✓ Word salvat: {path}";
        }
        catch (Exception ex) { StatusMsg = $"⚠ Eroare export Word: {ex.Message}"; }
    }
}
