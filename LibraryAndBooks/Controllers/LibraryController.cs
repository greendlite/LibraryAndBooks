using LibraryAndBooks.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyModel;
using Library = LibraryAndBooks.API.Models.Library;

namespace LibraryAndBooks.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibraryController(AppDbContext context)
        {
            _context = context;
        }

        // Метод для получения всех библиотек
        [HttpGet]
        public IActionResult GetAllLibraries()
        {
            var libraries = _context.Libraries.ToList();
            return Ok(libraries);
        }

        // Метод получения одной библиотеки
        [HttpGet("{id}")]
        public IActionResult GetLibraryById(int id)
        {
            var library = _context.Libraries.FirstOrDefault(l => l.Id == id);

            if (library == null)
                return NotFound();

            return Ok(library);
        }

        [HttpPost]
        public IActionResult AddLibrary([FromBody] Library library) // Изменено здесь
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Проверяем, что библиотека не null
            if (library == null)
                return BadRequest("Данные библиотеки не предоставлены");

            _context.Libraries.Add(library);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetLibraryById),
                new { id = library.Id },
                library);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateLibrary(int id, [FromBody] Library updatedLibrary)
        {
            var library = _context.Libraries.FirstOrDefault(l => l.Id == id);

            if (library == null)
                return NotFound();

            // Проверяем, что объект не null
            if (updatedLibrary == null)
                return BadRequest("Данные библиотеки не предоставлены");

            library.Name = updatedLibrary.Name;
            library.Street = updatedLibrary.Street;
            library.House = updatedLibrary.House;

            _context.SaveChanges();

            return Ok(library);
        }

        [HttpPatch("{id}")]
        public IActionResult PatchLibrary(int id, string name, string street, int house)
        {
            var library = _context.Libraries.FirstOrDefault(l => l.Id == id);

            if (library == null)
                return NotFound();

            // Обновляем только то, что пришло
            if (name != null)
                library.Name = name;

            if (street != null)
                library.Street = street;

            if (house != null)
                library.House = house;

            _context.SaveChanges();

            return Ok(library);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteLibrary(int id)
        {
            var library = _context.Libraries.FirstOrDefault(l => l.Id == id);

            if (library == null)
                return NotFound();

            _context.Libraries.Remove(library);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
