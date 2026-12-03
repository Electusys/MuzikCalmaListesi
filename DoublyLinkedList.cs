namespace MuzikCalmaListesi;

/// <summary>
/// Şarkıları Head ve Tail arasında çift yönlü bağlarla tutan liste.
/// Hazır koleksiyon kullanılmaz; düğümler yalnızca Next ve Prev ile gezilir.
/// </summary>
public class DoublyLinkedList
{
    public SongNode? Head { get; private set; }
    public SongNode? Tail { get; private set; }
    public SongNode? Current { get; private set; }
    public int Count { get; private set; }

    public DoublyLinkedList()
    {
        Head = null;
        Tail = null;
        Current = null;
        Count = 0;
    }

    /// <summary>
    /// Yeni şarkıyı listenin sonuna (Tail) ekler.
    /// Liste boşsa Head, Tail ve Current aynı düğümü gösterir.
    /// </summary>
    public void AddSong(string title, string artist)
    {
        SongNode newNode = new SongNode(title, artist);

        if (Head == null)
        {
            Head = newNode;
            Tail = newNode;
            Current = newNode;
        }
        else
        {
            // Eski son düğümün sağına bağla, sonra Tail'i yeni düğüme kaydır.
            newNode.Prev = Tail;
            Tail!.Next = newNode;
            Tail = newNode;
        }

        Count++;
    }

    /// <summary>
    /// Verilen düğümü listeden çıkarır. Baş, son ve ara silmede komşu bağları günceller.
    /// Silinen düğüm Current ise Current bir sonrakine, o yoksa bir öncekine alınır.
    /// </summary>
    public bool RemoveSelectedSong(SongNode target)
    {
        SongNode? temp = Head;

        while (temp != null)
        {
            if (temp == target)
            {
                Unlink(target);
                return true;
            }

            temp = temp.Next;
        }

        return false;
    }

    /// <summary>
    /// Başlığa göre ilk eşleşen şarkıyı siler.
    /// </summary>
    public bool RemoveByTitle(string title)
    {
        SongNode? temp = Head;

        while (temp != null)
        {
            if (temp.Title == title)
            {
                Unlink(temp);
                return true;
            }

            temp = temp.Next;
        }

        return false;
    }

    /// <summary>
    /// Current bir sonraki düğüme ilerler. Son şarkıdaysa yerinde kalır.
    /// </summary>
    public SongNode? NextSong()
    {
        if (Current != null && Current.Next != null)
        {
            Current = Current.Next;
        }

        return Current;
    }

    /// <summary>
    /// Current bir önceki düğüme döner. İlk şarkıdaysa yerinde kalır.
    /// </summary>
    public SongNode? PreviousSong()
    {
        if (Current != null && Current.Prev != null)
        {
            Current = Current.Prev;
        }

        return Current;
    }

    /// <summary>
    /// ListBox'ta seçilen düğümü, bağlantıları bozmadan Current yapar.
    /// </summary>
    public bool SetCurrent(SongNode node)
    {
        SongNode? temp = Head;

        while (temp != null)
        {
            if (temp == node)
            {
                Current = node;
                return true;
            }

            temp = temp.Next;
        }

        return false;
    }

    /// <summary>
    /// Tüm düğümlerin bağını koparır ve işaretçileri sıfırlar.
    /// </summary>
    public void Clear()
    {
        SongNode? temp = Head;

        while (temp != null)
        {
            SongNode? next = temp.Next;
            temp.Prev = null;
            temp.Next = null;
            temp = next;
        }

        Head = null;
        Tail = null;
        Current = null;
        Count = 0;
    }

    /// <summary>
    /// target düğümünü komşularından ayırır.
    /// </summary>
    private void Unlink(SongNode target)
    {
        if (Current == target)
        {
            if (target.Next != null)
            {
                Current = target.Next;
            }
            else
            {
                Current = target.Prev;
            }
        }

        if (target == Head && target == Tail)
        {
            // Listede tek düğüm vardı.
            Head = null;
            Tail = null;
            Current = null;
        }
        else if (target == Head)
        {
            // Baştan sil: Head bir sağa kayar, yeni başın solu boşalır.
            Head = target.Next;
            Head!.Prev = null;
        }
        else if (target == Tail)
        {
            // Sondan sil: Tail bir sola kayar, yeni sonun sağı boşalır.
            Tail = target.Prev;
            Tail!.Next = null;
        }
        else
        {
            // Aradan sil: sol komşu sağ komşuya, sağ komşu sol komşuya bağlanır.
            target.Prev!.Next = target.Next;
            target.Next!.Prev = target.Prev;
        }

        target.Next = null;
        target.Prev = null;
        Count--;
    }
}
