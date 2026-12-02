using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ImageGallery.Client.Controllers;

[AllowAnonymous]
public class HomeController(IWebHostEnvironment environment) : Controller
{
    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp", ".avif"
    };

    public IActionResult Index()
    {
        var images = environment.WebRootFileProvider.GetDirectoryContents("images")
            .Where(file => !file.IsDirectory && ImageExtensions.Contains(Path.GetExtension(file.Name)))
            .Select(file => file.Name)
            .ToArray();

        Random.Shared.Shuffle(images);
        return View(images);
    }
}
