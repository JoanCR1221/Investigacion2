using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LibraryService.WebAPI.Data;
using LibraryService.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace LibraryService.WebAPI.Controllers
{
    [ApiController]
    [Route("api/libraries/{libraryId}/[controller]")]
    [Authorize(Roles = "admin")]
    public class BooksController : ControllerBase
    {
        private readonly ILibrariesService _librariesService;
        private readonly IBooksService _booksService;

        public BooksController(IBooksService booksService, ILibrariesService librariesService)
        {
            _librariesService = librariesService;
            _booksService = booksService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int libraryId)
        {
            if (!await LibraryExists(libraryId))
                return NotFound();

            var books = await _booksService.Get(libraryId, null);
            return Ok(books);
        }

        [HttpGet("{bookId}")]
        public async Task<IActionResult> Get(int libraryId, int bookId)
        {
            if (!await LibraryExists(libraryId))
                return NotFound();

            var book = (await _booksService.Get(libraryId, new[] { bookId })).FirstOrDefault();
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int libraryId, Book book)
        {
            if (!await LibraryExists(libraryId))
                return NotFound();

            book.LibraryId = libraryId;
            var created = await _booksService.Add(book);
            return Ok(created);
        }

        [HttpPut("{bookId}")]
        public async Task<IActionResult> Update(int libraryId, int bookId, Book book)
        {
            if (!await LibraryExists(libraryId))
                return NotFound();

            var existing = (await _booksService.Get(libraryId, new[] { bookId })).FirstOrDefault();
            if (existing == null)
                return NotFound();

            book.Id = bookId;
            book.LibraryId = libraryId;
            await _booksService.Update(book);
            return NoContent();
        }

        [HttpDelete("{bookId}")]
        public async Task<IActionResult> Delete(int libraryId, int bookId)
        {
            if (!await LibraryExists(libraryId))
                return NotFound();

            var existing = (await _booksService.Get(libraryId, new[] { bookId })).FirstOrDefault();
            if (existing == null)
                return NotFound();

            await _booksService.Delete(existing);
            return NoContent();
        }

        private async Task<bool> LibraryExists(int libraryId)
        {
            return (await _librariesService.Get(new[] { libraryId })).Any();
        }
    }
}
