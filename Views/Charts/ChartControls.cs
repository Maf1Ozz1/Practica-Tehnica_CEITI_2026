// ============================================================
//  ChartControls.cs — Grafice SkiaSharp pentru ScoalaApp
//  Foloseste ISkiaSharpApiLeaseFeature din Avalonia.Desktop
// ============================================================

using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;

// ── Importa static metodele helper — rezolva "Cannot resolve TextPaint/LinePaint" ──
using static ScoalaApp.Views.Charts.ChartPaints;

namespace ScoalaApp.Views.Charts;

// ──────────────────────────────────────────────────────────
//  Fabrici statice de SKPaint (definite o singura data)
// ──────────────────────────────────────────────────────────
public static class ChartPaints
{
    public static SKPaint TextPaint(float size, string hex, bool bold = false) =>
        new()
        {
            Color        = SKColor.Parse(hex),
            TextSize     = size,
            IsAntialias  = true,
            FakeBoldText = bold
        };

    public static SKPaint LinePaint(string hex, float width, bool round = false) =>
        new()
        {
            Color       = SKColor.Parse(hex),
            StrokeWidth = width,
            IsAntialias = true,
            Style       = SKPaintStyle.Stroke,
            StrokeCap   = round ? SKStrokeCap.Round : SKStrokeCap.Butt
        };

    public static SKPaint FillPaint(string hex) =>
        new() { Color = SKColor.Parse(hex), IsAntialias = true };
}

// ──────────────────────────────────────────────────────────
//  DrawOperation — punte catre canvas-ul Skia intern Avalonia
// ──────────────────────────────────────────────────────────
internal sealed class SkiaDrawOperation : ICustomDrawOperation
{
    private readonly Action<SKCanvas, int, int> draw;
    private readonly Rect bounds;

    public SkiaDrawOperation(Rect bounds, Action<SKCanvas, int, int> draw)
    {
        this.bounds = bounds;
        this.draw   = draw;
    }

    public Rect Bounds => bounds;
    public void Dispose() { }
    public bool HitTest(Point p) => bounds.Contains(p);
    public bool Equals(ICustomDrawOperation? other) => false;

    public void Render(ImmediateDrawingContext context)
    {
        // TryGetFeature este non-generic in Avalonia 11 — trebuie cast explicit
        var leaseFeature = context.TryGetFeature(typeof(ISkiaSharpApiLeaseFeature)) as ISkiaSharpApiLeaseFeature;
        if (leaseFeature is null) return;
        using var lease = leaseFeature.Lease();
        draw(lease.SkCanvas, (int)bounds.Width, (int)bounds.Height);
    }
}

// ──────────────────────────────────────────────────────────
//  BAR CHART
// ──────────────────────────────────────────────────────────
public class BarChartControl : Control
{
    public static readonly StyledProperty<List<(string Label, double Value, string Color)>>
        DataProperty = AvaloniaProperty.Register<BarChartControl,
            List<(string Label, double Value, string Color)>>(nameof(Data), new());

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<BarChartControl, string>(nameof(Title), "Grafic Medii");

    public List<(string Label, double Value, string Color)> Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public override void Render(DrawingContext ctx) =>
        ctx.Custom(new SkiaDrawOperation(
            new Rect(0, 0, Bounds.Width, Bounds.Height),
            (canvas, w, h) => DrawBar(canvas, w, h)));

