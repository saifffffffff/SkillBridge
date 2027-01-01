using Microsoft.Extensions.Hosting;
using SkillBridge.Application.Abstractions;

namespace SkillBridge.Infrastructure.Storage;

/// <summary>Keeps the uploaded files in the "Uploads" folder next to the API. They are not public: the API checks who downloads them.</summary>
public class LocalFileStorage(IHostEnvironment environment) : IFileStorage
{
    private readonly string _folder = Path.Combine(environment.ContentRootPath, "Uploads");

    public async Task<string> SaveAsync(Stream file, string extension)
    {
        Directory.CreateDirectory(_folder);

        var storedName = Guid.NewGuid() + extension;
        await using var target = File.Create(Path.Combine(_folder, storedName));
        await file.CopyToAsync(target);

        return storedName;
    }

    public Stream? Open(string storedName)
    {
        var path = Path.Combine(_folder, storedName);

        return File.Exists(path) ? File.OpenRead(path) : null;
    }
}
