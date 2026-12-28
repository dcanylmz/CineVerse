namespace CineVerse.EntityLayer.Entities
{
    public class AppUser
    {
        public int AppUserId { get; set; }

        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string? ImageUrl { get; set; }
        public bool Status { get; set; } = true;
        public DateTime CreatedDate { get; set; }

        public List<Review> Reviews { get; set; }

    }
}
