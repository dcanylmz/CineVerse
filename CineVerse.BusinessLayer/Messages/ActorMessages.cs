using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.Messages
{
    public class ActorMessages
    {
        public const string NameRequired = "Oyuncu adı boş geçilemez.";
        public const string NameLength = "Oyuncu adı 2 ile 50 karakter arasında olmalıdır.";
        public const string SurnameRequired = "Oyuncu soyadı boş geçilemez.";
        public const string SurnameMaxLength = "Oyuncu soyadı en fazla 50 karakter olmalıdır.";
        public const string BirthPlaceRequired = "Doğum yeri boş geçilemez.";
        public const string HasMovies = "Bu oyuncu bir filmin kadrosunda. Önce kadrodan çıkarın.";

        public const string NationalityRequired = "Uyruk boş geçilemez.";
        public const string BiographyMaxLength = "Biyografi en fazla 2000 karakter olmalıdır.";
        public const string BirthDateInvalid = "Doğum tarihi gelecekte olamaz.";
        public const string ImageInvalid = "Geçerli bir görsel adresi girin.";
    }
}
