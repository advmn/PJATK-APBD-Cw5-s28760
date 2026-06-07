using System.ComponentModel.DataAnnotations;

namespace WebAppHospital.DTOs;

public class BedAssignmentRequestDto
{
    [Required]
    public DateTime From { get; set; }

    public DateTime? To { get; set; }  // opcjonalne

    [Required]
    [MaxLength(300)]
    public string BedType { get; set; } = null!;

    [Required]
    [MaxLength(300)]
    public string Ward { get; set; } = null!;
}