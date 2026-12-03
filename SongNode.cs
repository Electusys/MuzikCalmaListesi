namespace MuzikCalmaListesi;

/// <summary>
/// Çalma listesindeki tek bir şarkıyı tutan düğüm.
/// Prev bir önceki şarkıya, Next bir sonraki şarkıya bağlanır.
/// </summary>
public class SongNode
{
    public string Title { get; set; }
    public string Artist { get; set; }

    public SongNode? Next { get; set; }
    public SongNode? Prev { get; set; }

    public SongNode(string title, string artist)
    {
        Title = title;
        Artist = artist;
        Next = null;
        Prev = null;
    }

    public override string ToString()
    {
        return Title + " - " + Artist;
    }
}
