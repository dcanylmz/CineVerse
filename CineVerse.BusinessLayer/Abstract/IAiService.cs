namespace CineVerse.BusinessLayer.Abstract
{
    public interface IAiService
    {
        Task<string> TAskAsync(string prompt);
    }
}