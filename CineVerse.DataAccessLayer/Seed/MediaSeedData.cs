namespace CineVerse.DataAccessLayer.Seed
{
    // Filmlerin geniş kapak görselleri ve fragman adresleri (film adı -> adres)
    public static class MediaSeedData
    {
        public static Dictionary<string, string> GetCovers()
        {
            return new Dictionary<string, string>
            {
                ["Başlangıç"] = "https://image.tmdb.org/t/p/w1280/s3TBrRGB1iav7gFOCNx3H31MoES.jpg",
                ["Yıldızlararası"] = "https://image.tmdb.org/t/p/w1280/xJHokMbljvjADYdit5fK5VQsXEG.jpg",
                ["Matrix"] = "https://image.tmdb.org/t/p/w1280/fNG7i7RqMErkcqhohV2a6cV1Ehy.jpg",
                ["Blade Runner 2049: Bıçak Sırtı"] = "https://image.tmdb.org/t/p/w1280/ilRyazdMJwN05exqhwK4tMKBYZs.jpg",
                ["Geleceğe Dönüş"] = "https://image.tmdb.org/t/p/w1280/5bzPWQ2dFUl2aZKkp7ILJVVkRed.jpg",
                ["Kara Şövalye"] = "https://image.tmdb.org/t/p/w1280/nMKdUUepR0i5zn0y1T4CsSB5chy.jpg",
                ["Gladyatör"] = "https://image.tmdb.org/t/p/w1280/Ar7QuJ7sJEiC0oP3I8fKBKIQD9u.jpg",
                ["John Wick"] = "https://image.tmdb.org/t/p/w1280/ff2ti5DkA9UYLzyqhQfI2kZqEuh.jpg",
                ["Yenilmezler"] = "https://image.tmdb.org/t/p/w1280/9BBTo63ANSmhC4e6r62OJFuK2GL.jpg",
                ["Mad Max: Fury Road"] = "https://image.tmdb.org/t/p/w1280/gqrnQA6Xppdl8vIb2eJc58VC1tW.jpg",
                ["Esaretin Bedeli"] = "https://image.tmdb.org/t/p/w1280/kXfqcdQKsToO0OUXHcrrNCHDBzO.jpg",
                ["Forrest Gump"] = "https://image.tmdb.org/t/p/w1280/3h1JZGDhZ8nzxdgvkxha0qBqi05.jpg",
                ["Baba"] = "https://image.tmdb.org/t/p/w1280/tmU7GeKVybMWFButWEGl2M4GeiP.jpg",
                ["Dövüş Kulübü"] = "https://image.tmdb.org/t/p/w1280/hZkgoQYus5vegHoetLkCJzb17zJ.jpg",
                ["Yeşil Yol"] = "https://image.tmdb.org/t/p/w1280/l6hQWH9eDksNJNiXWYRkWqikOdu.jpg",
                ["Kış Uykusu"] = "https://image.tmdb.org/t/p/w1280/fotAOepDgZPyNJhDgpqHaRJY3aV.jpg",
                ["Whiplash"] = "https://image.tmdb.org/t/p/w1280/fRGxZuo7jJUWQsVg9PREb98Aclp.jpg",
                ["Can Dostum"] = "https://image.tmdb.org/t/p/w1280/bGksau9GGu0uJ8DJQ8DYc9JW5LM.jpg",
                ["Para Avcısı"] = "https://image.tmdb.org/t/p/w1280/7Nwnmyzrtd0FkcRyPqmdzTPppQa.jpg",
                ["Sıkıysa Yakala"] = "https://i.ytimg.com/vi/71rDQ7z4eFg/maxresdefault.jpg",
                ["Titanik"] = "https://image.tmdb.org/t/p/w1280/rzdPqYx7Um4FUZeD8wpXqjAUcEm.jpg",
                ["Aşıklar Şehri"] = "https://image.tmdb.org/t/p/w1280/nlPCdZlHtRNcF6C9hzUH4ebmV1w.jpg",
                ["Not Defteri"] = "https://image.tmdb.org/t/p/w1280/qom1SZSENdmHFNZBXbtJAU0WTlC.jpg",
                ["Cinnet"] = "https://image.tmdb.org/t/p/w1280/mmd1HnuvAzFc4iuVJcnBrhDNEKr.jpg",
                ["Yaratık"] = "https://image.tmdb.org/t/p/w1280/AmR3JG1VQVxU8TfAvljUhfSFUOx.jpg",
                ["Kapan"] = "https://image.tmdb.org/t/p/w1280/vZ7EVk7FaNEWYqlVWbFLHP8Z0LU.jpg",
                ["O"] = "https://image.tmdb.org/t/p/w1280/tcheoA2nPATCm2vvXw2hVQoaEFD.jpg",
                ["Yedi"] = "https://image.tmdb.org/t/p/w1280/i5H7zusQGsysGQ8i6P361Vnr0n2.jpg",
                ["Zindan Adası"] = "https://image.tmdb.org/t/p/w1280/rbZvGN1A1QyZuoKzhCw8QPmf2q0.jpg",
                ["Ucuz Roman"] = "https://image.tmdb.org/t/p/w1280/suaEOtk1N1sgg2MTM7oZd2cfVp3.jpg",
                ["Köstebek"] = "https://image.tmdb.org/t/p/w1280/6WRrGYalXXveItfpnipYdayFkQB.jpg",
                ["Karayip Korsanları: Siyah İnci'nin Laneti"] = "https://image.tmdb.org/t/p/w1280/wW7Wt5bXzPy4VOEE4LTIUDyDgBo.jpg",
                ["Kutsal Hazine Avcıları"] = "https://i.ytimg.com/vi/XkkzKHCx154/maxresdefault.jpg",
                ["Jurassic Park"] = "https://image.tmdb.org/t/p/w1280/79bJL9ydAMYVltuNTt4VhxORqIz.jpg",
                ["Yüzüklerin Efendisi: Yüzük Kardeşliği"] = "https://image.tmdb.org/t/p/w1280/x2RS3uTcsJJ9IfjNPcgDmukoEcQ.jpg",
                ["Yüzüklerin Efendisi: Kralın Dönüşü"] = "https://image.tmdb.org/t/p/w1280/2u7zbn8EudG6kLlBzUYqP8RyFU4.jpg",
                ["Harry Potter ve Felsefe Taşı"] = "https://image.tmdb.org/t/p/w1280/hziiv14OpD73u9gAak4XDDfBKa2.jpg",
                ["Oyuncak Hikayesi"] = "https://image.tmdb.org/t/p/w1280/3Rfvhy1Nl6sSGJwyjb0QiZzZYlB.jpg",
                ["Aslan Kral"] = "https://image.tmdb.org/t/p/w1280/wXsQvli6tWqja51pYxXNG1LFIGV.jpg",
                ["Ruhların Kaçışı"] = "https://image.tmdb.org/t/p/w1280/Ab8mkHmkYADjU7wQiOkia9BzGvS.jpg",
                ["Yukarı Bak"] = "https://image.tmdb.org/t/p/w1280/hGGC9gKo7CFE3fW07RA587e5kol.jpg"
            };
        }

        public static Dictionary<string, string> GetTrailers()
        {
            return new Dictionary<string, string>
            {
                ["Başlangıç"] = "https://www.youtube.com/watch?v=YoHD9XEInc0",
                ["Yıldızlararası"] = "https://www.youtube.com/watch?v=zSWdZVtXT7E",
                ["Matrix"] = "https://www.youtube.com/watch?v=vKQi3bBA1y8",
                ["Blade Runner 2049: Bıçak Sırtı"] = "https://www.youtube.com/watch?v=gCcx85zbxz4",
                ["Geleceğe Dönüş"] = "https://www.youtube.com/watch?v=qvsgGtivCgs",
                ["Kara Şövalye"] = "https://www.youtube.com/watch?v=EXeTwQWrcwY",
                ["Gladyatör"] = "https://www.youtube.com/watch?v=owK1qxDselE",
                ["John Wick"] = "https://www.youtube.com/watch?v=C0BMx-qxsP4",
                ["Yenilmezler"] = "https://www.youtube.com/watch?v=eOrNdBpGMv8",
                ["Mad Max: Fury Road"] = "https://www.youtube.com/watch?v=hEJnMQG9ev8",
                ["Esaretin Bedeli"] = "https://www.youtube.com/watch?v=PLl99DlL6b4",
                ["Forrest Gump"] = "https://www.youtube.com/watch?v=bLvqoHBptjg",
                ["Baba"] = "https://www.youtube.com/watch?v=UaVTIH8mujA",
                ["Dövüş Kulübü"] = "https://www.youtube.com/watch?v=qtRKdVHc-cE",
                ["Yeşil Yol"] = "https://www.youtube.com/watch?v=Ki4haFrqSrw",
                ["Kış Uykusu"] = "https://www.youtube.com/watch?v=uQ4pVSau2P4",
                ["Whiplash"] = "https://www.youtube.com/watch?v=7d_jQycdQGo",
                ["Can Dostum"] = "https://www.youtube.com/watch?v=34WIbmXkewU",
                ["Para Avcısı"] = "https://www.youtube.com/watch?v=iszwuX1AK6A",
                ["Büyük Budapeşte Oteli"] = "https://www.youtube.com/watch?v=1Fg5iWmQjwk",
                ["Truman Show"] = "https://www.youtube.com/watch?v=dlnmQbPGuls",
                ["Sıkıysa Yakala"] = "https://www.youtube.com/watch?v=71rDQ7z4eFg",
                ["Titanik"] = "https://www.youtube.com/watch?v=kVrqfYjkTdQ",
                ["Aşıklar Şehri"] = "https://www.youtube.com/watch?v=0pdqf4P9MB8",
                ["Not Defteri"] = "https://www.youtube.com/watch?v=FC6biTjEyZw",
                ["Sil Baştan"] = "https://www.youtube.com/watch?v=07-QBnEkgXU",
                ["Çılgın Aptal Aşk"] = "https://www.youtube.com/watch?v=8iCwtxJejik",
                ["Cinnet"] = "https://www.youtube.com/watch?v=S014oGZiSdI",
                ["Yaratık"] = "https://www.youtube.com/watch?v=jQ5lPt9edzQ",
                ["Kapan"] = "https://www.youtube.com/watch?v=DzfpyUB60YY",
                ["Korku Seansı"] = "https://www.youtube.com/watch?v=k10ETZ41q5o",
                ["O"] = "https://www.youtube.com/watch?v=FnCdOQsX5kc",
                ["Yedi"] = "https://www.youtube.com/watch?v=znmZoVkCjpI",
                ["Prestij"] = "https://www.youtube.com/watch?v=o4gHCmTQDVI",
                ["Zindan Adası"] = "https://www.youtube.com/watch?v=5iaYLCiq5RM",
                ["Siyah Kuğu"] = "https://www.youtube.com/watch?v=5jaI1XOB-bs",
                ["Ucuz Roman"] = "https://www.youtube.com/watch?v=s7EdQ4FqbhY",
                ["Köstebek"] = "https://www.youtube.com/watch?v=iojhqm0JTW4",
                ["Akıl Defteri"] = "https://www.youtube.com/watch?v=HDWylEQSwFo",
                ["Karayip Korsanları: Siyah İnci'nin Laneti"] = "https://www.youtube.com/watch?v=naQr0uTrH_s",
                ["Diriliş"] = "https://www.youtube.com/watch?v=LoebZZ8K5N0",
                ["Kutsal Hazine Avcıları"] = "https://www.youtube.com/watch?v=XkkzKHCx154",
                ["Jurassic Park"] = "https://www.youtube.com/watch?v=QWBKEmWWL38",
                ["Yüzüklerin Efendisi: Yüzük Kardeşliği"] = "https://www.youtube.com/watch?v=V75dMMIW2B4",
                ["Yüzüklerin Efendisi: Kralın Dönüşü"] = "https://www.youtube.com/watch?v=r5X-hFf6Bwo",
                ["Harry Potter ve Felsefe Taşı"] = "https://www.youtube.com/watch?v=VyHV0BRtdxo",
                ["Oyuncak Hikayesi"] = "https://www.youtube.com/watch?v=v-PjgYDrg70",
                ["Aslan Kral"] = "https://www.youtube.com/watch?v=lFzVJEksoDY",
                ["Ruhların Kaçışı"] = "https://www.youtube.com/watch?v=ByXuk9QqQkk",
                ["Yukarı Bak"] = "https://www.youtube.com/watch?v=ORFWdXl_zJ4"
            };
        }
    }
}
