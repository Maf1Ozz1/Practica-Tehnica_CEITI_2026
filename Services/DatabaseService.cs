using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using ScoalaApp.Models;

namespace ScoalaApp.Services;

public class DatabaseService
{
    // ══════════════════════════════════════════════════════
    //  CONNECTION STRING — incearca varianta care functioneaza
    // ══════════════════════════════════════════════════════

    // VARIANTA 1 — punct (.) = localhost cu nume instanta
    //private const string ConnStr =
       // @"Server=MAF1OZZ1\SQLEXPRESS;Database=ScoalaDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // VARIANTA 2 — daca varianta 1 nu merge, incearca asta:
  //  private const string ConnStr =
      //  @"Server=.\SQLEXPRESS;Database=ScoalaDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // VARIANTA 3 — cu numele calculatorului tau exact (fara dublu backslash):
     //private const string ConnStr =
     //    @"Server=MAF1OZZ1\SQLEXPRESS;Database=ScoalaDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // VARIANTA 4 — port explicit (daca stii portul SQL din SSMS):
    // private const string ConnStr =
      //  @"Server=localhost,1433;Database=ScoalaDB;Trusted_Connection=True;TrustServerCertificate=True;";

    // VARIANTA 5 — fara instanta numita (SQL Server Default Instance):
     private const string ConnStr =
         @"Server=localhost;Database=ScoalaDB;Trusted_Connection=True;TrustServerCertificate=True;";

    private SqlConnection CreateConnection() => new(ConnStr);

