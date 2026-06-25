using System.ComponentModel.DataAnnotations;

namespace Axiom.Shared.Models;

public class LogRequestDto
{
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Message { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Level { get; set; }

    [StringLength(50)]
    public string? Client { get; set; }
}
