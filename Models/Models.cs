using System;

namespace ScoalaApp.Models;

public class Student
{
    public int      StudentId    { get; set; }
    public string   CodStudent   { get; set; } = "";
    public string   Nume         { get; set; } = "";
    public string   Prenume      { get; set; } = "";
    public string   NumeComplet  => $"{Prenume} {Nume}";
    public DateTime? DataNastere { get; set; }
    public string?  Email        { get; set; }
    public string?  Telefon      { get; set; }
    public int      GrupaId      { get; set; }
    public string?  GrupaDenumire { get; set; }
    public bool     Activ        { get; set; } = true;
    public DateTime DataInregistrare { get; set; }
}

public class Grupa
{
    public int    GrupaId     { get; set; }
    public string Denumire    { get; set; } = "";
    public int    AnStudiu    { get; set; }
    public string Specialitate { get; set; } = "";
}

public class MedieSemestriala
{
    public int      StudentId    { get; set; }
    public string   CodStudent   { get; set; } = "";
    public string   Nume         { get; set; } = "";
    public string   Prenume      { get; set; } = "";
    public string   NumeComplet  => $"{Prenume} {Nume}";
    public string   Grupa        { get; set; } = "";
    public int      Semestru     { get; set; }
    public string   AnAcademic   { get; set; } = "";
    public decimal  Medie        { get; set; }
    public int      OreAbsenteNm { get; set; }
    public int?     LocClasament { get; set; }
    public string?  Categorie    { get; set; }
}

public class Purtare
{
    public int      PurtareId    { get; set; }
    public int      StudentId    { get; set; }
    public string   CodStudent   { get; set; } = "";
    public string   Nume         { get; set; } = "";
    public string   Prenume      { get; set; } = "";
    public string   NumeComplet  => $"{Prenume} {Nume}";
    public string   Grupa        { get; set; } = "";
    public int      Semestru     { get; set; }
    public string   AnAcademic   { get; set; } = "";
    public decimal  NotaPurtare  { get; set; }
    public string?  Calificativ  { get; set; } 
    public string?  Observatii   { get; set; }
}

public class StatisticaGrupa
{
    public int      GrupaId      { get; set; }
    public string   Grupa        { get; set; } = "";
    public int      Semestru     { get; set; }
    public string   AnAcademic   { get; set; } = "";
    public decimal  MediaGrupa   { get; set; }
    public int      TotalAbsenteNm { get; set; }
    public int      NrStudenti   { get; set; }
}

public class ArhivaStudent
{
    public int      ArhivaId     { get; set; }
    public int      StudentId    { get; set; }
    public string   CodStudent   { get; set; } = "";
    public string   Nume         { get; set; } = "";
    public string   Prenume      { get; set; } = "";
    public string   NumeComplet  => $"{Prenume} {Nume}";
    public string   GrupaDenumire { get; set; } = "";
    public decimal? MedieFinala  { get; set; }
    public DateTime DataExcludere { get; set; }
    public string   Motiv        { get; set; } = "";
    public string?  ExclusDe     { get; set; }
}

public class LoginResult
{
    public int    Succes  { get; set; }
    public int?   UserId  { get; set; }
    public string? Rol    { get; set; }
    public string  Mesaj  { get; set; } = "";
}

public class DashboardStats
{
    public int     TotalStudenti  { get; set; }
    public int     TotalGrupe     { get; set; }
    public int     TotalExclusi   { get; set; }
    public decimal MediaGenerala  { get; set; }
    public int     NrRestantieri  { get; set; }
}

// Model pentru meniul din sidebar
public class MenuItem
{
    public string  Icon            { get; set; } = "";
    public string  IconBackground  { get; set; } = "#00D4FF20";
    public string  Title           { get; set; } = "";
    public string  ModuleKey       { get; set; } = "";
}
