namespace CineVerse.BusinessLayer.Messages
{
    public class ReviewMessages
    {
        public const string TitleRequired = "Yorum başlığı boş geçilemez.";
        public const string TitleLength = "Yorum başlığı 5 ile 100 karakter arasında olmalıdır.";
        public const string CommentRequired = "Yorum boş geçilemez.";
        public const string CommentLength = "Yorum 20 ile 2000 karakter arasında olmalıdır.";
        public const string RatingRange = "Puan 1 ile 10 arasında olmalıdır.";
        public const string MovieRequired = "Yorum yapılacak film bulunamadı.";
        public const string UserRequired = "Lütfen bir kullanıcı seçin.";
        public const string AlreadyReviewed = "Bu filme zaten yorum yaptınız.";
    }
}