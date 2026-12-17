using System.Net;
using EFCoreLearning.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Diagnostics.Tracing.Parsers.FrameworkEventSource;

namespace EFCoreLearning.Controllers;

[ApiController]
[Route("/api/[controller]")]
public sealed class ProductController(IProductService service) : ControllerBase
{
    [HttpGet("tracking")]
    public async Task<IActionResult> GetTracking(CancellationToken cancellationToken)
    {
        var result = await service.GetAllTrackingAsync(cancellationToken);
        if(result is null)
        {
            return NoContent();
        }
        return Ok(result);
    }
    [HttpGet("no-tracking")]
    public async Task<IActionResult> GetNoTracking(CancellationToken cancellationToken)
    {
        var result = await service.GetAllNoTrackingAsync(cancellationToken);
        if(result is null)
        {
            return NoContent();
        }
        return Ok(result);
    }
    [HttpGet("no-tracking-identity-resolution")]
    public async Task<IActionResult> GetNoTrackingIdentityResolution(CancellationToken cancellationToken)
    {
        var result = await service.GetAllNoTrackingWithIdentityResolutionAsync(cancellationToken);
        if(result is null)
        {
            return NoContent();
        }
        return Ok(result);
    }
    [HttpGet("projection")]
    public async Task<IActionResult> GetProjectionAsync(CancellationToken cancellationToken)
    {
        var result = await service.GetProductsProjectedAsync(cancellationToken);
        if(result is null)
        {
            return NoContent();
        }
        return Ok(result);
    }
    [HttpGet("custom-filter")]
    public async Task<IActionResult> GetProductsWithCustomFilterAsync(
        CancellationToken cancellationToken)
    {
        var result = await service.GetProductsWithCustomFilterAsync(
            cancellationToken);

        return Ok(result);
    }
    [HttpGet("identity-resolution-with-tracking/{id:int}")]
    public async Task<IActionResult> GetIdentityTrackingCheck(int id,CancellationToken cancellationToken)
    {
        return Ok(await service.TestTrackingIdentityResolutionAsync(id, cancellationToken));
    }
}