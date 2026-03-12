using System.ComponentModel.DataAnnotations;

namespace SmartResource.ViewModels.Api;

public class CreateCommentRequest
{
    [Required]
    public int ResourceId { get; set; }

    [Required]
    public string CommentText { get; set; } = string.Empty;
}

