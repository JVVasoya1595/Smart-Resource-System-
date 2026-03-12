using System.ComponentModel.DataAnnotations;

namespace SmartResource.ViewModels.Api;

public class CreateResourceReportRequest
{
    [Required, MaxLength(300)]
    public string Reason { get; set; } = string.Empty;
}

