using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.Messages
{
    public class MovieMessages
    {
        // CRUD Messages
        public const string Added = "Film başarıyla eklendi.";
        public const string Updated = "Film başarıyla güncellendi.";
        public const string Deleted = "Film başarıyla silindi.";
        public const string NotFound = "Film bulunamadı.";
        public const string AlreadyExists = "Bu film zaten mevcut.";

        // Validation Messages
        public const string TitleRequired = "Film adı boş geçilemez.";
        public const string TitleMaxLength = "Film adı en fazla 150 karakter olmalıdır.";
        public const string DescriptionRequired = "Film açıklaması boş geçilemez.";
        public const string PosterRequired = "Afiş adresi boş geçilemez.";
        public const string GenreRequired = "Lütfen bir kategori seçin.";
        public const string ReleaseDateRequired = "Çıkış tarihi boş geçilemez.";
        public const string DurationRange = "Film süresi 1 ile 600 dakika arasında olmalıdır.";
        public const string ImdbRange = "IMDb puanı 0 ile 10 arasında olmalıdır.";
    }
}