    private void DrawBar(SKCanvas canvas, int w, int h)
    {
        canvas.Clear(SKColor.Parse("#111827"));

        if (Data is null || Data.Count == 0)
        {
            using var np = TextPaint(14, "#475569");
            canvas.DrawText("Nu exista date", w / 2f - 55, h / 2f, np);
            return;
        }

        const int padL = 55, padR = 20, padT = 50, padB = 65;
        float cW   = w - padL - padR;
        float cH   = h - padT - padB;
        float gap  = cW / Data.Count;
        float barW = gap * 0.55f;

        using (var p = TextPaint(16, "#F1F5F9", bold: true))
            canvas.DrawText(Title, padL, 32, p);

        for (int i = 0; i <= 10; i++)
        {
            float y = padT + cH - cH * i / 10f;
            using (var gp = LinePaint("#1E3A5F", 1))
                canvas.DrawLine(padL, y, padL + cW, y, gp);
            using (var lp = TextPaint(10, "#475569"))
                canvas.DrawText(i.ToString(), padL - 28, y + 4, lp);
        }

        using (var ax = LinePaint("#1E3A5F", 1.5f))
        {
            canvas.DrawLine(padL, padT, padL, padT + cH, ax);
            canvas.DrawLine(padL, padT + cH, padL + cW, padT + cH, ax);
        }

        for (int i = 0; i < Data.Count; i++)
        {
            var (label, value, hex) = Data[i];
            float x    = padL + i * gap + gap / 2f - barW / 2f;
            float barH = (float)(cH * Math.Clamp(value, 0, 10) / 10.0);
            float y    = padT + cH - barH;

            using (var bp = new SKPaint { IsAntialias = true })
            {
                var c1 = SKColor.Parse(hex);
                bp.Shader = SKShader.CreateLinearGradient(
                    new SKPoint(x, y), new SKPoint(x, y + barH),
                    new[] { c1, c1.WithAlpha(100) },
                    SKShaderTileMode.Clamp);
                canvas.DrawRoundRect(new SKRect(x, y, x + barW, padT + cH), 4, 4, bp);
            }

            using (var vp = TextPaint(11, hex, bold: true))
                canvas.DrawText(value.ToString("F1"), x + barW / 2f - 10, y - 6, vp);

            var lbl = label.Length > 9 ? label[..9] : label;
            using (var lp = TextPaint(10, "#94A3B8"))
                canvas.DrawText(lbl, x + barW / 2f - lbl.Length * 3f, padT + cH + 18, lp);
        }
    }
}

// ──────────────────────────────────────────────────────────
//  PIE CHART
// ──────────────────────────────────────────────────────────
public class PieChartControl : Control
{
    public static readonly StyledProperty<List<(string Label, double Value, string Color)>>
        DataProperty = AvaloniaProperty.Register<PieChartControl,
            List<(string Label, double Value, string Color)>>(nameof(Data), new());

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<PieChartControl, string>(nameof(Title), "Distributie");

    public List<(string Label, double Value, string Color)> Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public override void Render(DrawingContext ctx) =>
        ctx.Custom(new SkiaDrawOperation(
            new Rect(0, 0, Bounds.Width, Bounds.Height),
            (canvas, w, h) => DrawPie(canvas, w, h)));

    private void DrawPie(SKCanvas canvas, int w, int h)
    {
        canvas.Clear(SKColor.Parse("#111827"));
        if (Data is null || Data.Count == 0) return;

        float cx = w / 2f;
        float cy = h / 2f - 10;
        float r  = MathF.Min(cx, cy) * 0.62f;

        using (var tp = TextPaint(16, "#F1F5F9", bold: true))
        {
            float tw = tp.MeasureText(Title);
            canvas.DrawText(Title, cx - tw / 2f, 28, tp);
        }

        double total = 0;
        foreach (var (_, v, _) in Data) total += v;
        if (total == 0) return;

        float start = -90f;
        for (int i = 0; i < Data.Count; i++)
        {
            var (label, value, hex) = Data[i];
            float sweep = (float)(value / total * 360.0);
            var rect    = new SKRect(cx - r, cy - r, cx + r, cy + r);

            using var path = new SKPath();
            path.MoveTo(cx, cy);
            path.ArcTo(rect, start, sweep, false);
            path.Close();

            using (var fp = FillPaint(hex))
                canvas.DrawPath(path, fp);

            using (var bp = new SKPaint
                   {
                       IsAntialias = true,
                       Color       = SKColor.Parse("#111827"),
                       StrokeWidth = 2,
                       Style       = SKPaintStyle.Stroke
                   })
                canvas.DrawPath(path, bp);

            float ly = 50 + i * 22;
            using (var rp = FillPaint(hex))
                canvas.DrawRoundRect(new SKRect(14, ly, 28, ly + 13), 3, 3, rp);

            using (var lp = TextPaint(11, "#94A3B8"))
                canvas.DrawText($"{label}  {value:F0} ({value / total * 100:F0}%)", 36, ly + 11, lp);

            start += sweep;
        }
    }
}

