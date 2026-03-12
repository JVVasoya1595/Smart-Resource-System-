using System.ComponentModel.DataAnnotations;

namespace SmartResource.ViewModels.Api;

public class CreateRatingRequest
{
    [Required]
    public int ResourceId { get; set; }

    [Range(1, 5)]
    public int RatingValue { get; set; }
}

