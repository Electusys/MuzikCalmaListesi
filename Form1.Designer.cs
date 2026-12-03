namespace MuzikCalmaListesi;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private Label lblCurrentSong;
    private Panel pnlAdd;
    private Label lblTitle;
    private TextBox txtTitle;
    private Label lblArtist;
    private TextBox txtArtist;
    private Button btnAddSong;
    private Label lblPlaylist;
    private ListBox lstPlaylist;
    private Panel pnlButtons;
    private Button btnPrevious;
    private Button btnNext;
    private Button btnRemove;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblCurrentSong = new Label();
        pnlAdd = new Panel();
        lblTitle = new Label();
        txtTitle = new TextBox();
        lblArtist = new Label();
        txtArtist = new TextBox();
        btnAddSong = new Button();
        lblPlaylist = new Label();
        lstPlaylist = new ListBox();
        pnlButtons = new Panel();
        btnPrevious = new Button();
        btnNext = new Button();
        btnRemove = new Button();
        pnlAdd.SuspendLayout();
        pnlButtons.SuspendLayout();
        SuspendLayout();

        lblCurrentSong.Dock = DockStyle.Top;
        lblCurrentSong.Height = 64;
        lblCurrentSong.BackColor = Color.FromArgb(30, 64, 175);
        lblCurrentSong.ForeColor = Color.White;
        lblCurrentSong.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblCurrentSong.Padding = new Padding(20, 0, 20, 0);
        lblCurrentSong.TextAlign = ContentAlignment.MiddleLeft;
        lblCurrentSong.Text = "Şu An Çalıyor:";

        pnlAdd.Dock = DockStyle.Top;
        pnlAdd.Height = 84;
        pnlAdd.Padding = new Padding(20, 8, 20, 8);

        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(20, 10);
        lblTitle.Text = "Şarkı Adı";

        txtTitle.Location = new Point(20, 36);
        txtTitle.Size = new Size(250, 27);
        txtTitle.PlaceholderText = "Örn: Gülpembe";
        txtTitle.TabIndex = 0;

        lblArtist.AutoSize = true;
        lblArtist.Location = new Point(286, 10);
        lblArtist.Text = "Sanatçı";

        txtArtist.Location = new Point(286, 36);
        txtArtist.Size = new Size(230, 27);
        txtArtist.PlaceholderText = "Örn: Barış Manço";
        txtArtist.TabIndex = 1;

        btnAddSong.Location = new Point(532, 34);
        btnAddSong.Size = new Size(208, 30);
        btnAddSong.Text = "Şarkı Ekle";
        btnAddSong.TabIndex = 2;
        btnAddSong.Click += btnAddSong_Click;

        pnlAdd.Controls.Add(lblTitle);
        pnlAdd.Controls.Add(txtTitle);
        pnlAdd.Controls.Add(lblArtist);
        pnlAdd.Controls.Add(txtArtist);
        pnlAdd.Controls.Add(btnAddSong);

        lblPlaylist.Dock = DockStyle.Top;
        lblPlaylist.Height = 28;
        lblPlaylist.Padding = new Padding(20, 4, 0, 0);
        lblPlaylist.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPlaylist.Text = "Çalma Listesi";

        lstPlaylist.Dock = DockStyle.Fill;
        lstPlaylist.Font = new Font("Segoe UI", 11F);
        lstPlaylist.IntegralHeight = false;
        lstPlaylist.BorderStyle = BorderStyle.FixedSingle;
        lstPlaylist.TabIndex = 3;
        lstPlaylist.SelectedIndexChanged += lstPlaylist_SelectedIndexChanged;

        pnlButtons.Dock = DockStyle.Bottom;
        pnlButtons.Height = 68;

        btnPrevious.Location = new Point(20, 16);
        btnPrevious.Size = new Size(232, 36);
        btnPrevious.Text = "<< Önceki Şarkı";
        btnPrevious.TabIndex = 4;
        btnPrevious.Click += btnPrevious_Click;

        btnNext.Location = new Point(264, 16);
        btnNext.Size = new Size(232, 36);
        btnNext.Text = "Sonraki Şarkı >>";
        btnNext.TabIndex = 5;
        btnNext.Click += btnNext_Click;

        btnRemove.Location = new Point(508, 16);
        btnRemove.Size = new Size(232, 36);
        btnRemove.Text = "Seçili Şarkıyı Sil";
        btnRemove.TabIndex = 6;
        btnRemove.Click += btnRemove_Click;

        pnlButtons.Controls.Add(btnPrevious);
        pnlButtons.Controls.Add(btnNext);
        pnlButtons.Controls.Add(btnRemove);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 520);
        MinimumSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);
        Text = "Müzik Çalma Listesi Yönetim Sistemi";
        AcceptButton = btnAddSong;

        // Dock sırası: önce Fill, sonra kenarlar. Son eklenen üst şerit en üste oturur.
        Controls.Add(lstPlaylist);
        Controls.Add(pnlButtons);
        Controls.Add(lblPlaylist);
        Controls.Add(pnlAdd);
        Controls.Add(lblCurrentSong);

        pnlAdd.ResumeLayout(false);
        pnlAdd.PerformLayout();
        pnlButtons.ResumeLayout(false);
        ResumeLayout(false);

        Load += Form1_Load;
    }
}
