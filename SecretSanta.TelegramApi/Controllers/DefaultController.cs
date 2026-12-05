using Microsoft.AspNetCore.Mvc;

using SecretSanta.Localization.Localizers;
using SecretSanta.Localization.Services;

namespace SecretSanta.TelegramApi.Controllers;

[ApiController]
[Route("api")]
public class DefaultController : ControllerBase
{
    [HttpGet("health")]
    public IResult HealthCheck()
        => Results.Ok(new { status = "ok" });

    [HttpGet("localization")]
    public IResult GetLocalization(
        string? language,
        [FromServices] WebAppLocalizer localizer)
        => Results.Ok(localizer.GetStrings(language));

    [HttpGet("languages")]
    public IResult GetLanguages()
        => Results.Ok(LanguageManager.Languages);
}
