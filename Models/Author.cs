namespace BookReviewApp.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly BirthDate { get; set; }
        public Country Country { get; set; }
        public string Bio { get; set; }
        public ICollection<BookAuthor> AuthorBooks { get; set; }

    }
}
