# Müzik Çalma Listesi Yönetim Sistemi

C# Windows Forms (.NET) ile yazılmış bir çalma listesi uygulamasıdır. Şarkılar hazır koleksiyonlar kullanılmadan, sıfırdan yazılmış **çift yönlü bağlı liste** üzerinde tutulur.

`List<T>`, `LinkedList<T>` ve dizi kullanılmaz. Her şarkı bir düğümdür; düğümler yalnızca `Prev` ve `Next` işaretçileriyle birbirine bağlanır.

## Gereksinimler

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Çalıştırma

Proje klasöründe:

```bash
dotnet run
```

Visual Studio kullanıyorsanız `MuzikCalmaListesi.slnx` dosyasını açıp çalıştırabilirsiniz.

## Ekran

Uygulama tek pencereden oluşur.

- Üstteki etiket, o an çalan şarkıyı gösterir.
- Şarkı adı ve sanatçı kutularına yazıp **Şarkı Ekle** ile listeye yeni şarkı eklenir. Yeni şarkı listenin sonuna gider.
- Ortadaki liste, şarkıları baştan sona sırayla gösterir. Çalan şarkı seçili gelir.
- **<< Önceki Şarkı** ve **Sonraki Şarkı >>** çalan şarkıyı komşu düğüme taşır.
- **Seçili Şarkıyı Sil**, seçili düğümü listeden çıkarır.
- Listeden bir satıra tıklamak, o şarkıyı çalan şarkı yapar.

Uygulama açıldığında deneme için beş örnek şarkı eklenir. İlk şarkı seçili başlar.

## Veri yapısı

Liste üç işaretçi tutar:

| İşaretçi | Görevi |
| --- | --- |
| `Head` | Listenin ilk şarkısı |
| `Tail` | Listenin son şarkısı |
| `Current` | O an çalan şarkı |

`Count` listedeki şarkı sayısını tutar.

### Ekleme

`AddSong` yeni düğümü `Tail` tarafına bağlar. Liste boşsa `Head`, `Tail` ve `Current` aynı düğümü gösterir.

### Silme

`RemoveSelectedSong` düğümü baştan, sondan veya aradan silebilir.

- Baştan silinince `Head` bir sonraki düğüme kayar.
- Sondan silinince `Tail` bir önceki düğüme kayar.
- Aradan silinince sol ve sağ komşular birbirine bağlanır.
- Silinen şarkı çalıyorsa `Current` bir sonrakine, sonraki yoksa bir öncekine alınır.

`RemoveByTitle` aynı silme işlemini şarkı adına göre yapar.

### İleri ve geri

- `NextSong`, `Current.Next` varsa çalan şarkıyı bir ileri alır. Son şarkıdaysa yerinde kalır.
- `PreviousSong`, `Current.Prev` varsa çalan şarkıyı bir geri alır. İlk şarkıdaysa yerinde kalır.

### Temizleme

`Clear` bütün düğüm bağlarını koparır; `Head`, `Tail` ve `Current` boşalır.

## Sınıflar

| Dosya | Görevi |
| --- | --- |
| `SongNode.cs` | Şarkı düğümü: ad, sanatçı, `Next`, `Prev` |
| `DoublyLinkedList.cs` | Çift yönlü bağlı liste ve işaretçi işlemleri |
| `Form1.cs` | Ekleme, silme, ileri ve geri düğmelerinin davranışı |
| `Form1.Designer.cs` | Pencere üzerindeki kontroller |
| `Program.cs` | Uygulamanın giriş noktası |

Liste kutusu yalnızca ekranda gösterim içindir. Asıl sıra `Head` düğümünden başlayıp `Next` ile `Tail` düğümüne kadar yürüyerek kurulur.
