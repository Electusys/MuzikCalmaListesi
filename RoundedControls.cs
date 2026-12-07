using System.Drawing.Drawing2D;
using System.Diagnostics;

namespace MuzikCalmaListesi;

internal static class RoundedDrawing
{
    internal static void Prepare(Graphics graphics)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
    }

    internal static GraphicsPath Outline(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        float d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (d <= 0) return path;
        path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal class RoundedPanel : Panel
{
    private readonly int radius;
    protected virtual Color OutlineColor => BackColor;

    internal RoundedPanel(int radius = 14)
    {
        this.radius = radius;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? SystemColors.Control);
        RoundedDrawing.Prepare(e.Graphics);
        var bounds = new RectangleF(.5f, .5f, Width - 1, Height - 1);
        using var path = RoundedDrawing.Outline(bounds, radius * DeviceDpi / 96f);
        using var fill = new SolidBrush(BackColor);
        using var pen = new Pen(OutlineColor);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(pen, path);
    }
}

internal sealed class RoundedTextBox : RoundedPanel
{
    private readonly TextBox editor;
    protected override Color OutlineColor => ContainsFocus ? Color.FromArgb(29, 185, 84) : Color.FromArgb(68, 68, 68);

    internal RoundedTextBox(TextBox editor) : base(9)
    {
        this.editor = editor;
        BackColor = Color.FromArgb(40, 40, 40);
        TabStop = false;
        editor.BackColor = BackColor;
        editor.BorderStyle = BorderStyle.None;
        editor.GotFocus += (_, _) => Invalidate();
        editor.LostFocus += (_, _) => Invalidate();
        Controls.Add(editor);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (editor == null) return;
        int inset = LogicalToDeviceUnits(11);
        editor.SetBounds(inset, (Height - editor.PreferredHeight) / 2, Math.Max(1, Width - 2 * inset), editor.PreferredHeight);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        editor.Focus();
    }
}

internal enum PlayerIcon { None, Previous, Play, Pause, Stop, Next }

internal sealed class RoundedButton : Button
{
    private readonly System.Windows.Forms.Timer animation = new() { Interval = 15 };
    private readonly Stopwatch clock = new();
    private Color displayed, start, target;
    private bool hovering, pressed;
    [System.ComponentModel.DefaultValue(PlayerIcon.None)]
    internal PlayerIcon Icon { get; set; }

    internal RoundedButton()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        animation.Tick += (_, _) =>
        {
            float t = Math.Min(1f, (float)clock.Elapsed.TotalMilliseconds / 110);
            displayed = Blend(start, target, t);
            Invalidate();
            if (t >= 1) animation.Stop();
        };
    }

    private static Color Blend(Color a, Color b, float t) => Color.FromArgb(
        (int)Math.Round(a.R + (b.R - a.R) * t), (int)Math.Round(a.G + (b.G - a.G) * t),
        (int)Math.Round(a.B + (b.B - a.B) * t));

    private void UpdateColor()
    {
        Color next = !Enabled ? Color.FromArgb(48, 48, 48) : pressed ? Blend(FlatAppearance.MouseOverBackColor, Color.Black, .18f)
            : hovering ? FlatAppearance.MouseOverBackColor : BackColor;
        if (next == target) return;
        start = displayed.IsEmpty ? BackColor : displayed;
        target = next;
        clock.Restart();
        animation.Start();
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hovering = true; UpdateColor(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hovering = pressed = false; UpdateColor(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); pressed = e.Button == MouseButtons.Left; UpdateColor(); }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); pressed = false; UpdateColor(); }
    protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture) { pressed = false; UpdateColor(); } }
    protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if (e.KeyCode == Keys.Space) { pressed = true; UpdateColor(); } }
    protected override void OnKeyUp(KeyEventArgs e) { base.OnKeyUp(e); if (e.KeyCode == Keys.Space) { pressed = false; UpdateColor(); } }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); pressed = false; UpdateColor(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        RoundedDrawing.Prepare(g);
        var bounds = new RectangleF(.5f, .5f, Width - 1, Height - 1);
        using var pill = RoundedDrawing.Outline(bounds, Height / 2f);
        using var fill = new SolidBrush(displayed.IsEmpty ? BackColor : displayed);
        g.FillPath(fill, pill);
        Color ink = Enabled ? ForeColor : Color.FromArgb(156, 156, 156);
        if (Icon == PlayerIcon.None)
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        else
            DrawIcon(g, ink);

        if (Focused && ShowFocusCues)
        {
            bounds.Inflate(-2, -2);
            using var ring = RoundedDrawing.Outline(bounds, bounds.Height / 2);
            using var pen = new Pen(ink, 1.5f);
            g.DrawPath(pen, ring);
        }
    }

    private void DrawIcon(Graphics g, Color ink)
    {
        var state = g.Save();
        float unit = Math.Min(Height, Width) / 44f;
        g.TranslateTransform(Width / 2f, Height / 2f);
        g.ScaleTransform(Icon == PlayerIcon.Previous ? -unit : unit, unit);
        using var brush = new SolidBrush(ink);
        if (Icon == PlayerIcon.Pause)
        {
            g.FillRectangle(brush, -6, -7, 4, 14);
            g.FillRectangle(brush, 2, -7, 4, 14);
        }
        else if (Icon == PlayerIcon.Stop)
            g.FillRectangle(brush, -6, -6, 12, 12);
        else
        {
            bool skip = Icon == PlayerIcon.Previous || Icon == PlayerIcon.Next;
            float left = skip ? -8 : -5;
            g.FillPolygon(brush, new PointF[] { new(left, -8), new(left + 13, 0), new(left, 8) });
            if (skip) g.FillRectangle(brush, 5, -8, 3, 16);
        }
        g.Restore(state);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) animation.Dispose();
        base.Dispose(disposing);
    }
}


