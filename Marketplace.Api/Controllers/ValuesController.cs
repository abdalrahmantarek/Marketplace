using Marketplace.Domain.ClassifiedAds;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassifiedAdsController : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] CreateClassifiedAdRequest request)
    {
        var ad = new ClassifiedAd(Guid.NewGuid(), request.OwnerId);
        ad.SetTitle(request.Title);
        ad.UpdateText(request.Description);
        ad.UpdatePrice(request.Price);

        
        return Ok(new
        {
            adId = ad.Id,
            ownerId = ad.OwnerId,
            ad.Title,
            ad.Description,
            ad.Price
        });
    }
}

public record CreateClassifiedAdRequest(
    Guid OwnerId,
    string Title,
    string Description,
    decimal Price
);
