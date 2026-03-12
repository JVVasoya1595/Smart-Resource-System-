using System.ComponentModel.DataAnnotations;

namespace SmartResource.Models;

public class Subject
{
    [Key]
    public int SubjectId { get; set; }
    
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

