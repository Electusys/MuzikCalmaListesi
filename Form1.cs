namespace MuzikCalmaListesi;

public partial class Form1 : Form
{
    private readonly DoublyLinkedList playlist = new DoublyLinkedList();

    // Liste yenilenirken SelectedIndex değişimi Current'ı ezmesin.
    private bool listeyiGuncelliyor;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        playlist.AddSong("Gülpembe", "Barış Manço");
        playlist.AddSong("Resimdeki Gözyaşları", "Cem Karaca");
        playlist.AddSong("Firuze", "Sezen Aksu");
        playlist.AddSong("Ceviz Ağacı", "Cem Karaca");
        playlist.AddSong("Dönence", "Barış Manço");

        // İlk eklenen şarkı, boş listeye eklendiği için Current olur.
        RefreshPlaylist();
    }

    private void btnAddSong_Click(object sender, EventArgs e)
    {
        string title = txtTitle.Text.Trim();
        string artist = txtArtist.Text.Trim();

        if (title.Length == 0 || artist.Length == 0)
        {
            MessageBox.Show(
                "Şarkı adı ve sanatçı birlikte girilmelidir.",
                "Eksik bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        playlist.AddSong(title, artist);
        txtTitle.Clear();
        txtArtist.Clear();
        txtTitle.Focus();
        RefreshPlaylist();
    }

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        playlist.PreviousSong();
        RefreshPlaylist();
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        playlist.NextSong();
        RefreshPlaylist();
    }

    private void btnRemove_Click(object sender, EventArgs e)
    {
        if (lstPlaylist.SelectedItem is not SongNode selected)
        {
            MessageBox.Show(
                "Silinecek şarkı yok.",
                "Çalma listesi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        playlist.RemoveSelectedSong(selected);
        RefreshPlaylist();
    }

    private void lstPlaylist_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (listeyiGuncelliyor)
        {
            return;
        }

        if (lstPlaylist.SelectedItem is SongNode selected)
        {
            playlist.SetCurrent(selected);
            ShowCurrentSong();
        }
    }

    /// <summary>
    /// ListBox'ı Head'den Tail'e Next ile dolaşarak yeniden doldurur.
    /// Current düğümü listede seçili bırakır.
    /// </summary>
    private void RefreshPlaylist()
    {
        listeyiGuncelliyor = true;
        lstPlaylist.Items.Clear();

        SongNode? temp = playlist.Head;
        int index = 0;
        int currentIndex = -1;

        while (temp != null)
        {
            lstPlaylist.Items.Add(temp);

            if (temp == playlist.Current)
            {
                currentIndex = index;
            }

            temp = temp.Next;
            index++;
        }

        if (currentIndex >= 0)
        {
            lstPlaylist.SelectedIndex = currentIndex;
        }

        lblPlaylist.Text = "Çalma Listesi (" + playlist.Count + " şarkı)";
        listeyiGuncelliyor = false;
        ShowCurrentSong();
    }

    private void ShowCurrentSong()
    {
        if (playlist.Current == null)
        {
            lblCurrentSong.Text = "Şu An Çalıyor: (çalma listesi boş)";
            return;
        }

        lblCurrentSong.Text = "Şu An Çalıyor: " + playlist.Current.Title + " - " + playlist.Current.Artist;
    }
}
