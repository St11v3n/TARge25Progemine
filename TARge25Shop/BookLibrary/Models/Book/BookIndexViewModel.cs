namespace BookLibrary.Models.Book
{
    public class BookIndexViewModel
    {
        public Guid Id { get; set; }
       
        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public int PublishedYear { get; set; }

        public bool IsAvailable { get; set; }
    }
}
