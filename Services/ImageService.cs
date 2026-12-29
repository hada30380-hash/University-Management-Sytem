namespace University_Management.Services;

// Saves uploaded photos in wwwroot/uploads/{folder}. Only the file name goes in the database.
public class ImageService(IWebHostEnvironment env)
{
    private static readonly string[] Allowed = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxBytes = 2 * 1024 * 1024;

    public string? Validate(IFormFile? file)
    {
        if (file is null) return null;
        if (!Allowed.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
            return "Only JPG, PNG or WEBP images are allowed.";
        return file.Length > MaxBytes ? "The image must be 2 MB or smaller." : null;
    }

    public async Task<string> SaveAsync(IFormFile file, string folder)
    {
        // At most 19 characters, so it fits students.image VARCHAR(22).
        var name = Guid.NewGuid().ToString("N")[..14] + Path.GetExtension(file.FileName).ToLowerInvariant();
        var directory = Path.Combine(env.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(directory);
        await using var stream = File.Create(Path.Combine(directory, name));
        await file.CopyToAsync(stream);
        return name;
    }

    public void Delete(string? name, string folder)
    {
        if (string.IsNullOrEmpty(name)) return;
        var path = Path.Combine(env.WebRootPath, "uploads", folder, Path.GetFileName(name));
        if (File.Exists(path)) File.Delete(path);
    }
}
