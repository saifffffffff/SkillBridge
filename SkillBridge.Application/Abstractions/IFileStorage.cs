namespace SkillBridge.Application.Abstractions;

public interface IFileStorage
{
    /// <summary>Saves the file under a new unique name and returns that name.</summary>
    Task<string> SaveAsync(Stream file, string extension);

    /// <summary>Returns null when the file does not exist.</summary>
    Stream? Open(string storedName);
}