// ──────────────────────────────────────────────────────────
//  LINE CHART
// ──────────────────────────────────────────────────────────
public class LineChartControl : Control
{
    public static readonly StyledProperty<List<(string Label, double Value)>>
        DataProperty = AvaloniaProperty.Register<LineChartControl,
            List<(string Label, double Value)>>(nameof(Data), new());

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<LineChartControl, string>(nameof(Title), "Evolutie");

    public List<(string Label, double Value)> Data
    {
        get => GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public override void Render(DrawingContext ctx) =>
        ctx.Custom(new SkiaDrawOperation(
            new Rect(0, 0, Bounds.Width, Bounds.Height),
            (canvas, w, h) => DrawLine(canvas, w, h)));

    private void DrawLine(SKCanvas canvas, int w, int h)
    {
        canvas.Clear(SKColor.Parse("#111827"));
        if (Data is null || Data.Count < 2) return;

        const int padL = 55, padR = 30, padT = 50, padB = 60;
        float cW = w - padL - padR;
        float cH = h - padT - padB;

        using (var tp = TextPaint(16, "#F1F5F9", bold: true))
            canvas.DrawText(Title, padL, 32, tp);

        for (int i = 0; i <= 10; i++)
        {
            float y = padT + cH - cH * i / 10f;
            using (var gp = LinePaint("#1E3A5F", 1))
                canvas.DrawLine(padL, y, padL + cW, y, gp);
            using (var lp = TextPaint(10, "#475569"))
                canvas.DrawText(i.ToString(), padL - 28, y + 4, lp);
        }

        float stepX = cW / (Data.Count - 1);
        var pts = new SKPoint[Data.Count];
        for (int i = 0; i < Data.Count; i++)
        {
            pts[i] = new SKPoint(
                padL + i * stepX,
                padT + cH - (float)(cH * Math.Clamp(Data[i].Value, 0, 10) / 10.0));
        }

        using (var fp = new SKPaint { IsAntialias = true })
        {
            fp.Shader = SKShader.CreateLinearGradient(
                new SKPoint(0, padT), new SKPoint(0, padT + cH),
                new[] { SKColor.Parse("#00D4FF50"), SKColor.Parse("#00D4FF08") },
                SKShaderTileMode.Clamp);

            using var fillPath = new SKPath();
            fillPath.MoveTo(pts[0].X, padT + cH);
            foreach (var pt in pts) fillPath.LineTo(pt);
            fillPath.LineTo(pts[^1].X, padT + cH);
            fillPath.Close();
            canvas.DrawPath(fillPath, fp);
        }

        using (var lp = LinePaint("#00D4FF", 2.5f, round: true))
        {
            using var linePath = new SKPath();
            linePath.MoveTo(pts[0]);
            for (int i = 1; i < pts.Length; i++) linePath.LineTo(pts[i]);
            canvas.DrawPath(linePath, lp);
        }

        for (int i = 0; i < pts.Length; i++)
        {
            using (var dp = FillPaint("#00D4FF"))
                canvas.DrawCircle(pts[i], 6, dp);
            using (var di = FillPaint("#111827"))
                canvas.DrawCircle(pts[i], 3, di);

            using (var vp = TextPaint(11, "#00D4FF", bold: true))
                canvas.DrawText(Data[i].Value.ToString("F2"), pts[i].X - 14, pts[i].Y - 12, vp);

            using (var llp = TextPaint(10, "#94A3B8"))
                canvas.DrawText(Data[i].Label, pts[i].X - 14, padT + cH + 18, llp);
        }
    }
}