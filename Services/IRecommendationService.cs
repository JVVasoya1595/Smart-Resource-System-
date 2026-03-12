using SmartResource.Models;
using SmartResource.ViewModels;

namespace SmartResource.Services;

public interface IRecommendationService
{
    double CalculatePopularityScore(double averageRating, int bookmarks, int views);
    double CalculatePopularityScore(Resource resource);
    Task<List<ResourceListItemViewModel>> GetRelatedAsync(int resourceId, string subject, int count = 4);
}

