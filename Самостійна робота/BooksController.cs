using Microsoft.AspNetCore.Mvc;
using LibrarySystem;
using LibraryApi.Models;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("books")]
    public class BooksController : ControllerBase
    {
        private readonly Library _library;

        public BooksController(Library library)
        {
            _library = library;
        }

        // GET /books — список усіх книг
        [HttpGet]
        public IActionResult GetAll()
        {
            var books = _library.Books
                .Select(b => new BookDto(b.Title, b.Author, b.Year, b.IsAvailable))
                .ToList();
            return Ok(books);
        }

        // POST /books — додати книгу
        [HttpPost]
        public IActionResult AddBook([FromBody] AddBookRequest req)
        {
            try
            {
                var book = new Book(req.Title, req.Author, req.Year);
                _library.AddBook(book);
                return CreatedAtAction(nameof(GetAll), null,
                    new SuccessResponse("Книгу успішно додано.",
                        new BookDto(book.Title, book.Author, book.Year, book.IsAvailable)));
            }
            catch (ArgumentException ex)       { return BadRequest(new ErrorResponse(ex.Message)); }
            catch (ArgumentOutOfRangeException ex) { return BadRequest(new ErrorResponse(ex.Message)); }
            catch (InvalidOperationException ex)   { return Conflict(new ErrorResponse(ex.Message)); }
        }

        // POST /books/borrow — позичити книгу
        [HttpPost("borrow")]
        public IActionResult BorrowBook([FromBody] BorrowReturnRequest req)
        {
            try
            {
                var book = _library.BorrowBook(req.Title);
                return Ok(new SuccessResponse("Книгу видано.",
                    new BookDto(book.Title, book.Author, book.Year, book.IsAvailable)));
            }
            catch (ArgumentException ex)       { return BadRequest(new ErrorResponse(ex.Message)); }
            catch (KeyNotFoundException ex)    { return NotFound(new ErrorResponse(ex.Message)); }
            catch (InvalidOperationException ex) { return Conflict(new ErrorResponse(ex.Message)); }
        }

        // POST /books/return — повернути книгу
        [HttpPost("return")]
        public IActionResult ReturnBook([FromBody] BorrowReturnRequest req)
        {
            try
            {
                _library.ReturnBook(req.Title);
                return Ok(new SuccessResponse($"Книгу \"{req.Title}\" повернено."));
            }
            catch (ArgumentException ex)       { return BadRequest(new ErrorResponse(ex.Message)); }
            catch (KeyNotFoundException ex)    { return NotFound(new ErrorResponse(ex.Message)); }
            catch (InvalidOperationException ex) { return Conflict(new ErrorResponse(ex.Message)); }
        }

        // GET /books/find?author=...&fromYear=...&toYear=... — пошук
        [HttpGet("find")]
        public IActionResult FindBooks(
            [FromQuery] string? author,
            [FromQuery] int? fromYear,
            [FromQuery] int? toYear)
        {
            try
            {
                var result = _library.FindBooks(author, fromYear, toYear)
                    .Select(b => new BookDto(b.Title, b.Author, b.Year, b.IsAvailable))
                    .ToList();
                return Ok(result);
            }
            catch (ArgumentException ex) { return BadRequest(new ErrorResponse(ex.Message)); }
        }

        // GET /books/statistics — статистика
        [HttpGet("statistics")]
        public IActionResult GetStatistics()
        {
            var s = _library.GetStatistics();
            return Ok(new
            {
                s.Total,
                s.Available,
                s.Borrowed,
                AverageYear = Math.Round(s.AverageYear, 1),
                s.OldestBookTitle
            });
        }
    }

    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        // GET /health — перевірка працездатності
        [HttpGet]
        public IActionResult Health()
        {
            return Ok(new
            {
                status  = "healthy",
                service = "Library REST API",
                version = "1.0.0",
                time    = DateTime.UtcNow
            });
        }
    }
}
