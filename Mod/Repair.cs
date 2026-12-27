using System.Security.Cryptography;
using System.Text;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace Suantou.QuestTextFix;

internal readonly record struct Report(int Quests, int Chinese, int English, int Fallback, int Existing, int Skipped)
{
    public int Fields => Chinese + English;
}

internal static class Repair
{
    private static bool Matches(string? source, string expected) =>
        !string.IsNullOrWhiteSpace(source) &&
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(source))) == expected;

    // A language map shared with another locale must never be changed in place.
    private static Dictionary<string, string>? Language(Quest q, string name)
    {
        var locales = q.Localization;
        if (locales == null || !locales.TryGetValue(name, out var target) || target == null)
            return null;
        foreach (var (other, table) in locales)
            if (other != name && ReferenceEquals(table, target)) return null;
        return target;
    }

    private static bool Missing(Dictionary<string, string> table, string key) =>
        !table.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value);

    private static IEnumerable<string?> FallbackKeys(Quest quest)
    {
        yield return quest.Name;
        yield return quest.Description;
        if (quest.Conditions?.AvailableForFinish is not { } goals) yield break;
        foreach (var goal in goals)
            if (goal != null) yield return goal.Id.ToString();
    }

    internal static Report Apply(IEnumerable<Quest> quests, Settings settings)
    {
        if (!settings.Enabled) return default;
        int chinese = 0, english = 0, fallback = 0, existing = 0, skipped = 0;
        var repaired = new HashSet<string>(StringComparer.Ordinal);
        var byId = new Dictionary<string, Quest?>(StringComparer.OrdinalIgnoreCase);
        foreach (var quest in quests)
        {
            if (quest == null) continue;
            string id = quest.Id.ToString();
            if (!byId.TryAdd(id, quest)) byId[id] = null; // Ambiguous quest IDs are not safe to patch.
        }

        if (settings.RepairMissingRussianQuestText)
        {
            foreach (var row in Catalog.Rows)
            {
                if (!byId.TryGetValue(row.QuestId, out var quest) || quest?.Localization == null ||
                    !quest.Localization.TryGetValue("ru", out var ru) || ru == null ||
                    !ru.TryGetValue(row.Key, out var source) || !Matches(source, row.SourceHash))
                {
                    skipped += 2;
                    continue;
                }
                Fill("ch", row.Chinese, ref chinese);
                Fill("en", row.English, ref english);

                void Fill(string language, string text, ref int count)
                {
                    var target = Language(quest, language);
                    if (target == null) { skipped++; return; }
                    if (!Missing(target, row.Key)) { existing++; return; }
                    target[row.Key] = text;
                    repaired.Add(row.QuestId);
                    count++;
                }
            }
        }

        // Same optional scope as SpecialServer. Never copy trader messages or arbitrary locale keys.
        if (settings.FillMissingChineseFromEnglish)
        {
            foreach (var quest in byId.Values)
            {
                if (quest == null || Language(quest, "ch") is not { } ch ||
                    quest.Localization?.GetValueOrDefault("en") is not { } en) continue;
                foreach (var key in FallbackKeys(quest))
                {
                    if (string.IsNullOrWhiteSpace(key) || !Missing(ch, key) ||
                        !en.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value)) continue;
                    ch[key] = value;
                    fallback++;
                }
            }
        }
        return new Report(repaired.Count, chinese, english, fallback, existing, skipped);
    }
}
