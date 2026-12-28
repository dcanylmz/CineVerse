using System;
using System.Collections.Generic;
using System.Text;

namespace CineVerse.BusinessLayer.Messages
{
    public class MovieActorMessages
    {
        public const string AlreadyInCast = "Bu oyuncu zaten filmin kadrosunda.";
        public const string ActorRequired = "Lütfen bir oyuncu seçin.";
        public const string CharacterRequired = "Karakter adı boş geçilemez.";
        public const string CharacterMaxLength = "Karakter adı en fazla 100 karakter olmalıdır.";
        public const string CastOrderInvalid = "Sıra 1 veya daha büyük olmalıdır.";
    }
}
