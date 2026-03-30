using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs;

public class CreateTaskDto
{
    [Required]
    [StringLength(255)]
    [RegularExpression(@"^(?!\s*$).+", ErrorMessage = "Title is required.")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool? IsCompleted { get; set; }
}
