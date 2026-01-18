using Library_Management_System.DTOs;

namespace Library_Management_System.Interfaces.Services
{
    public interface IBookService
    {
        Task<PagedResultDto<BookDto>> GetAllBooksAsync(string? search = null, int pageNumber = 1, int pageSize = 10);
        Task<BookDto?> GetBookByIdAsync(int id);
        Task<BookDto> CreateBookAsync(CreateBookDto createBookDto);
        Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto);
        Task<bool> DeleteBookAsync(int id);
    }
}
