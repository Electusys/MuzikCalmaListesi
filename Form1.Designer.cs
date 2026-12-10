namespace MuzikCalmaListesi;

partial class Form1
{
    private static readonly Color Background = Color.FromArgb(18, 18, 18);
    private static readonly Color Surface = Color.FromArgb(24, 24, 24);
    private static readonly Color Edge = Color.FromArgb(40, 40, 40);
    private static readonly Color Green = Color.FromArgb(29, 185, 84);
    private static readonly Color Muted = Color.FromArgb(179, 179, 179);
    private static readonly Color Passive = Color.FromArgb(42, 42, 42);
    private static readonly Color Red = Color.FromArgb(229, 57, 53);

    private readonly DataGridView grid = new();
    private RoundedButton up = null!, down = null!, remove = null!, previous = null!, play = null!, next = null!;
    private readonly CustomSlider seek = new(), volume = new();
    private readonly Label elapsedLabel = TimeLabel(), totalLabel = TimeLabel();

    private static Label TimeLabel() => new() { AutoSize = true, Anchor = AnchorStyles.None,
        ForeColor = Muted, Font = new Font("Segoe UI", 9), Text = "00:00" };

    private RoundedButton stop = null!, add = null!, insert = null!;
    private Label fileLabel = null!;
    private Label countLabel = null!, currentTitle = null!, currentDetail = null!;

    private static Label Caption(string text, float size, Color color, bool bold = false) => new()
    {
        Text = text, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = color, AutoSize = true, Margin = new Padding(0, 0, 0, 5)
    };

