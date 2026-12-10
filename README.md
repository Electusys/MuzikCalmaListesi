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

- **Dosya Seç** ile bir MP3 seçin. **Ekle** şarkıyı listenin sonuna ekler. Araya yerleştirmek için tablodan bir şarkı seçip **Araya Ekle** düğmesine basın. Yeni şarkı seçili satırın hemen altına eklenir. Başlık ve sanatçı dosya etiketlerinden okunur. Başlık eksikse dosya adı kullanılır. Süresi okunamayan dosyalar eklenmez.
- Ortadaki tablodan bir şarkı seçip **Yukarı Taşı**, **Aşağı Taşı** veya **Listeden Sil** düğmesini kullanın. Taşınan şarkı seçili kalır.
- Bir satıra çift tıklayın veya **Çal** düğmesini kullanın. Dosya yolu oturum boyunca saklanır.
- Alt bardaki ilerleme çubuğuna tıklayarak veya tutamacı sürükleyerek şarkıda gezinin. Sağdaki hoparlörün yanındaki çubuk ses seviyesini ayarlar. Başlangıç seviyesi %80’dir.
- Alt bardaki **Önceki** ve **Sonraki** komşu şarkıya geçer. **Duraklat** konumu korur, **Çal** devam eder ve **Durdur** başa döner.
Uygulama, başlangıçta çalıştırılabilir dosyanın yanındaki Songs klasöründen MP3 dosyalarını listeye ekler. Projedeki Songs klasörüne eklediğiniz MP3 dosyaları derleme sırasında çıktı dizinine kopyalanır.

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

`InsertAt` indeksi 0 ile başlar. `InsertAt` yeni düğümü iki komşunun arasına bağlar ve gerektiğinde `Head` veya `Tail` işaretçisini günceller.

### Sıra değiştirme

`MoveUp` ve `MoveDown` bitişik iki düğümün bağlantılarını değiştirir. `Current` aynı düğümü göstermeye devam eder. İlgili yönde komşu yoksa işlem `false` döner.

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



