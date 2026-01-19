using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.DTOs
{
    public class UpdateBookDto
    {
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string? Title { get; set; }

        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters")]
        public string? Author { get; set; }

        [StringLength(20, ErrorMessage = "ISBN cannot exceed 20 characters")]
        public string? ISBN { get; set; }

        public DateTime? PublishedDate { get; set; }
    }
}
