using System.Text.Json;
using System.Text.Json.Serialization;

namespace CampCheck;

// Reports are global to this installation. Chat is keyed by immutable roster ID.
internal sealed class ChatLog(string root)
{
    internal string Root => root;
    internal string Reports => Path.Combine(root, "mob-reports.jsonl");
    internal string CharacterFile(string id) => Path.Combine(root,"characters",id+".log");
    private static readonly JsonSerializerOptions Options = new()
    {
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        Converters = { new JsonStringEnumConverter() }
    };

    internal void Append(string id, string text)
    {
        Directory.CreateDirectory(Path.Combine(root,"characters"));
        File.AppendAllText(CharacterFile(id),text.ReplaceLineEndings(" ") + Environment.NewLine);
    }

    internal void Report(object snapshot)
    {
        string record = JsonSerializer.Serialize(snapshot,Options);
        Directory.CreateDirectory(root);
        File.AppendAllText(Reports, record + Environment.NewLine);
    }

    internal string? Archive()
    {
        if (!File.Exists(Reports)) return null;
        string folder = Path.Combine(root,"archive");
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder,$"mob-reports-{DateTime.UtcNow:yyyyMMdd-HHmmss-fffffff}-{Guid.NewGuid():N}.jsonl");
        File.Move(Reports,path);
        return path;
    }
}
