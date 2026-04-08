using MDADomain.Services;
using MDADomain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MDARestAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IImageService _imageService;
    private readonly IEmailService _emailService;
    private readonly ILogger<HealthController> _logger;

    public HealthController(IImageService imageService, IEmailService emailService, ILogger<HealthController> logger)
    {
        _imageService = imageService;
        _emailService = emailService;
        _logger = logger;
    }

    /// <summary>
    /// Vérifier l'état de santé de l'API
    /// </summary>
    /// <returns>Statut "Healthy" si l'API est opérationnelle</returns>
    [ProducesResponseType(200)]
    [HttpGet]
    public IActionResult GetHealthStatus()
    {
        return Ok(new { status = "Healthy" });
    }
}
