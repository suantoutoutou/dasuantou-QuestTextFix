using System.Text.Json;
using System.Text.Json.Serialization;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace Suantou.QuestTextFix;

public record Metadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.suantou.questtextfix";
    public string Name { get; init; } = "SuantouQuestTextFix";
    public string Author { get; init; } = "suantoutoutou";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.0.1");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; }
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "Suantou.QuestTextFix License 1.0";
}

internal sealed record Settings(bool Enabled, bool RepairMissingRussianQuestText, bool FillMissingChineseFromEnglish)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        RespectRequiredConstructorParameters = true,
        AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };
    internal static Settings Parse(string text) => JsonSerializer.Deserialize<Settings>(text, Options)
        ?? throw new InvalidDataException("Empty config.json.");
}

// Run after SpecialServer (+1) and ArenaQuestConverter (+2). Nonblank text always wins.
[Injectable(TypePriority = OnLoadOrder.PostLoad + 3)]
public sealed class Server(ISptLogger<Server> log, TemplateTable templates) : IOnLoad
{
    private const string Prefix = "[Suantou.QuestTextFix] ";

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var directory = Path.GetDirectoryName(typeof(Server).Assembly.Location)
                ?? throw new InvalidDataException("Missing mod directory.");
            var options = Settings.Parse(File.ReadAllText(Path.Combine(directory, "config.json")));
            if (!options.Enabled)
            {
                log.Info(Prefix + "Disabled.");
                return Task.CompletedTask;
            }
            var r = Repair.Apply(templates.Quests.Values, options);
            log.Success(Prefix + $"Active. Repaired {r.Quests} quests, {r.Fields} fields (ch={r.Chinese}, en={r.English}). " +
                $"English fallback={r.Fallback}. Existing={r.Existing}, skipped={r.Skipped}.");
            if (r.Skipped > 0)
                log.Warning(Prefix + "Skipped missing quests, changed source text or unavailable language tables.");
            if (options.RepairMissingRussianQuestText && r.Existing == Catalog.Rows.Length * 2)
                log.Info(Prefix + "All target fields already have text. Check SpecialServer or other locale mods.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            log.Warning(Prefix + "Not activated. Check config.json. " + ex.Message);
        }
        return Task.CompletedTask;
    }
}
