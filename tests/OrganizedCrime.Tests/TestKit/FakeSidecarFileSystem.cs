using OrganizedCrime.Core.Persistence;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: in-memory sidecar IO with the original stage failures and call evidence.
internal sealed class FakeSidecarFileSystem : ISidecarFileSystem
{
    private readonly Dictionary<string, string> _files = new(StringComparer.OrdinalIgnoreCase);

    public bool ThrowOnExists { get; set; }
    public bool ThrowOnRead { get; set; }
    public bool ThrowOnReadFiltered { get; set; }
    public bool ThrowOnDelete { get; set; }
    public bool ThrowOnDeleteFiltered { get; set; }
    public bool FailTempPathFiltered { get; set; }
    public bool FailWriteFiltered { get; set; }
    public SidecarIoStage? FailStage { get; set; }
    public int ReadCalls { get; set; }
    public int WriteCalls { get; set; }
    public int DeleteCalls { get; set; }
    public List<string> CallLog { get; } = new();

    public void Seed(string path, string contents) => _files[path] = contents;
    public string? Seeded(string path) => _files.TryGetValue(path, out var contents) ? contents : null;

    public bool FileExists(string path)
    {
        if (ThrowOnExists) throw new ArgumentException("exists boom");
        return _files.ContainsKey(path);
    }

    public string ReadAllText(string path)
    {
        ReadCalls++;
        if (ThrowOnRead) throw new ArgumentException("read boom");
        if (ThrowOnReadFiltered) throw new IOException("filtered read boom");
        return _files[path];
    }

    public void CreateDirectory(string path)
    {
        CallLog.Add("create-directory");
        if (FailStage == SidecarIoStage.CreateDirectory) throw new ArgumentException("create-directory boom");
    }

    public string CreateTemporaryPath(string directory, string targetPath)
    {
        CallLog.Add("create-temp");
        if (FailTempPathFiltered) throw new IOException("filtered temp boom");
        if (FailStage == SidecarIoStage.CreateTemporaryPath) throw new ArgumentException("temp boom");
        return targetPath + ".tmp";
    }

    public void WriteAllTextAndFlush(string path, string contents)
    {
        WriteCalls++;
        CallLog.Add("write");
        if (FailWriteFiltered) throw new IOException("filtered write boom");
        if (FailStage == SidecarIoStage.WriteTemporary) throw new ArgumentException("write boom");
        _files[path] = contents;
    }

    public void ReplaceAtomically(string temporaryPath, string targetPath)
    {
        CallLog.Add("replace");
        if (FailStage == SidecarIoStage.ReplaceAtomically) throw new ArgumentException("replace boom");
        _files[targetPath] = _files[temporaryPath];
        _files.Remove(temporaryPath);
    }

    public void DeleteFile(string path)
    {
        DeleteCalls++;
        CallLog.Add("delete");
        if (ThrowOnDelete) throw new ArgumentException("delete boom");
        if (ThrowOnDeleteFiltered) throw new IOException("filtered delete boom");
        _files.Remove(path);
    }
}
