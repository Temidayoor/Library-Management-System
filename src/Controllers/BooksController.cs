using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Library_Management_System.DTOs;
using Library_Management_System.Helpers;
using Library_Management_System.Interfaces.Services;

namespace Library_Management_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // All endpoints require authentication
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        /// <summary>
        /// Retrieve all books
        /// </summary>
        /// <param name="search">Optional search term to filter by title or author</param>
        /// <param name="pageNumber">Page number (default: 1)</param>
        /// <param name="pageSize">Number of items per page (default: 10)</param>
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<BookDto>>> GetAllBooks(
            [FromQuery] string? search = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var result = await _bookService.GetAllBooksAsync(search, pageNumber, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// Get a book by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Book with ID {id} not found" });
            }

            return Ok(book);
        }

        /// <summary>
        /// Add a new book
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<BookDto>>> CreateBook([FromBody] CreateBookDto createBookDto)
        {
            var book = await _bookService.CreateBookAsync(createBookDto);

            var response = ApiResponse<BookDto>.SuccessResponse(
                data: null!,
                message: "Book created successfully");

            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, response);
        }

        /// <summary>
        /// Update a book's details
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<BookDto>>> UpdateBook(int id, [FromBody] UpdateBookDto updateBookDto)
        {
            var book = await _bookService.UpdateBookAsync(id, updateBookDto);
            if (book == null)
            {
                var notFoundResponse = ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found");
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<BookDto>.SuccessResponse(book, "Book updated successfully");
            return Ok(response);
        }

        /// <summary>
        /// Delete a book by its ID
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteBook(int id)
        {
            var deleted = await _bookService.DeleteBookAsync(id);
            if (!deleted)
            {
                var notFoundResponse = ApiResponse<object>.ErrorResponse($"Book with ID {id} not found");
                return NotFound(notFoundResponse);
            }

            var response = ApiResponse<object>.SuccessResponse(null!, "Book deleted successfully");
            return Ok(response);
        }
    }
}
