using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.Seed
{
    public static class ActorSeedData
    {
        public static List<Actor> GetActors()
        {
            return new List<Actor>
            {
                Create("Leonardo", "DiCaprio", new DateTime(1974, 11, 11), "Los Angeles", "ABD", "Titanic ve Inception gibi filmlerle tanınan oyuncu, The Revenant ile En İyi Erkek Oyuncu Oscar'ını kazandı."),
                Create("Matthew", "McConaughey", new DateTime(1969, 11, 4), "Uvalde, Teksas", "ABD", "Dallas Buyers Club ile Oscar kazandı, Interstellar'daki Cooper rolüyle geniş kitlelere ulaştı."),
                Create("Anne", "Hathaway", new DateTime(1982, 11, 12), "New York", "ABD", "Les Misérables'daki Fantine rolüyle En İyi Yardımcı Kadın Oyuncu Oscar'ını aldı."),
                Create("Christian", "Bale", new DateTime(1974, 1, 30), "Haverfordwest, Galler", "İngiltere", "Kara Şövalye üçlemesinde Batman'i canlandırdı, The Fighter ile Oscar kazandı."),
                Create("Heath", "Ledger", new DateTime(1979, 4, 4), "Perth", "Avustralya", "The Dark Knight'taki Joker rolüyle ölümünden sonra Oscar'a layık görüldü."),
                Create("Keanu", "Reeves", new DateTime(1964, 9, 2), "Beyrut", "Kanada", "The Matrix serisindeki Neo ve John Wick rolleriyle aksiyon sinemasının simge isimlerinden biri oldu."),
                Create("Carrie-Anne", "Moss", new DateTime(1967, 8, 21), "Burnaby", "Kanada", "The Matrix serisindeki Trinity rolüyle tanındı."),
                Create("Emma", "Stone", new DateTime(1988, 11, 6), "Scottsdale, Arizona", "ABD", "La La Land ve Poor Things filmleriyle iki kez En İyi Kadın Oyuncu Oscar'ını kazandı."),
                Create("Ryan", "Gosling", new DateTime(1980, 11, 12), "London, Ontario", "Kanada", "The Notebook, La La Land ve Blade Runner 2049 filmlerinin başrol oyuncusu."),
                Create("Tom", "Hanks", new DateTime(1956, 7, 9), "Concord, Kaliforniya", "ABD", "Philadelphia ve Forrest Gump ile üst üste iki yıl En İyi Erkek Oyuncu Oscar'ını kazandı."),
                Create("Morgan", "Freeman", new DateTime(1937, 6, 1), "Memphis, Tennessee", "ABD", "Kendine özgü sesiyle tanınan oyuncu, Million Dollar Baby ile Oscar kazandı."),
                Create("Tim", "Robbins", new DateTime(1958, 10, 16), "West Covina, Kaliforniya", "ABD", "The Shawshank Redemption'da Andy Dufresne'i canlandırdı, Mystic River ile Oscar kazandı."),
                Create("Brad", "Pitt", new DateTime(1963, 12, 18), "Shawnee, Oklahoma", "ABD", "Fight Club ve Se7en gibi filmlerin yıldızı, Once Upon a Time in Hollywood ile Oscar kazandı."),
                Create("Edward", "Norton", new DateTime(1969, 8, 18), "Boston, Massachusetts", "ABD", "Primal Fear, American History X ve Fight Club performanslarıyla tanındı."),
                Create("Marlon", "Brando", new DateTime(1924, 4, 3), "Omaha, Nebraska", "ABD", "On the Waterfront ve The Godfather ile iki kez En İyi Erkek Oyuncu Oscar'ını kazandı."),
                Create("Al", "Pacino", new DateTime(1940, 4, 25), "New York", "ABD", "The Godfather serisindeki Michael Corleone rolüyle ünlendi, Scent of a Woman ile Oscar kazandı."),
                Create("Russell", "Crowe", new DateTime(1964, 4, 7), "Wellington", "Yeni Zelanda", "Gladiator'daki Maximus rolüyle En İyi Erkek Oyuncu Oscar'ını kazandı."),
                Create("Joaquin", "Phoenix", new DateTime(1974, 10, 28), "San Juan, Porto Riko", "ABD", "Gladiator ve Her filmlerinde oynadı, Joker ile Oscar kazandı."),
                Create("Natalie", "Portman", new DateTime(1981, 6, 9), "Kudüs", "ABD", "Léon ile çocuk yaşta dikkat çekti, Black Swan ile En İyi Kadın Oyuncu Oscar'ını kazandı."),
                Create("Scarlett", "Johansson", new DateTime(1984, 11, 22), "New York", "ABD", "Lost in Translation ile tanındı, Marvel filmlerinde Black Widow'u canlandırdı."),
                Create("Robert", "Downey Jr.", new DateTime(1965, 4, 4), "New York", "ABD", "Iron Man rolüyle dünya çapında ünlendi, Oppenheimer ile Oscar kazandı."),
                Create("Cillian", "Murphy", new DateTime(1976, 5, 25), "Cork", "İrlanda", "Peaky Blinders dizisiyle tanındı, Oppenheimer ile En İyi Erkek Oyuncu Oscar'ını kazandı."),
                Create("Elijah", "Wood", new DateTime(1981, 1, 28), "Cedar Rapids, Iowa", "ABD", "Yüzüklerin Efendisi üçlemesinde Frodo Baggins'i canlandırdı."),
                Create("Ian", "McKellen", new DateTime(1939, 5, 25), "Burnley", "İngiltere", "Yüzüklerin Efendisi'ndeki Gandalf ve X-Men'deki Magneto rolleriyle tanınıyor."),
                Create("Kate", "Winslet", new DateTime(1975, 10, 5), "Reading", "İngiltere", "Titanic ile ünlendi, The Reader ile En İyi Kadın Oyuncu Oscar'ını kazandı."),
                Create("Johnny", "Depp", new DateTime(1963, 6, 9), "Owensboro, Kentucky", "ABD", "Karayip Korsanları serisindeki Kaptan Jack Sparrow rolüyle tanınıyor."),
                Create("Daniel", "Radcliffe", new DateTime(1989, 7, 23), "Londra", "İngiltere", "Sekiz filmlik Harry Potter serisinin başrol oyuncusu."),
                Create("Emma", "Watson", new DateTime(1990, 4, 15), "Paris", "İngiltere", "Harry Potter serisinde Hermione Granger'ı canlandırdı."),
                Create("Samuel L.", "Jackson", new DateTime(1948, 12, 21), "Washington, D.C.", "ABD", "Pulp Fiction'daki Jules rolüyle ünlendi, Marvel filmlerinde Nick Fury'yi oynadı."),
                Create("Haluk", "Bilginer", new DateTime(1954, 6, 5), "İzmir", "Türkiye", "Kış Uykusu filminde başrol oynadı, Şahsiyet dizisiyle Uluslararası Emmy kazandı."),
            };
        }

        private static Actor Create(string name, string surname, DateTime birthDate, string birthPlace, string nationality, string biography)
        {
            return new Actor
            {
                ActorName = name,
                ActorSurname = surname,
                ActorBirthDate = birthDate,
                ActorBirthPlace = birthPlace,
                ActorNationality = nationality,
                ActorBiography = biography,
                ActorStatus = true
            };
        }
    }
}