    // ── Test rapid de conexiune ──
    public async Task<string> TestConnectionAsync()
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync();
            var version = await conn.QueryFirstAsync<string>("SELECT @@VERSION");
            return $"✓ Conectat! SQL Server: {version[..50]}...";
        }
        catch (Exception ex)
        {
            return $"✗ Eroare: {ex.Message}";
        }
    }

    // ────────────────────────────────────────────
    //  AUTENTIFICARE
    // ────────────────────────────────────────────
    public async Task<LoginResult?> LoginAsync(string username, string passwordHash)
    {
        await using var conn = CreateConnection();
        var result = await conn.QueryFirstOrDefaultAsync<LoginResult>(
            "EXEC sp_Login @username, @parola_hash",
            new { username, parola_hash = passwordHash });
        return result;
    }

    // ────────────────────────────────────────────
    //  STUDENTI — CRUD
    // ────────────────────────────────────────────
    public async Task<IEnumerable<Student>> GetStudentiAsync(int? grupaId = null)
    {
        await using var conn = CreateConnection();
        var sql = grupaId.HasValue
            ? "SELECT s.*, g.denumire AS GrupaDenumire FROM Studenti s JOIN Grupe g ON s.grupa_id=g.grupa_id WHERE s.activ=1 AND s.grupa_id=@grupaId ORDER BY s.nume, s.prenume"
            : "SELECT s.*, g.denumire AS GrupaDenumire FROM Studenti s JOIN Grupe g ON s.grupa_id=g.grupa_id WHERE s.activ=1 ORDER BY s.nume, s.prenume";
        return await conn.QueryAsync<Student>(sql, new { grupaId });
    }

    public async Task<int> InregistreazaStudentAsync(Student s)
    {
        await using var conn = CreateConnection();
        var p = new DynamicParameters();
        p.Add("@cod_student",    s.CodStudent);
        p.Add("@nume",           s.Nume);
        p.Add("@prenume",        s.Prenume);
        p.Add("@data_nastere",   s.DataNastere);
        p.Add("@email",          s.Email);
        p.Add("@telefon",        s.Telefon);
        p.Add("@grupa_id",       s.GrupaId);
        p.Add("@student_id_out", dbType: DbType.Int32, direction: ParameterDirection.Output);
        await conn.ExecuteAsync("sp_InregistreazaStudent", p, commandType: CommandType.StoredProcedure);
        return p.Get<int>("@student_id_out");
    }

    public async Task ExcludeStudentAsync(string codStudent, string motiv, string exclusDe)
    {
        await using var conn = CreateConnection();
        await conn.ExecuteAsync("sp_ExcludeStudent",
            new { cod_student = codStudent, motiv, exclus_de = exclusDe },
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateStudentAsync(Student s)
    {
        await using var conn = CreateConnection();
        await conn.ExecuteAsync(@"
            UPDATE Studenti
               SET cod_student=@CodStudent, nume=@Nume, prenume=@Prenume,
                   data_nastere=@DataNastere, email=@Email, telefon=@Telefon, grupa_id=@GrupaId
             WHERE student_id=@StudentId", s);
    }

    // ────────────────────────────────────────────
    //  GRUPE
    // ────────────────────────────────────────────
    public async Task<IEnumerable<Grupa>> GetGrupeAsync()
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<Grupa>("SELECT * FROM Grupe ORDER BY denumire");
    }

    // ────────────────────────────────────────────
    //  MEDII SEMESTRIALE (F4)
    // ────────────────────────────────────────────
    public async Task<IEnumerable<MedieSemestriala>> GetMediiAsync(int? semestru = null, string? anAcademic = null, int? grupaId = null)
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<MedieSemestriala>("sp_GetMediiSemestriale",
            new { semestru, an_academic = anAcademic, grupa_id = grupaId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task SaveMedieAsync(MedieSemestriala m)
    {
        await using var conn = CreateConnection();
        await conn.ExecuteAsync(@"
            MERGE MediiSemestriale AS t
            USING (SELECT @StudentId s, @Semestru sem, @AnAcademic an) AS src(s,sem,an)
            ON t.student_id=src.s AND t.semestru=src.sem AND t.an_academic=src.an
            WHEN MATCHED    THEN UPDATE SET medie=@Medie, ore_absente_nm=@OreAbsenteNm
            WHEN NOT MATCHED THEN INSERT(student_id,semestru,an_academic,medie,ore_absente_nm)
                                  VALUES(@StudentId,@Semestru,@AnAcademic,@Medie,@OreAbsenteNm);", m);
    }

    // ────────────────────────────────────────────
    //  F3 — RESTANTIERI
    // ────────────────────────────────────────────
    public async Task<IEnumerable<MedieSemestriala>> GetRestantieriAsync(int? semestru = null, string? anAcademic = null)
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<MedieSemestriala>("sp_GetRestantieri",
            new { semestru, an_academic = anAcademic, grupa_id = (int?)null },
            commandType: CommandType.StoredProcedure);
    }

    // ────────────────────────────────────────────
    //  F5 — STUDENTI EXCELENTI
    // ────────────────────────────────────────────
    public async Task<IEnumerable<MedieSemestriala>> GetStudentiExcelentiAsync(int? semestru = null, string? anAcademic = null)
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<MedieSemestriala>("sp_GetStudentiExcelenti",
            new { semestru, an_academic = anAcademic },
            commandType: CommandType.StoredProcedure);
    }

    // ────────────────────────────────────────────
    //  F6 — MEDIA PER GRUPA
    // ────────────────────────────────────────────
    public async Task<IEnumerable<StatisticaGrupa>> GetMediaPerGrupaAsync(int? semestru = null, string? anAcademic = null)
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<StatisticaGrupa>("sp_GetMediaPerGrupa",
            new { semestru, an_academic = anAcademic },
            commandType: CommandType.StoredProcedure);
    }

    // ────────────────────────────────────────────
    //  F7 — ABSENTE PER GRUPA
    // ────────────────────────────────────────────
    public async Task<IEnumerable<StatisticaGrupa>> GetAbsentePerGrupaAsync(int? semestru = null, string? anAcademic = null)
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<StatisticaGrupa>("sp_GetAbsentePerGrupa",
            new { semestru, an_academic = anAcademic },
            commandType: CommandType.StoredProcedure);
    }

    // ────────────────────────────────────────────
    //  F8 — DATE PENTRU EXPORT
    // ────────────────────────────────────────────
    public async Task<IEnumerable<MedieSemestriala>> GetStudentiPentruExportAsync(int semestru, string anAcademic, int topN = 5)
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<MedieSemestriala>("sp_GetStudentiPentruExport",
            new { semestru, an_academic = anAcademic, top_n = topN },
            commandType: CommandType.StoredProcedure);
    }

    // ────────────────────────────────────────────
    //  F9 — TOP STUDENTI
    // ────────────────────────────────────────────
    public async Task<IEnumerable<MedieSemestriala>> GetTopStudentiAsync(int semestru, string anAcademic, int topN = 10)
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<MedieSemestriala>("sp_GetTopStudenti",
            new { semestru, an_academic = anAcademic, top_n = topN },
            commandType: CommandType.StoredProcedure);
    }

    // ────────────────────────────────────────────
    //  F10 — PURTARE
    // ────────────────────────────────────────────
    public async Task<IEnumerable<Purtare>> GetEvidentaPurtareAsync(int? studentId = null, int? semestru = null, string? anAcademic = null)
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<Purtare>("sp_GetEvidentaPurtare",
            new { student_id = studentId, semestru, an_academic = anAcademic, grupa_id = (int?)null },
            commandType: CommandType.StoredProcedure);
    }

    public async Task SavePurtareAsync(Purtare p)
    {
        await using var conn = CreateConnection();
        await conn.ExecuteAsync(@"
            MERGE Purtare AS t
            USING (SELECT @StudentId s, @Semestru sem, @AnAcademic an) AS src(s,sem,an)
            ON t.student_id=src.s AND t.semestru=src.sem AND t.an_academic=src.an
            WHEN MATCHED     THEN UPDATE SET nota_purtare=@NotaPurtare, observatii=@Observatii
            WHEN NOT MATCHED THEN INSERT(student_id,semestru,an_academic,nota_purtare,observatii)
                                  VALUES(@StudentId,@Semestru,@AnAcademic,@NotaPurtare,@Observatii);", p);
    }

    // ────────────────────────────────────────────
    //  ARHIVA
    // ────────────────────────────────────────────
    public async Task<IEnumerable<ArhivaStudent>> GetArhivaAsync()
    {
        await using var conn = CreateConnection();
        return await conn.QueryAsync<ArhivaStudent>(
            "SELECT * FROM RestantieriArhiva ORDER BY data_excludere DESC");
    }

    // ────────────────────────────────────────────
    //  DASHBOARD STATS
    // ────────────────────────────────────────────
    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        await using var conn = CreateConnection();
        return await conn.QueryFirstAsync<DashboardStats>(@"
            SELECT
                (SELECT COUNT(*) FROM Studenti WHERE activ=1)         AS TotalStudenti,
                (SELECT COUNT(*) FROM Grupe)                           AS TotalGrupe,
                (SELECT COUNT(*) FROM RestantieriArhiva)               AS TotalExclusi,
                ISNULL((SELECT AVG(ms.medie)
                         FROM MediiSemestriale ms
                         JOIN Studenti s ON ms.student_id=s.student_id
                        WHERE s.activ=1
                          AND ms.semestru=5
                          AND ms.an_academic='2024-2025'), 0)          AS MediaGenerala,
                (SELECT COUNT(*)
                   FROM MediiSemestriale ms
                   JOIN Studenti s ON ms.student_id=s.student_id
                  WHERE s.activ=1
                    AND ms.medie < 5
                    AND ms.semestru=5
                    AND ms.an_academic='2024-2025')                    AS NrRestantieri");
    }
}