    private static RoundedButton ActionButton(string text, Color color, EventHandler action)
    {
        var b = new RoundedButton { Text = text, BackColor = color, ForeColor = color == Green || color == Red ? Color.Black : Color.White,
            FlatStyle = FlatStyle.Flat, Size = new Size(165, 36), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 0, 8) };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = color == Green ? Color.FromArgb(30, 215, 96) :
            color == Red ? Color.Salmon : Color.FromArgb(62, 62, 62);
        b.Click += action;
        return b;
    }

    private static FlowLayoutPanel Sidebar(string heading, int padding)
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, Padding = new Padding(padding, 20, padding, 12),
            Margin = Padding.Empty, BackColor = Surface };
        var label = Caption(heading, 13, Color.White, true);
        label.Margin = new Padding(0, 0, 0, 20);
        panel.Controls.Add(label);
        return panel;
    }

    private static RoundedPanel Card(Control content, Padding margin)
    {
        var card = new RoundedPanel { BackColor = content.BackColor, Dock = DockStyle.Fill,
            Margin = margin, Padding = new Padding(5) };
        content.Dock = DockStyle.Fill;
        card.Controls.Add(content);
        return card;
    }
    private void InitializeComponent()
    {
        SuspendLayout();
        Text = "Müzik Çalma Listesi Yönetim Sistemi";
        Font = new Font("Segoe UI", 10);
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Background;
        ForeColor = Color.White;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1170, 684);
        MinimumSize = new Size(1000, 650);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 3, RowCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 205));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        var brand = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(8, 9, 0, 0) };
        brand.Controls.Add(new PlayerSymbol(true) { Margin = new Padding(0, 4, 7, 0) });
        brand.Controls.Add(Caption("Spolify", 18, Color.White, true));
        layout.Controls.Add(brand, 0, 0);
        var heading = Caption("Müzik Çalma Listesi", 21, Color.White, true);
        heading.Margin = new Padding(10, 6, 0, 0);
        layout.Controls.Add(heading, 1, 0);
        layout.SetColumnSpan(heading, 2);
        var editor = Sidebar("Şarkı ekle", 11);
        editor.Controls.Add(ActionButton("Dosya Seç", Passive, (_, _) => ChooseFile()));
        fileLabel = Caption("", 9, Muted);
        fileLabel.AutoSize = false;
        fileLabel.AutoEllipsis = true;
        fileLabel.Size = new Size(165, 22);
        editor.Controls.Add(fileLabel);
        add = ActionButton("Ekle", Green, (_, _) => AddPendingFile(afterSelection: false));
        insert = ActionButton("Araya Ekle", Passive, (_, _) => AddPendingFile(afterSelection: true));
        editor.Controls.Add(add);
        editor.Controls.Add(insert);
        layout.Controls.Add(Card(editor, Padding.Empty), 0, 1);

        var center = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Surface,
            Padding = new Padding(12), Margin = new Padding(10, 0, 10, 0) };
        center.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        center.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        countLabel = Caption("", 14, Color.White, true);
        center.Controls.Add(countLabel, 0, 0);
        ConfigureGrid();
        center.Controls.Add(grid, 0, 1);
        layout.Controls.Add(Card(center, center.Margin), 1, 1);

        var manage = Sidebar("Seçili şarkı", 9);
        up = ActionButton("Yukarı Taşı", Passive, (_, _) => MoveTrack(true));
        down = ActionButton("Aşağı Taşı", Passive, (_, _) => MoveTrack(false));
        remove = ActionButton("Listeden Sil", Red, (_, _) => RemoveTrack());
        manage.Controls.AddRange(new Control[] { up, down, remove });
        layout.Controls.Add(Card(manage, Padding.Empty), 2, 1);

        var bar = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Edge, ColumnCount = 3,
            Margin = new Padding(0, 10, 0, 0), Padding = new Padding(14, 0, 14, 0) };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        var info = new TableLayoutPanel { Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = 54, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty };
        info.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        info.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        currentTitle = Caption("", 12, Color.White, true);
        currentDetail = Caption("", 9, Muted);
        foreach (var label in new[] { currentTitle, currentDetail })
        {
            label.AutoSize = false;
            label.Dock = DockStyle.Fill;
            label.AutoEllipsis = true;
            info.Controls.Add(label);
        }
        bar.Controls.Add(info, 0, 0);
        var transport = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.None };
        previous = ActionButton("Önceki", Passive, (_, _) => Navigate(false));
        play = ActionButton("Çal", Green, (_, _) => TogglePlay());
        next = ActionButton("Sonraki", Passive, (_, _) => Navigate(true));
        stop = ActionButton("Durdur", Passive, (_, _) => { StopAudio(); RefreshPlaylist(Selected); });
        stop.Icon = PlayerIcon.Stop;
        stop.AccessibleName = "Durdur";
        previous.Icon = PlayerIcon.Previous;
        next.Icon = PlayerIcon.Next;
        previous.AccessibleName = previous.Text;
        next.AccessibleName = next.Text;
        foreach (var button in new[] { previous, play, next, stop })
        {
            int diameter = button == play ? 48 : 36;
            button.Size = new Size(diameter, diameter);
            button.Margin = new Padding(5, (48 - diameter) / 2, 5, 0);
            transport.Controls.Add(button);
        }
        var middle = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        middle.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        middle.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
        middle.Controls.Add(transport, 0, 0);
        var timeline = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Margin = Padding.Empty };
        timeline.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        timeline.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        timeline.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        seek.Dock = DockStyle.Fill;
        seek.AccessibleName = "Şarkı konumu";
        timeline.Controls.Add(elapsedLabel, 0, 0);
        timeline.Controls.Add(seek, 1, 0);
        timeline.Controls.Add(totalLabel, 2, 0);
        middle.Controls.Add(timeline, 0, 1);
        bar.Controls.Add(middle, 1, 0);

        var sound = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Right };
        sound.Controls.Add(new PlayerSymbol(false) { ForeColor = Muted, Size = new Size(23, 23) });
        volume.AccessibleName = "Ses seviyesi";
        volume.Size = new Size(105, 23);
        volume.Display(80, 100);
        sound.Controls.Add(volume);
        bar.Controls.Add(sound, 2, 0);
        var playerCard = Card(bar, bar.Margin);
        layout.Controls.Add(playerCard, 0, 2);
        layout.SetColumnSpan(playerCard, 3);
        Controls.Add(layout);
        ResumeLayout();
    }

    private void ConfigureGrid()
    {
        grid.Dock = DockStyle.Fill;
        grid.AccessibleName = "Çalma listesi";
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = grid.AllowUserToDeleteRows = grid.AllowUserToResizeRows = false;
        grid.RowHeadersVisible = grid.MultiSelect = grid.EnableHeadersVisualStyles = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Edge;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 35;
        grid.ColumnHeadersDefaultCellStyle.BackColor = grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Edge;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Color.White;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(56, 56, 56);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.RowTemplate.Height = 44;
        foreach (var (name, width) in new[] { ("Sıra", 42), ("Şarkı adı", 160), ("Sanatçı", 125), ("Süre", 52), ("Durum", 78) })
        {
            var c = new DataGridViewTextBoxColumn { HeaderText = name, Width = width, SortMode = DataGridViewColumnSortMode.NotSortable };
            if (name == "Şarkı adı" || name == "Sanatçı")
            {
                c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                c.FillWeight = width;
            }
            grid.Columns.Add(c);
        }
    }
}




