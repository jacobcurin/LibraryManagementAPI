using System.ComponentModel.DataAnnotations;

namespace LibraryManagementAPI.DTOs
{
    public class CreateBookDto
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;
        
        [Required]
        [StringLength(80)]
        public string Genre { get; set; } = string.Empty;
        
        [Range(0, int.MaxValue)]
        public int Stock {  get; set; }
    }
}
