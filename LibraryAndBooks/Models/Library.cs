namespace LibraryAndBooks.API.Models
{
    public class Library
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Street { get; set; }
        public int House { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
