using Microsoft.AspNetCore.Mvc;

using SecretSanta.TelegramApi.Extensions;
using SecretSanta.TelegramApi.Services.Interfaces;

namespace SecretSanta.TelegramApi.Controllers;

[Route("api/session")]
[ApiController]
public class SessionController(IUsersService usersService) : ControllerBase
{
    public sealed record LanguageRequest(string Language);

    [HttpPost()]
    public async Task<IResult> RegisterSession(CancellationToken cancellationToken)
    {
        var result = await usersService.RegisterSession(
            HttpContext.GetTelegramInitData().User,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpPut("language")]
    public async Task<IResult> UpdateLanguage(
        LanguageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await usersService.UpdateLanguage(
            HttpContext.GetTelegramInitData().User,
            request.Language,
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpGet("image")]
    public async Task<IResult> GetImage(
        [FromQuery] string? fileId,
        [FromServices] IImageService imageService,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(fileId) || fileId.Length > 512)
        {
            return Results.BadRequest(new { error = "A valid Telegram file ID is required." });
        }

        var image = await imageService.DownloadAsync(fileId, cancellationToken);
        return image is null
            ? Results.NotFound(new { error = "Image not found." })
            : Results.File(image.Stream, image.ContentType);
    }
}
