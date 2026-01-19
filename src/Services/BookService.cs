using Library_Management_System.DTOs;
using Library_Management_System.Interfaces.Repositories;
using Library_Management_System.Interfaces.Services;
using Library_Management_System.Models;

namespace Library_Management_System.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<PagedResultDto<BookDto>> GetAllBooksAsync(string? search = null, int pageNumber = 1, int pageSize = 10)
        {
            IEnumerable<Book> books;

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                books = await _bookRepository.SearchAsync(search);
            }
            else
            {
                books = await _bookRepository.GetAllAsync();
            }

            var booksList = books.ToList();
            var totalCount = booksList.Count;

            // Apply pagination
            var pagedBooks = booksList
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    PublishedDate = b.PublishedDate
                })
                .ToList();

            return new PagedResultDto<BookDto>
            {
                Data = pagedBooks,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                return null;

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate
            };
        }

        public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
        {
            var book = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                ISBN = createBookDto.ISBN,
                PublishedDate = createBookDto.PublishedDate
            };

            var createdBook = await _bookRepository.CreateAsync(book);

            return new BookDto
            {
                Id = createdBook.Id,
                Title = createdBook.Title,
                Author = createdBook.Author,
                ISBN = createdBook.ISBN,
                PublishedDate = createdBook.PublishedDate
            };
        }

        public async Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                return null;

            // Perform partial update
            if (!string.IsNullOrWhiteSpace(updateBookDto.Title))
            {
                book.Title = updateBookDto.Title;
            }

            if (!string.IsNullOrWhiteSpace(updateBookDto.Author))
            {
                book.Author = updateBookDto.Author;
            }

            if (!string.IsNullOrWhiteSpace(updateBookDto.ISBN))
            {
                book.ISBN = updateBookDto.ISBN;
            }

            if (updateBookDto.PublishedDate.HasValue)
            {
                book.PublishedDate = updateBookDto.PublishedDate.Value;
            }

            var updatedBook = await _bookRepository.UpdateAsync(book);

            return new BookDto
            {
                Id = updatedBook.Id,
                Title = updatedBook.Title,
                Author = updatedBook.Author,
                ISBN = updatedBook.ISBN,
                PublishedDate = updatedBook.PublishedDate
            };
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            return await _bookRepository.DeleteAsync(id);
        }
    }
}
