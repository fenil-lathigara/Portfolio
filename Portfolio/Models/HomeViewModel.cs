namespace Portfolio.Models;

public sealed class HomeViewModel
{
    public const string ResumeRelativePath = "files/Fenil-Lathigara-Resume.pdf";

    public static readonly string[] PhotoRelativePaths =
    [
        "images/fenil-lathigara.jpg",
        "images/fenil-lathigara.jpeg",
        "images/fenil-lathigara.png",
        "images/fenil-lathigara.webp"
    ];

    public string? PhotoUrl { get; init; }

    public string? ResumeUrl { get; init; }

    public string Email { get; init; } = "fenil.lathigara01@gmail.com";

    public string PhoneDisplay { get; init; } = "+91-7984806745";

    public string PhoneTel { get; init; } = "+917984806745";

    public string LinkedInUrl { get; init; } = "https://www.linkedin.com/in/fenil-lathigara/";

    public string GitHubUrl { get; init; } = "https://github.com/fenil-lathigara";

    public static HomeViewModel Create(string webRootPath)
    {
        string? photoUrl = null;
        foreach (var relativePath in PhotoRelativePaths)
        {
            if (File.Exists(ToPhysicalPath(webRootPath, relativePath)))
            {
                photoUrl = "/" + relativePath;
                break;
            }
        }

        var resumeUrl = File.Exists(ToPhysicalPath(webRootPath, ResumeRelativePath))
            ? "/" + ResumeRelativePath
            : null;

        return new HomeViewModel
        {
            PhotoUrl = photoUrl,
            ResumeUrl = resumeUrl
        };
    }

    private static string ToPhysicalPath(string webRootPath, string relativePath)
    {
        var parts = relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return Path.Combine([webRootPath, .. parts]);
    }
}
