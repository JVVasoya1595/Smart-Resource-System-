using System.ComponentModel.DataAnnotations;

namespace SmartResource.ViewModels.Api;

public class CreateBookmarkRequest
{
    [Required]
    public int ResourceId { get; set; }
}

