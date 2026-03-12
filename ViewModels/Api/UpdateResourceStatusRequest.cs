using System.ComponentModel.DataAnnotations;
using SmartResource.Models;

namespace SmartResource.ViewModels.Api;

public class UpdateResourceStatusRequest
{
    [Required]
    public ResourceStatus? Status { get; set; }

    [MaxLength(500)]
    public string? RejectionReason { get; set; }
}

