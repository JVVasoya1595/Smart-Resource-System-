using SmartResource.Models;

namespace SmartResource.ViewModels.Api;

public class UpdateUserRequest
{
    public UserRole? Role { get; set; }
    public bool? IsActive { get; set; }
}

