namespace CineVerse.DataAccessLayer.Seed
{
    // "Bu oyuncu, bu filmde, bu karakteri oynadı" bilgisi
    public class CastSeedItem
    {
        public string MovieTitle { get; set; }
        public string ActorName { get; set; }
        public string ActorSurname { get; set; }
        public string CharacterName { get; set; }
        public int CastOrder { get; set; }
        public bool IsLeadingRole { get; set; }
    }

    public static class CastSeedData
    {
        public static List<CastSeedItem> GetCast()
        {
            return new List<CastSeedItem>
            {
                new() { MovieTitle = "Başlangıç", ActorName = "Leonardo", ActorSurname = "DiCaprio", CharacterName = "Dom Cobb", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Başlangıç", ActorName = "Cillian", ActorSurname = "Murphy", CharacterName = "Robert Fischer", CastOrder = 2, IsLeadingRole = false },
                new() { MovieTitle = "Yıldızlararası", ActorName = "Matthew", ActorSurname = "McConaughey", CharacterName = "Cooper", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Yıldızlararası", ActorName = "Anne", ActorSurname = "Hathaway", CharacterName = "Brand", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Matrix", ActorName = "Keanu", ActorSurname = "Reeves", CharacterName = "Neo", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Matrix", ActorName = "Carrie-Anne", ActorSurname = "Moss", CharacterName = "Trinity", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Blade Runner 2049: Bıçak Sırtı", ActorName = "Ryan", ActorSurname = "Gosling", CharacterName = "K", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Kara Şövalye", ActorName = "Christian", ActorSurname = "Bale", CharacterName = "Bruce Wayne (Batman)", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Kara Şövalye", ActorName = "Heath", ActorSurname = "Ledger", CharacterName = "Joker", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Kara Şövalye", ActorName = "Morgan", ActorSurname = "Freeman", CharacterName = "Lucius Fox", CastOrder = 3, IsLeadingRole = false },
                new() { MovieTitle = "Kara Şövalye", ActorName = "Cillian", ActorSurname = "Murphy", CharacterName = "Dr. Jonathan Crane", CastOrder = 4, IsLeadingRole = false },
                new() { MovieTitle = "Gladyatör", ActorName = "Russell", ActorSurname = "Crowe", CharacterName = "Maximus", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Gladyatör", ActorName = "Joaquin", ActorSurname = "Phoenix", CharacterName = "Commodus", CastOrder = 2, IsLeadingRole = false },
                new() { MovieTitle = "John Wick", ActorName = "Keanu", ActorSurname = "Reeves", CharacterName = "John Wick", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Yenilmezler", ActorName = "Robert", ActorSurname = "Downey Jr.", CharacterName = "Tony Stark (Iron Man)", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Yenilmezler", ActorName = "Scarlett", ActorSurname = "Johansson", CharacterName = "Natasha Romanoff (Black Widow)", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Yenilmezler", ActorName = "Samuel L.", ActorSurname = "Jackson", CharacterName = "Nick Fury", CastOrder = 3, IsLeadingRole = false },
                new() { MovieTitle = "Esaretin Bedeli", ActorName = "Tim", ActorSurname = "Robbins", CharacterName = "Andy Dufresne", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Esaretin Bedeli", ActorName = "Morgan", ActorSurname = "Freeman", CharacterName = "Red", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Forrest Gump", ActorName = "Tom", ActorSurname = "Hanks", CharacterName = "Forrest Gump", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Baba", ActorName = "Marlon", ActorSurname = "Brando", CharacterName = "Vito Corleone", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Baba", ActorName = "Al", ActorSurname = "Pacino", CharacterName = "Michael Corleone", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Dövüş Kulübü", ActorName = "Brad", ActorSurname = "Pitt", CharacterName = "Tyler Durden", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Dövüş Kulübü", ActorName = "Edward", ActorSurname = "Norton", CharacterName = "Anlatıcı", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Yeşil Yol", ActorName = "Tom", ActorSurname = "Hanks", CharacterName = "Paul Edgecomb", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Kış Uykusu", ActorName = "Haluk", ActorSurname = "Bilginer", CharacterName = "Aydın", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Para Avcısı", ActorName = "Leonardo", ActorSurname = "DiCaprio", CharacterName = "Jordan Belfort", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Para Avcısı", ActorName = "Matthew", ActorSurname = "McConaughey", CharacterName = "Mark Hanna", CastOrder = 2, IsLeadingRole = false },
                new() { MovieTitle = "Büyük Budapeşte Oteli", ActorName = "Edward", ActorSurname = "Norton", CharacterName = "Henckels", CastOrder = 1, IsLeadingRole = false },
                new() { MovieTitle = "Sıkıysa Yakala", ActorName = "Leonardo", ActorSurname = "DiCaprio", CharacterName = "Frank Abagnale Jr.", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Sıkıysa Yakala", ActorName = "Tom", ActorSurname = "Hanks", CharacterName = "Carl Hanratty", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Titanik", ActorName = "Leonardo", ActorSurname = "DiCaprio", CharacterName = "Jack Dawson", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Titanik", ActorName = "Kate", ActorSurname = "Winslet", CharacterName = "Rose DeWitt Bukater", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Aşıklar Şehri", ActorName = "Ryan", ActorSurname = "Gosling", CharacterName = "Sebastian", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Aşıklar Şehri", ActorName = "Emma", ActorSurname = "Stone", CharacterName = "Mia", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Not Defteri", ActorName = "Ryan", ActorSurname = "Gosling", CharacterName = "Noah Calhoun", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Sil Baştan", ActorName = "Kate", ActorSurname = "Winslet", CharacterName = "Clementine", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Sil Baştan", ActorName = "Elijah", ActorSurname = "Wood", CharacterName = "Patrick", CastOrder = 2, IsLeadingRole = false },
                new() { MovieTitle = "Çılgın Aptal Aşk", ActorName = "Ryan", ActorSurname = "Gosling", CharacterName = "Jacob Palmer", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Çılgın Aptal Aşk", ActorName = "Emma", ActorSurname = "Stone", CharacterName = "Hannah", CastOrder = 2, IsLeadingRole = false },
                new() { MovieTitle = "Yedi", ActorName = "Brad", ActorSurname = "Pitt", CharacterName = "Dedektif Mills", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Yedi", ActorName = "Morgan", ActorSurname = "Freeman", CharacterName = "Dedektif Somerset", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Prestij", ActorName = "Christian", ActorSurname = "Bale", CharacterName = "Alfred Borden", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Prestij", ActorName = "Scarlett", ActorSurname = "Johansson", CharacterName = "Olivia Wenscombe", CastOrder = 2, IsLeadingRole = false },
                new() { MovieTitle = "Zindan Adası", ActorName = "Leonardo", ActorSurname = "DiCaprio", CharacterName = "Teddy Daniels", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Siyah Kuğu", ActorName = "Natalie", ActorSurname = "Portman", CharacterName = "Nina Sayers", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Ucuz Roman", ActorName = "Samuel L.", ActorSurname = "Jackson", CharacterName = "Jules Winnfield", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Köstebek", ActorName = "Leonardo", ActorSurname = "DiCaprio", CharacterName = "Billy Costigan", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Akıl Defteri", ActorName = "Carrie-Anne", ActorSurname = "Moss", CharacterName = "Natalie", CastOrder = 1, IsLeadingRole = false },
                new() { MovieTitle = "Karayip Korsanları: Siyah İnci'nin Laneti", ActorName = "Johnny", ActorSurname = "Depp", CharacterName = "Jack Sparrow", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Diriliş", ActorName = "Leonardo", ActorSurname = "DiCaprio", CharacterName = "Hugh Glass", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Jurassic Park", ActorName = "Samuel L.", ActorSurname = "Jackson", CharacterName = "Ray Arnold", CastOrder = 1, IsLeadingRole = false },
                new() { MovieTitle = "Yüzüklerin Efendisi: Yüzük Kardeşliği", ActorName = "Elijah", ActorSurname = "Wood", CharacterName = "Frodo Baggins", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Yüzüklerin Efendisi: Yüzük Kardeşliği", ActorName = "Ian", ActorSurname = "McKellen", CharacterName = "Gandalf", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Yüzüklerin Efendisi: Kralın Dönüşü", ActorName = "Elijah", ActorSurname = "Wood", CharacterName = "Frodo Baggins", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Yüzüklerin Efendisi: Kralın Dönüşü", ActorName = "Ian", ActorSurname = "McKellen", CharacterName = "Gandalf", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Harry Potter ve Felsefe Taşı", ActorName = "Daniel", ActorSurname = "Radcliffe", CharacterName = "Harry Potter", CastOrder = 1, IsLeadingRole = true },
                new() { MovieTitle = "Harry Potter ve Felsefe Taşı", ActorName = "Emma", ActorSurname = "Watson", CharacterName = "Hermione Granger", CastOrder = 2, IsLeadingRole = true },
                new() { MovieTitle = "Oyuncak Hikayesi", ActorName = "Tom", ActorSurname = "Hanks", CharacterName = "Woody (seslendirme)", CastOrder = 1, IsLeadingRole = true },
            };
        }
    }
}