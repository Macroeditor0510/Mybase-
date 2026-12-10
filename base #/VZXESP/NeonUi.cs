using System.Drawing.Drawing2D;

namespace VZXESP;

internal static class Theme
{
    public static readonly Color Bg = Color.FromArgb(5, 5, 5);
    public static readonly Color Panel = Color.FromArgb(11, 11, 13);
    public static readonly Color Card = Color.FromArgb(19, 19, 22);
    public static readonly Color Border = Color.FromArgb(38, 38, 44);
    public static readonly Color Accent = Color.FromArgb(255, 0, 0);
    public static readonly Color AccentSoft = Color.FromArgb(255, 68, 68);
    public static readonly Color Text = Color.FromArgb(238, 238, 242);
    public static readonly Color Muted = Color.FromArgb(126, 126, 134);

    public static Font Title(float s) => new("Bahnschrift SemiBold", s, FontStyle.Bold);
    public static Font Body(float s, FontStyle st = FontStyle.Regular) => new("Bahnschrift", s, st);
    public static Font Mono(float s) => new("Consolas", s, FontStyle.Regular);

    public static GraphicsPath Round(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Max(2, radius * 2);
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static GraphicsPath Slant(Rectangle r, int s)
    {
        var path = new GraphicsPath();
        path.AddPolygon(new[]
        {
            new Point(r.X + s, r.Y), new Point(r.Right, r.Y),
            new Point(r.Right - s, r.Bottom), new Point(r.X, r.Bottom)
        });
        return path;
    }
}

internal class TransparentPanel : Panel
{
    public TransparentPanel()
    {
        BackColor = Color.Transparent;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
    }
}

internal class NeonCard : Panel
{
    public NeonCard()
    {
        BackColor = Color.Transparent;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.Round(new Rectangle(0, 0, Width - 1, Height - 1), 7);
        using var fill = new SolidBrush(Color.FromArgb(238, Theme.Card));
        using var pen = new Pen(Theme.Border);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
    }
}

internal class NavItem : Control
{
    private bool hover;
    public bool Active { get; set; }

    public NavItem()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Height = 40;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (Active || hover)
        {
            using var path = Theme.Round(new Rectangle(0, 0, Width - 1, Height - 1), 6);
            using var fill = new SolidBrush(Active ? Color.FromArgb(46, 0, 0) : Color.FromArgb(24, 24, 27));
            g.FillPath(fill, path);
        }
        if (Active)
        {
            using var bar = new SolidBrush(Theme.Accent);
            g.FillRectangle(bar, 0, 9, 3, Height - 18);
        }

        using (var dot = new SolidBrush(Active ? Theme.Accent : Color.FromArgb(92, 92, 100)))
            g.FillEllipse(dot, 16, Height / 2 - 3, 6, 6);

        using var font = Theme.Body(9.5f, FontStyle.Bold);
        using var text = new SolidBrush(Active ? Theme.Accent : hover ? Theme.Text : Theme.Muted);
        g.DrawString(Text, font, text, 32, (Height - font.Height) / 2f);
    }
}

internal class NeonButton : Button
{
    private bool hover;
    public bool Outline { get; set; }

    public NeonButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        Font = Theme.Body(9.5f, FontStyle.Bold);
        ForeColor = Color.White;
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.Slant(new Rectangle(0, 0, Width - 1, Height - 1), 8);

        Color fill = Outline
            ? (hover ? Color.FromArgb(60, 255, 0, 0) : Color.FromArgb(0, 0, 0, 0))
            : (hover ? Color.FromArgb(255, 60, 60) : Theme.Accent);
        if (!Enabled)
            fill = Color.FromArgb(40, 40, 44);

        using var brush = new SolidBrush(fill);
        g.FillPath(brush, path);
        using var pen = new Pen(Outline ? Theme.Accent : (Enabled ? Color.FromArgb(255, 90, 90) : Theme.Border));
        g.DrawPath(pen, path);

        using var text = new SolidBrush(Outline ? (hover ? Color.White : Theme.Accent) : (Enabled ? Color.White : Theme.Muted));
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(Text, Font, text, new RectangleF(0, 0, Width, Height), sf);
    }
}

internal class Swatch : Button
{
    public Swatch()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        Font = Theme.Body(8f, FontStyle.Bold);
        Cursor = Cursors.Hand;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.Round(new Rectangle(0, 0, Width - 1, Height - 1), 5);
        using var fill = new SolidBrush(BackColor);
        using var pen = new Pen(Color.FromArgb(70, 70, 78));
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
        using var text = new SolidBrush(ForeColor);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(Text, Font, text, new RectangleF(0, 0, Width, Height), sf);
    }
}

