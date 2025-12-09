namespace LibraryAndBooks.API.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAuthor { get; set; }
        public string LastnameAuthor { get; set; }
        public DateTime DatePublication { get; set; }

        public int LibraryId { get; set; }
    }
}
