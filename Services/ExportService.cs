using System;
using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ScoalaApp.Models;

namespace ScoalaApp.Services;

/// <summary>
/// Serviciu pentru export in Excel (ClosedXML) si Word (OpenXml).
/// Functionalitatea F8 din sarcina individuala.
/// </summary>
public class ExportService
{
    private static string DesktopPath =>
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

    // ─────────────────────────────────────
    //  EXPORT EXCEL (ClosedXML)
    // ─────────────────────────────────────
    public string ExportToExcel(List<MedieSemestriala> data, int semestru, string anAcademic)
    {
        var fileName = $"Raport_Studenti_S{semestru}_{anAcademic.Replace("-", "_")}.xlsx";
        var filePath = Path.Combine(DesktopPath, fileName);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Raport Studenti");

        // ── Stiluri ──
        var headerStyle = ws.Style;

        // Titlu
        ws.Cell("A1").Value = $"Raport Studenți — Semestrul {semestru} | An academic {anAcademic}";
        ws.Cell("A1").Style.Font.Bold      = true;
        ws.Cell("A1").Style.Font.FontSize  = 14;
        ws.Cell("A1").Style.Font.FontColor = XLColor.FromHtml("#00D4FF");
        ws.Range("A1:H1").Merge();
        ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        ws.Cell("A2").Value = $"Generat la: {DateTime.Now:dd.MM.yyyy HH:mm}";
        ws.Cell("A2").Style.Font.Italic   = true;
        ws.Cell("A2").Style.Font.FontSize = 10;
        ws.Range("A2:H2").Merge();

        // ── Header ──
        string[] headers = { "Nr.", "Cod", "Prenume", "Nume", "Grupă", "Medie", "Absențe NM", "Categorie" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(4, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold              = true;
            cell.Style.Fill.BackgroundColor   = XLColor.FromHtml("#111827");
            cell.Style.Font.FontColor         = XLColor.FromHtml("#00D4FF");
            cell.Style.Alignment.Horizontal   = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.BottomBorder    = XLBorderStyleValues.Thin;
            cell.Style.Border.BottomBorderColor = XLColor.FromHtml("#00D4FF");
        }

        // ── Date ──
        int row = 5;
        foreach (var s in data)
        {
            ws.Cell(row, 1).Value = row - 4;
            ws.Cell(row, 2).Value = s.CodStudent;
            ws.Cell(row, 3).Value = s.Prenume;
            ws.Cell(row, 4).Value = s.Nume;
            ws.Cell(row, 5).Value = s.Grupa;
            ws.Cell(row, 6).Value = s.Medie;
            ws.Cell(row, 7).Value = s.OreAbsenteNm;
            ws.Cell(row, 8).Value = s.Categorie ?? "-";

            // Colorare conditionala pe medie
            var medieCell = ws.Cell(row, 6);
            if (s.Medie >= 9)
                medieCell.Style.Font.FontColor = XLColor.FromHtml("#10B981");
            else if (s.Medie >= 7)
                medieCell.Style.Font.FontColor = XLColor.FromHtml("#F59E0B");
            else
                medieCell.Style.Font.FontColor = XLColor.FromHtml("#EF4444");

            medieCell.Style.Font.Bold = true;

            // Fundal alternant
            if (row % 2 == 0)
                ws.Row(row).Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");

            row++;
        }

        // ── Formatare coloane ──
        ws.Column(1).Width = 5;
        ws.Column(2).Width = 12;
        ws.Column(3).Width = 18;
        ws.Column(4).Width = 18;
        ws.Column(5).Width = 12;
        ws.Column(6).Width = 10;
        ws.Column(7).Width = 14;
        ws.Column(8).Width = 22;

        // Border tabel
        ws.Range(4, 1, row - 1, 8)
          .Style.Border.OutsideBorder     = XLBorderStyleValues.Thin;
        ws.Range(4, 1, row - 1, 8)
          .Style.Border.InsideBorder      = XLBorderStyleValues.Hair;

        wb.SaveAs(filePath);
        return filePath;
    }

    // ─────────────────────────────────────
    //  EXPORT WORD (OpenXml)
    // ─────────────────────────────────────
    public string ExportToWord(List<MedieSemestriala> data, int semestru, string anAcademic)
    {
        var fileName = $"Raport_Studenti_S{semestru}_{anAcademic.Replace("-", "_")}.docx";
        var filePath = Path.Combine(DesktopPath, fileName);

        using var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        var mainPart = doc.AddMainDocumentPart();
        mainPart.Document = new Document();
        var body = mainPart.Document.AppendChild(new Body());

        // ── Titlu ──
        AddParagraph(body, $"Raport Studenți — Semestrul {semestru} | {anAcademic}",
            fontSize: "28", bold: true, alignment: JustificationValues.Center, color: "00D4FF");
        AddParagraph(body, $"Generat la: {DateTime.Now:dd.MM.yyyy HH:mm}",
            fontSize: "18", italic: true, alignment: JustificationValues.Center, color: "94A3B8");
        AddParagraph(body, "", fontSize: "20"); // spatiu

        // ── Tabel ──
        var table = new Table();

        // Proprietati tabel
        var tableProps = new TableProperties(
            new TableWidth { Width = "9000", Type = TableWidthUnitValues.Dxa },
            new TableBorders(
                new TopBorder    { Val = BorderValues.Single, Size = 4 },
                new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder   { Val = BorderValues.Single, Size = 4 },
                new RightBorder  { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder   { Val = BorderValues.Single, Size = 4 }
            )
        );
        table.AppendChild(tableProps);

        // Header row
        string[] headers = { "Nr.", "Cod", "Prenume Nume", "Grupă", "Medie", "Absențe NM", "Categorie" };
        var headerRow = new TableRow();
        foreach (var h in headers)
            headerRow.AppendChild(CreateCell(h, bold: true, bgColor: "111827", textColor: "00D4FF"));
        table.AppendChild(headerRow);

        // Date rows
        int nr = 1;
        foreach (var s in data)
        {
            var dataRow = new TableRow();
            string medieColor = s.Medie >= 9 ? "10B981" : s.Medie >= 7 ? "F59E0B" : "EF4444";
            dataRow.AppendChild(CreateCell(nr.ToString()));
            dataRow.AppendChild(CreateCell(s.CodStudent));
            dataRow.AppendChild(CreateCell(s.NumeComplet));
            dataRow.AppendChild(CreateCell(s.Grupa));
            dataRow.AppendChild(CreateCell(s.Medie.ToString("F2"), bold: true, textColor: medieColor));
            dataRow.AppendChild(CreateCell(s.OreAbsenteNm.ToString()));
            dataRow.AppendChild(CreateCell(s.Categorie ?? "-"));
            table.AppendChild(dataRow);
            nr++;
        }

        body.AppendChild(table);
        AddParagraph(body, "", fontSize: "20");
        AddParagraph(body, $"Total: {data.Count} înregistrări", fontSize: "18", italic: true);

        mainPart.Document.Save();
        return filePath;
    }

    // ── Helpers Word ──
    private static Paragraph AddParagraph(Body body, string text,
        string fontSize = "22", bool bold = false, bool italic = false,
        JustificationValues alignment = JustificationValues.Left,
        string color = "F1F5F9")
    {
        var para = body.AppendChild(new Paragraph());
        var pPr  = para.AppendChild(new ParagraphProperties());
        pPr.AppendChild(new Justification { Val = alignment });

        var run  = para.AppendChild(new Run());
        var rPr  = run.AppendChild(new RunProperties());
        rPr.AppendChild(new FontSize { Val = fontSize });
        rPr.AppendChild(new Color    { Val = color });
        if (bold)   rPr.AppendChild(new Bold());
        if (italic) rPr.AppendChild(new Italic());

        run.AppendChild(new Text(text));
        return para;
    }

    private static TableCell CreateCell(string text,
        bool bold = false, string bgColor = "", string textColor = "1E293B")
    {
        var cell = new TableCell();
        var cellPr = new TableCellProperties(
            new TableCellWidth { Width = "0", Type = TableWidthUnitValues.Auto }
        );
        if (!string.IsNullOrEmpty(bgColor))
            cellPr.AppendChild(new Shading { Fill = bgColor, Val = ShadingPatternValues.Clear });
        cell.AppendChild(cellPr);

        var para = cell.AppendChild(new Paragraph());
        var run  = para.AppendChild(new Run());
        var rPr  = run.AppendChild(new RunProperties());
        rPr.AppendChild(new FontSize { Val = "18" });
        rPr.AppendChild(new Color    { Val = textColor });
        if (bold) rPr.AppendChild(new Bold());
        run.AppendChild(new Text(text));
        return cell;
    }
}
