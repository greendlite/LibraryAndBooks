using LibraryAndBooks.API.Data;
using LibraryAndBooks.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAndBooks.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookController(AppDbContext context)
        {
            _context = context;
        }

        // Получить все книги
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var books = _context.Books.ToList();
            return Ok(books);
        }

        // Получить книгу по id
        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // Создать книгу
        [HttpPost]
        [HttpPost]
        public IActionResult AddBook([FromBody] Book book)
        {
            if (book == null)
                return BadRequest("Book data is required");

            // Проверяем обязательные поля
            if (string.IsNullOrWhiteSpace(book.Name))
                return BadRequest("Book name is required");

            if (string.IsNullOrWhiteSpace(book.NameAuthor))
                return BadRequest("Author first name is required");

            if (string.IsNullOrWhiteSpace(book.LastnameAuthor))
                return BadRequest("Author last name is required");

            // Проверяем существование библиотеки
            if (book.LibraryId <= 0)
                return BadRequest("Library ID is required");

            var library = _context.Libraries.FirstOrDefault(l => l.Id == book.LibraryId);
            if (library == null)
                return BadRequest($"Library with ID {book.LibraryId} not found");

            // Устанавливаем дату публикации, если не указана
            if (book.DatePublication == default)
                book.DatePublication = DateTime.UtcNow;

            _context.Books.Add(book);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        }

        // Полное обновление книги - ИЗМЕНЕНО: принимаем объект Book
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, [FromBody] Book updatedBook)
        {
            if (updatedBook == null)
                return BadRequest("Book data is required");

            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            // Проверяем обязательные поля
            if (string.IsNullOrWhiteSpace(updatedBook.Name))
                return BadRequest("Book name is required");

            if (string.IsNullOrWhiteSpace(updatedBook.NameAuthor))
                return BadRequest("Author first name is required");

            if (string.IsNullOrWhiteSpace(updatedBook.LastnameAuthor))
                return BadRequest("Author last name is required");

            // Проверяем существование библиотеки
            if (updatedBook.LibraryId <= 0)
                return BadRequest("Library ID is required");

            var library = _context.Libraries.FirstOrDefault(l => l.Id == updatedBook.LibraryId);
            if (library == null)
                return BadRequest($"Library with ID {updatedBook.LibraryId} not found");

            book.Name = updatedBook.Name;
            book.NameAuthor = updatedBook.NameAuthor;
            book.LastnameAuthor = updatedBook.LastnameAuthor;
            book.DatePublication = updatedBook.DatePublication;
            book.LibraryId = updatedBook.LibraryId;

            _context.SaveChanges();
            return Ok(book);
        }

        // Частичное обновление книги - ИЗМЕНЕНО: используем JsonPatch или отдельную модель
        [HttpPatch("{id}")]
        public IActionResult PatchBook(int id, [FromBody] BookPatchModel patchData)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            // Обновляем только то, что пришло
            if (!string.IsNullOrWhiteSpace(patchData.Name))
                book.Name = patchData.Name;

            if (!string.IsNullOrWhiteSpace(patchData.NameAuthor))
                book.NameAuthor = patchData.NameAuthor;

            if (!string.IsNullOrWhiteSpace(patchData.LastnameAuthor))
                book.LastnameAuthor = patchData.LastnameAuthor;

            if (patchData.DatePublication.HasValue)
                book.DatePublication = patchData.DatePublication.Value;

            if (patchData.LibraryId.HasValue)
            {
                var library = _context.Libraries.FirstOrDefault(l => l.Id == patchData.LibraryId.Value);
                if (library == null)
                    return BadRequest($"Library with ID {patchData.LibraryId.Value} not found");
                book.LibraryId = patchData.LibraryId.Value;
            }

            _context.SaveChanges();
            return Ok(book);
        }

        // Удалить книгу
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            _context.SaveChanges();
            return NoContent();
        }

        // Модель для частичного обновления
        public class BookPatchModel
        {
            public string? Name { get; set; }
            public string? NameAuthor { get; set; }
            public string? LastnameAuthor { get; set; }
            public DateTime? DatePublication { get; set; }
            public int? LibraryId { get; set; }
        }
    }
}
