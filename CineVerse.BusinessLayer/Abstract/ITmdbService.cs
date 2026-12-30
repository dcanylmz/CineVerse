namespace CineVerse.BusinessLayer.Abstract
{
    public interface ITmdbService
    {
        Task<string?> TGetPersonPhotoUrlAsync(string fullName);
    }
}
