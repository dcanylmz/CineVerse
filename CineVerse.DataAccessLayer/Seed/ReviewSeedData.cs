using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Seed
{
    // "Bu kullanıcı, bu filme, bu yorumu yazdı" bilgisi
    public class ReviewSeedItem
    {
        public string UserEmail { get; set; }
        public string MovieTitle { get; set; }
        public string Title { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public bool IsApproved { get; set; }
        public bool ContainsSpoiler { get; set; }
        public int DaysAgo { get; set; }
    }

    // Tanıtım amaçlı kurgusal kullanıcılar ve yorumlar
    public static class ReviewSeedData
    {
        public static List<AppUser> GetUsers()
        {
            return new List<AppUser>
            {
                Create("Ayşe", "Yılmaz", "ayse@example.com", 60),
                Create("Mehmet", "Demir", "mehmet@example.com", 90),
                Create("Zeynep", "Kaya", "zeynep@example.com", 120),
                Create("Can", "Öztürk", "can@example.com", 150),
                Create("Elif", "Şahin", "elif@example.com", 180),
                Create("Burak", "Çelik", "burak@example.com", 210),
                Create("Selin", "Arslan", "selin@example.com", 240),
                Create("Emre", "Doğan", "emre@example.com", 270),
                Create("Deniz", "Koç", "deniz@example.com", 300),
                Create("Merve", "Aydın", "merve@example.com", 330),
            };
        }

        public static List<ReviewSeedItem> GetReviews()
        {
            return new List<ReviewSeedItem>
            {
                new() { UserEmail = "mehmet@example.com", MovieTitle = "Başlangıç", Title = "Defalarca izledim", Comment = "Her izleyişte yeni bir ayrıntı yakalıyorum, finali hâlâ tartışıyoruz.", Rating = 10, IsApproved = true, ContainsSpoiler = false, DaysAgo = 1 },
                new() { UserEmail = "zeynep@example.com", MovieTitle = "Başlangıç", Title = "Dikkat isteyen bir film", Comment = "İlk izleyişte biraz karışık geldi ama kurgusu gerçekten çok zekice.", Rating = 8, IsApproved = true, ContainsSpoiler = false, DaysAgo = 8 },
                new() { UserEmail = "can@example.com", MovieTitle = "Yıldızlararası", Title = "Müzikleri unutulmaz", Comment = "Hans Zimmer'ın müzikleri ve baba kız ilişkisi beni çok etkiledi.", Rating = 10, IsApproved = true, ContainsSpoiler = false, DaysAgo = 15 },
                new() { UserEmail = "elif@example.com", MovieTitle = "Yıldızlararası", Title = "Sonu beni şaşırttı", Comment = "Cooper'ın kütüphane sahnesinde her şey yerine oturdu, gözlerim doldu.", Rating = 9, IsApproved = true, ContainsSpoiler = true, DaysAgo = 22 },
                new() { UserEmail = "burak@example.com", MovieTitle = "Kara Şövalye", Title = "Joker efsanesi", Comment = "Heath Ledger bu rolde adeta başka bir seviyeye çıkmış.", Rating = 10, IsApproved = true, ContainsSpoiler = false, DaysAgo = 29 },
                new() { UserEmail = "selin@example.com", MovieTitle = "Kara Şövalye", Title = "Sadece bir kahraman filmi değil", Comment = "İyilik ve kötülük üzerine düşündüren, temposu hiç düşmeyen bir film.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 36 },
                new() { UserEmail = "emre@example.com", MovieTitle = "Esaretin Bedeli", Title = "Umut üzerine en iyi film", Comment = "Andy'nin sabrı ve Red ile dostluğu uzun süre aklımdan çıkmadı.", Rating = 10, IsApproved = true, ContainsSpoiler = false, DaysAgo = 43 },
                new() { UserEmail = "ayse@example.com", MovieTitle = "Esaretin Bedeli", Title = "Herkes izlemeli", Comment = "Yavaş başlıyor gibi görünse de finali her dakikasına değiyor.", Rating = 10, IsApproved = true, ContainsSpoiler = false, DaysAgo = 50 },
                new() { UserEmail = "deniz@example.com", MovieTitle = "Matrix", Title = "Hâlâ çok taze", Comment = "Yıllar geçmesine rağmen aksiyon sahneleri ve fikri hâlâ etkileyici.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 7 },
                new() { UserEmail = "merve@example.com", MovieTitle = "Aşıklar Şehri", Title = "Renkleri büyüleyici", Comment = "Müzikleri ve renkleri harika, sonu ise insanın içini burkuyor.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 14 },
                new() { UserEmail = "mehmet@example.com", MovieTitle = "Aşıklar Şehri", Title = "Bana göre değildi", Comment = "Müzikal sevmediğim için bazı bölümler bana uzun geldi.", Rating = 6, IsApproved = true, ContainsSpoiler = false, DaysAgo = 21 },
                new() { UserEmail = "zeynep@example.com", MovieTitle = "Titanik", Title = "Klasik bir aşk hikayesi", Comment = "Süresi uzun ama hiç sıkılmadan izledim, dekorlar muhteşem.", Rating = 8, IsApproved = true, ContainsSpoiler = false, DaysAgo = 28 },
                new() { UserEmail = "can@example.com", MovieTitle = "Dövüş Kulübü", Title = "Bambaşka bir deneyim", Comment = "Tüketim toplumunu bu kadar sert eleştiren az film var.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 35 },
                new() { UserEmail = "elif@example.com", MovieTitle = "Dövüş Kulübü", Title = "Büyük sürpriz", Comment = "Tyler'ın aslında kim olduğunu öğrenince filmi baştan izledim.", Rating = 9, IsApproved = false, ContainsSpoiler = true, DaysAgo = 42 },
                new() { UserEmail = "burak@example.com", MovieTitle = "Baba", Title = "Sinemanın zirvesi", Comment = "Marlon Brando ve Al Pacino'yu aynı filmde izlemek büyük keyif.", Rating = 10, IsApproved = true, ContainsSpoiler = false, DaysAgo = 49 },
                new() { UserEmail = "selin@example.com", MovieTitle = "Yeşil Yol", Title = "Mendil hazırlayın", Comment = "John Coffey karakteri beni derinden etkiledi, çok ağladım.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 6 },
                new() { UserEmail = "emre@example.com", MovieTitle = "Kış Uykusu", Title = "Diyalogları çok güçlü", Comment = "Haluk Bilginer müthiş oynuyor, Kapadokya manzaraları da büyüleyici.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 13 },
                new() { UserEmail = "deniz@example.com", MovieTitle = "Kış Uykusu", Title = "Sabır istiyor", Comment = "Üç saati aşan süresi herkese göre değil ama sonunda değdi.", Rating = 7, IsApproved = true, ContainsSpoiler = false, DaysAgo = 20 },
                new() { UserEmail = "merve@example.com", MovieTitle = "Yedi", Title = "Gerilimi hiç bitmiyor", Comment = "Karanlık atmosferi ve finaliyle türünün en iyilerinden.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 27 },
                new() { UserEmail = "ayse@example.com", MovieTitle = "Cinnet", Title = "Geceleri izlemeyin", Comment = "Otelin koridorları bile tek başına ürkütmeye yetiyor.", Rating = 8, IsApproved = true, ContainsSpoiler = false, DaysAgo = 34 },
                new() { UserEmail = "mehmet@example.com", MovieTitle = "Korku Seansı", Title = "Gerçekten korkuttu", Comment = "Ani sahnelere yüklenmeden gerilimi yavaş yavaş kuruyor.", Rating = 8, IsApproved = true, ContainsSpoiler = false, DaysAgo = 41 },
                new() { UserEmail = "zeynep@example.com", MovieTitle = "Kapan", Title = "Çok zekice yazılmış", Comment = "Hem korkutuyor hem de düşündürüyor, ayrıntıları çok iyi.", Rating = 8, IsApproved = true, ContainsSpoiler = false, DaysAgo = 48 },
                new() { UserEmail = "can@example.com", MovieTitle = "Can Dostum", Title = "Yüzümde gülümsemeyle bitti", Comment = "Hem çok güldüm hem duygulandım, oyuncuların uyumu harika.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 5 },
                new() { UserEmail = "elif@example.com", MovieTitle = "Truman Show", Title = "Zamanının ötesinde", Comment = "Günümüzün sosyal medya dünyasını yıllar önceden anlatmış.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 12 },
                new() { UserEmail = "burak@example.com", MovieTitle = "Ruhların Kaçışı", Title = "Her yaşa uygun", Comment = "Çocuğumla birlikte izledik, ikimiz de hayran kaldık.", Rating = 10, IsApproved = true, ContainsSpoiler = false, DaysAgo = 19 },
                new() { UserEmail = "selin@example.com", MovieTitle = "Aslan Kral", Title = "Çocukluğumun filmi", Comment = "Müzikleri hâlâ ezberimde, her izleyişte aynı duyguyu veriyor.", Rating = 9, IsApproved = true, ContainsSpoiler = false, DaysAgo = 26 },
                new() { UserEmail = "emre@example.com", MovieTitle = "Yüzüklerin Efendisi: Kralın Dönüşü", Title = "Destansı bir final", Comment = "Savaş sahneleri ve müzikleri sinema salonunda unutulmazdı.", Rating = 10, IsApproved = true, ContainsSpoiler = false, DaysAgo = 33 },
                new() { UserEmail = "deniz@example.com", MovieTitle = "Harry Potter ve Felsefe Taşı", Title = "Sihirli bir başlangıç", Comment = "Hogwarts'ı ilk kez görmek bugün bile heyecan veriyor.", Rating = 8, IsApproved = true, ContainsSpoiler = false, DaysAgo = 40 },
                new() { UserEmail = "merve@example.com", MovieTitle = "John Wick", Title = "Aksiyon sevenlere", Comment = "Hikayesi basit ama dövüş sahneleri çok iyi çekilmiş.", Rating = 7, IsApproved = false, ContainsSpoiler = false, DaysAgo = 47 },
                new() { UserEmail = "ayse@example.com", MovieTitle = "Diriliş", Title = "Görüntüleri nefes kesici", Comment = "Doğal ışıkla çekilen sahneler insanı filmin içine alıyor.", Rating = 8, IsApproved = false, ContainsSpoiler = false, DaysAgo = 4 },
                new() { UserEmail = "mehmet@example.com", MovieTitle = "Whiplash", Title = "Kalbim hızlandı", Comment = "Final sahnesinde nefesimi tuttuğumu sonradan fark ettim.", Rating = 10, IsApproved = false, ContainsSpoiler = false, DaysAgo = 11 },
                new() { UserEmail = "zeynep@example.com", MovieTitle = "Prestij", Title = "İki kez izlenmeli", Comment = "İkinci izleyişte bütün ipuçlarının ortada olduğunu gördüm.", Rating = 9, IsApproved = false, ContainsSpoiler = false, DaysAgo = 18 },
            };
        }

        private static AppUser Create(string name, string surname, string email, int daysAgo)
        {
            return new AppUser
            {
                Name = name,
                Surname = surname,
                Email = email,
                Status = true,
                CreatedDate = DateTime.Now.AddDays(-daysAgo)
            };
        }
    }
}