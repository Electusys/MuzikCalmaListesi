namespace MuzikCalmaListesi;

public partial class Form1 : Form
{
    private readonly DoublyLinkedList playlist = new();
    private Mp3Player? player;
    private bool paused;
    private string? pendingFile;
    private readonly System.Windows.Forms.Timer progressTimer = new() { Interval = 100 };
    private SongNode? timelineTrack;
    private double position, totalSeconds;

    private bool Playing => !paused && player != null;
    private bool refreshing;
    private SongNode? Selected => grid.CurrentRow?.Tag as SongNode;

    public Form1()
    {
        InitializeComponent();
        LoadPlaylist();
        progressTimer.Tick += (_, _) => RunMedia(AdvanceTimeline);
        seek.Edited += (_, _) => RunMedia(() => SeekTo(seek.Value));
        volume.Edited += (_, _) => RunMedia(() => player?.Volume(volume.Value));
        grid.CurrentCellChanged += (_, _) =>
        {
            if (refreshing) return;
            if (!Playing && !paused && Selected is SongNode selected)
                playlist.SetCurrent(selected);
            UpdateControls();
        };
        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && Selected is SongNode selected) RunMedia(() => StartTrack(selected));
        };
        Disposed += (_, _) => { StopAudio(); progressTimer.Dispose(); };
        RefreshPlaylist(playlist.Current);
    }

    private readonly string playlistPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "MuzikCalmaListesi", "playlist.txt");

    private void LoadPlaylist()
    {
        try
        {
            using var reader = File.OpenText(playlistPath);
            while (reader.ReadLine() is string path)
                TryAddFile(path, playlist.Count, out _);
        }
        catch (IOException ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            string directory = Path.Combine(AppContext.BaseDirectory, "Songs");
            if (Directory.Exists(directory))
                foreach (string file in Directory.GetFiles(directory, "*.mp3").Order(StringComparer.OrdinalIgnoreCase))
                    TryAddFile(file, playlist.Count, out _);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Çalma listesi okunamadı");
        }
    }

    private void SavePlaylist()
    {
        string temporaryPath = playlistPath + "." + Guid.NewGuid() + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(playlistPath)!);
            try
            {
                using (var writer = File.CreateText(temporaryPath))
                    for (var node = playlist.Head; node != null; node = node.Next)
                        writer.WriteLine(node.FilePath);
                File.Move(temporaryPath, playlistPath, true);
            }
            finally { File.Delete(temporaryPath); }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Çalma listesi kaydedilemedi");
        }
    }

    private bool TryAddFile(string path, int index, out SongNode? node)
    {
        node = null;
        try
        {
            using var audio = new Mp3Player(path);
            double duration = audio.Duration;
            if (!double.IsFinite(duration) || duration <= 0) return false;
            string title = audio.Title;
            string artist = audio.Artist;
            node = playlist.InsertAt(index,
                title.Length > 0 ? title : Path.GetFileNameWithoutExtension(path),
                artist.Length > 0 ? artist : "-");
            node.FilePath = path;
            node.Duration = FormatTime(duration);
            return true;
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.Runtime.InteropServices.COMException)
        {
            return false;
        }
    }

    private void ChooseFile()
    {
        using var dialog = new OpenFileDialog { Filter = "MP3 dosyaları|*.mp3", Title = "Şarkı dosyasını seçin" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        pendingFile = dialog.FileName;
        fileLabel.Text = Path.GetFileName(pendingFile);
        UpdateControls();
    }

    private void AddPendingFile(bool afterSelection)
    {
        if (pendingFile == null) return;
        int index = playlist.Count;
        if (afterSelection)
        {
            if (grid.CurrentRow is not { Tag: SongNode } row) return;
            index = row.Index + 1;
        }
        if (TryAddFile(pendingFile, index, out var node))
        {
            pendingFile = null;
            fileLabel.Text = "";
            RefreshPlaylist(node);
            SavePlaylist();
        }
        else
            MessageBox.Show(this, "Ses dosyası okunamadı veya süresi belirlenemedi.", "Şarkı eklenemedi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void MoveTrack(bool upward)
    {
        var node = Selected;
        if (upward ? playlist.MoveUp(node) : playlist.MoveDown(node))
        {
            RefreshPlaylist(node);
            SavePlaylist();
        }
    }

    private void RemoveTrack()
    {
        if (Selected is not SongNode node) return;
        var neighbor = node.Next ?? node.Prev;
        if (node == playlist.Current) StopAudio();
        playlist.RemoveSelectedSong(node);
        RefreshPlaylist(neighbor);
        SavePlaylist();
    }

    private void Navigate(bool forward)
    {
        var node = forward ? playlist.Current?.Next : playlist.Current?.Prev;
        if (node == null) return;
        if (Playing) RunMedia(() => StartTrack(node));
        else
        {
            StopAudio();
            if (forward) playlist.NextSong();
            else playlist.PreviousSong();
            RefreshPlaylist(node);
        }
    }

    private void TogglePlay() => RunMedia(() =>
    {
        if (Playing)
        {
            player!.Pause();
            position = player.Position;
            progressTimer.Stop();
            paused = true;
            RefreshPlaylist(Selected);
        }
        else if (paused)
        {
            paused = false;
            player!.Play();
            progressTimer.Start();
            RefreshPlaylist(Selected);
        }
        else if ((Selected ?? playlist.Current) is SongNode node)
            StartTrack(node);
    });

    private void RunMedia(Action action)
    {
        try { action(); }
        catch (Exception ex) when (ex is InvalidOperationException or System.Runtime.InteropServices.COMException)
        {
            StopAudio();
            RefreshPlaylist(Selected);
            MessageBox.Show(this, ex.Message, "Ses oynatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void StartTrack(SongNode node)
    {
        if (node.FilePath == null) throw new InvalidOperationException("Şarkının ses dosyası bulunamadı.");
        double startAt = !Playing && node == timelineTrack && position < totalSeconds ? position : 0;
        StopAudio();
        playlist.SetCurrent(node);
        timelineTrack = node;
        player = new Mp3Player(node.FilePath);
        totalSeconds = player.Duration;
        node.Duration = FormatTime(totalSeconds);
        player.Volume(volume.Value);
        position = Math.Min(startAt, totalSeconds);
        player.Play();
        if (position > 0) player.Seek(position);
        progressTimer.Start();
        RefreshPlaylist(node);
    }

    private void StopAudio()
    {
        progressTimer.Stop();
        paused = false;
        position = 0;
        player?.Dispose();
        player = null;
    }
    private static double DeclaredSeconds(SongNode? node)
    {
        var parts = node?.Duration.Split(':');
        return parts?.Length == 2 && int.TryParse(parts[0], out int minutes) && int.TryParse(parts[1], out int seconds)
            ? minutes * 60d + seconds : 0;
    }

    private void SeekTo(double seconds)
    {
        position = Math.Clamp(seconds, 0, totalSeconds);
        player?.Seek(position);
        DisplayTimeline();
    }

    private void AdvanceTimeline()
    {
        if (player != null)
        {
            position = player.Position;
            if (player.Ended)
            {
                if (playlist.Current?.Next is SongNode nextTrack)
                {
                    StartTrack(nextTrack);
                    return;
                }
                StopAudio();
                RefreshPlaylist(Selected);
                return;
            }
        }
        DisplayTimeline();
    }

    private static string FormatTime(double seconds)
    {
        long whole = (long)Math.Max(0, seconds);
        return $"{whole / 60:00}:{whole % 60:00}";
    }

    private void DisplayTimeline()
    {
        seek.Enabled = totalSeconds > 0;
        seek.Display(position, totalSeconds);
        elapsedLabel.Text = FormatTime(seek.Value);
        totalLabel.Text = FormatTime(totalSeconds);
    }

    private void RefreshPlaylist(SongNode? selection)
    {
        refreshing = true;
        try
        {
            grid.Rows.Clear();
            int selectedIndex = -1;
            for (var node = playlist.Head; node != null; node = node.Next)
            {
                bool active = Playing && node == playlist.Current;
                int index = grid.Rows.Add(grid.Rows.Count + 1, node.Title, node.Artist,
                    node.Duration.Length == 0 ? "—" : node.Duration, active ? "Çalıyor" : "—");
                var row = grid.Rows[index];
                row.Tag = node;
                if (active)
                    row.DefaultCellStyle.ForeColor = row.DefaultCellStyle.SelectionForeColor = Green;
                if (node == selection) selectedIndex = index;
            }
            if (selectedIndex >= 0) grid.CurrentCell = grid.Rows[selectedIndex].Cells[0];
        }
        finally { refreshing = false; }
        UpdateControls();
    }

    private void UpdateControls()
    {
        var current = playlist.Current;
        if (timelineTrack != current)
        {
            timelineTrack = current;
            totalSeconds = DeclaredSeconds(current);
            position = 0;
        }
        DisplayTimeline();
        countLabel.Text = $"Çalma listesi   ·   {playlist.Count} şarkı";
        add.Enabled = pendingFile != null;
        insert.Enabled = pendingFile != null && Selected != null;
        up.Enabled = Selected?.Prev != null;
        down.Enabled = Selected?.Next != null;
        remove.Enabled = Selected != null;
        previous.Enabled = current?.Prev != null;
        next.Enabled = current?.Next != null;
        stop.Enabled = Playing || paused;
        play.Enabled = current != null;
        play.Icon = !Playing ? PlayerIcon.Play : PlayerIcon.Pause;
        play.AccessibleName = play.Text = !Playing ? "Çal" : "Duraklat";
        currentTitle.Text = current?.Title ?? "Çalma listesi boş";
        currentTitle.ForeColor = !Playing ? Color.White : Green;
        currentDetail.Text = current == null ? "" : $"{current.Artist}   ·   {(paused ? "Duraklatıldı" : !Playing ? "Durdu" : "Çalıyor")}";
    }
}







