using System.Drawing.Drawing2D;

namespace VZXESP;

internal sealed class ToggleSwitch : CheckBox
{
    public ToggleSwitch()
    {
        AutoSize = false;
        Size = new Size(46, 24);
        Text = string.Empty;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var track = new Rectangle(1, 2, Width - 3, Height - 5);
        if (Checked && Enabled)
        {
            using var glow = new SolidBrush(Color.FromArgb(60, 255, 0, 0));
            g.FillEllipse(glow, -2, -1, Width + 3, Height + 1);
        }

        using (var path = Stadium(track))
        {
            Color fill = !Enabled ? Color.FromArgb(34, 34, 38) : Checked ? Theme.Accent : Color.FromArgb(44, 44, 50);
            using var brush = new SolidBrush(fill);
            g.FillPath(brush, path);
            using var pen = new Pen(Checked && Enabled ? Color.FromArgb(255, 90, 90) : Color.FromArgb(58, 58, 66));
            g.DrawPath(pen, path);
        }

        int d = track.Height - 6;
        int x = Checked ? track.Right - d - 3 : track.X + 3;
        using (var knob = new SolidBrush(Enabled ? Color.White : Color.FromArgb(110, 110, 118)))
            g.FillEllipse(knob, x, track.Y + 3, d, d);
    }

    private static GraphicsPath Stadium(Rectangle r)
    {
        var path = new GraphicsPath();
        int d = Math.Max(2, r.Height);
        path.AddArc(r.X, r.Y, d, d, 90, 180);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
        path.CloseFigure();
        return path;
    }

    protected override void OnCheckedChanged(EventArgs e) { base.OnCheckedChanged(e); Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
}