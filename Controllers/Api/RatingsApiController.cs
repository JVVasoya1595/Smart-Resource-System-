using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartResource.Controllers;
using SmartResource.Data;
using SmartResource.Models;
using SmartResource.Security;
using SmartResource.ViewModels.Api;

namespace SmartResource.Controllers.Api;

[ApiController]
[Route("api/ratings")]
[Authorize(AuthenticationSchemes = AuthSchemes.Student)]
public class RatingsApiController(ApplicationDbContext db) : ControllerBase
{
    private readonly ApplicationDbContext _db = db;

    [HttpPost]
    public async Task<IActionResult> CreateOrUpdateRating(CreateRatingRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var resourceExists = await _db.Resources.AnyAsync(r =>
            r.ResourceId == request.ResourceId && r.Status == ResourceStatus.Approved);

        if (!resourceExists)
        {
            return NotFound(new { message = "Resource not found." });
        }

        var existing = await _db.Ratings.FirstOrDefaultAsync(r =>
            r.ResourceId == request.ResourceId && r.UserId == userId.Value);

        if (existing is null)
        {
            _db.Ratings.Add(new Rating
            {
                UserId = userId.Value,
                ResourceId = request.ResourceId,
                RatingValue = request.RatingValue
            });
        }
        else
        {
            existing.RatingValue = request.RatingValue;
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Rating saved successfully." });
    }
}