internal class ArrowSelector : Control
{
    private int index;
    public string[] Items { get; set; } = Array.Empty<string>();
    public int SelectedIndex
    {
        get => index;
        set
        {
            int v = Math.Clamp(value, 0, Math.Max(0, Items.Length - 1));
            if (v == index) return;
            index = v;
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public event EventHandler? SelectedIndexChanged;

    public ArrowSelector()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Height = 30;
        Font = Theme.Body(9f, FontStyle.Bold);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.X < Width / 2) SelectedIndex--;
        else SelectedIndex++;
        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.Round(new Rectangle(0, 0, Width - 1, Height - 1), 5);
        using var fill = new SolidBrush(Color.FromArgb(238, Theme.Card));
        using var pen = new Pen(Theme.Border);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        using var arrow = new Pen(Theme.Accent, 1.6f);
        g.DrawLines(arrow, new[] { new Point(12, Height / 2 - 4), new Point(8, Height / 2), new Point(12, Height / 2 + 4) });
        g.DrawLines(arrow, new[] { new Point(Width - 12, Height / 2 - 4), new Point(Width - 8, Height / 2), new Point(Width - 12, Height / 2 + 4) });

        string label = Items.Length == 0 ? string.Empty : Items[Math.Clamp(index, 0, Items.Length - 1)];
        using var text = new SolidBrush(Theme.Text);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(label, Font, text, new RectangleF(20, 0, Width - 40, Height), sf);
    }
}

internal class NeonSlider : Control
{
    private int value = 250;
    private bool drag;
    public int Max { get; set; } = 500;
    public int Value
    {
        get => value;
        set
        {
            int v = Math.Clamp(value, 0, Max);
            if (v == this.value) return;
            this.value = v;
            Invalidate();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public event EventHandler? ValueChanged;

    public NeonSlider()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Height = 24;
    }

    protected override void OnMouseDown(MouseEventArgs e) { drag = true; Apply(e.X); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { drag = false; base.OnMouseUp(e); }
    protected override void OnMouseMove(MouseEventArgs e) { if (drag) Apply(e.X); base.OnMouseMove(e); }

    private void Apply(int x)
    {
        int pad = 12;
        float t = Math.Clamp((x - pad) / (float)Math.Max(1, Width - pad * 2), 0f, 1f);
        Value = (int)Math.Round(t * Max);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int pad = 12, y = Height / 2;
        int x = pad + (int)((Width - pad * 2) * (value / (float)Max));

        using (var track = new Pen(Color.FromArgb(44, 44, 50), 4f))
            g.DrawLine(track, pad, y, Width - pad, y);
        using (var fill = new Pen(Theme.Accent, 4f))
            g.DrawLine(fill, pad, y, x, y);

        using var glow = new SolidBrush(Color.FromArgb(70, 255, 0, 0));
        g.FillEllipse(glow, x - 10, y - 10, 20, 20);
        using var knob = new SolidBrush(Theme.Accent);
        g.FillEllipse(knob, x - 6, y - 6, 12, 12);
        using var ring = new Pen(Color.White);
        g.DrawEllipse(ring, x - 3, y - 3, 6, 6);
    }
}

internal class FovPreview : Control
{
    private int value = 250;
    public int Max { get; set; } = 500;
    public int Value { get => value; set { this.value = Math.Clamp(value, 0, Max); Invalidate(); } }

    public FovPreview()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.Round(new Rectangle(0, 0, Width - 1, Height - 1), 6);
        using var fill = new SolidBrush(Color.FromArgb(250, 8, 8, 10));
        using var pen = new Pen(Theme.Border);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        int r = (int)((Height / 2f - 10) * (value / (float)Max));
        int cx = Width / 2, cy = Height / 2;
        using var circle = new Pen(Color.FromArgb(200, 255, 0, 0), 1.6f);
        if (r > 1) g.DrawEllipse(circle, cx - r, cy - r, r * 2, r * 2);
        g.DrawLine(circle, cx - 5, cy, cx + 5, cy);
        g.DrawLine(circle, cx, cy - 5, cx, cy + 5);

        using var text = new SolidBrush(Theme.AccentSoft);
        using var font = Theme.Mono(8f);
        using var sf = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString(value + " px", font, text, new RectangleF(0, 6, Width - 10, 16), sf);
    }
}

internal sealed class ParticlePanel : Panel
{
    private sealed class P
    {
        public float X, Y, Vx, Vy, Life, Max, Size;
        public int Op;
    }

    private readonly List<P> parts = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 33 };
    private readonly Random rng = new();

    public ParticlePanel()
    {
        DoubleBuffered = true;
        BackColor = Theme.Bg;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        timer.Tick += (_, _) => Step();
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); timer.Start(); }
    protected override void Dispose(bool disposing) { if (disposing) timer.Dispose(); base.Dispose(disposing); }

    private void Step()
    {
        if (parts.Count < 70)
            parts.Add(new P
            {
                X = rng.Next(Width + 40),
                Y = Height + 10,
                Vx = (float)(rng.NextDouble() - 0.5) * 0.5f,
                Vy = -(float)(rng.NextDouble() * 0.9 + 0.25),
                Size = (float)(rng.NextDouble() * 1.6 + 0.6),
                Op = rng.Next(40, 150),
                Max = rng.Next(180, 460)
            });

        for (int i = parts.Count - 1; i >= 0; i--)
        {
            var p = parts[i];
            p.X += p.Vx;
            p.Y += p.Vy;
            p.Life++;
            if (p.Life > p.Max || p.Y < -20) parts.RemoveAt(i);
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        foreach (var p in parts)
        {
            float fade = p.Life < 30 ? p.Life / 30f : p.Life > p.Max - 40 ? (p.Max - p.Life) / 40f : 1f;
            int a = (int)Math.Clamp(p.Op * fade, 0, 255);
            if (a <= 0) continue;
            using var brush = new SolidBrush(Color.FromArgb(a, 255, 0, 0));
            g.FillEllipse(brush, p.X, p.Y, p.Size, p.Size);
        }
    }
}