using System.Text.Json;
using System.Text.Json.Nodes;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Utils.Json;
using Suantou.QuestTextFix;

// Guard against accidentally requiring only the original patch release.
var releaseMetadata = new Suantou.QuestTextFix.Metadata();
foreach (var target in new[] { "5.0.0", "5.0.1" })
    if (!releaseMetadata.SptVersion.IsSatisfied(new SemanticVersioning.Version(target), true))
        throw new InvalidDataException($"Expected SPT {target} to be supported");
foreach (var target in new[] { "4.1.7", "5.1.0" })
    if (releaseMetadata.SptVersion.IsSatisfied(new SemanticVersioning.Version(target), true))
        throw new InvalidDataException($"Unexpected SPT {target} compatibility");


int checks = 0;
void Check(bool result, string label)
{
    if (!result) throw new InvalidDataException(label);
    checks++;
}
if (args.Length != 2) throw new ArgumentException("Pass quests.json and the default config.json");
var codec = new JsonUtil([new SptJsonConverterRegistrator()]);
var db = codec.DeserializeFromFile<Dictionary<string,Quest>>(args[0])!;
var cfg = Settings.Parse(File.ReadAllText(args[1]));
var entries = Catalog.Rows.ToArray();
var module = typeof(Metadata).Assembly;
Check(cfg == new Settings(true,true,true), "defaults");
Check(!module.GetReferencedAssemblies().Any(a => a.Name!.Contains("Fika") ||
    a.Name.Contains("ArenaQuestConverter") || a.Name.Contains("SpecialServer")), "unexpected dependency");
Check(entries.Length == 17 && entries.Select(r => (r.QuestId, r.Key)).Distinct().Count()==17, "catalog keys");
Check(entries.GroupBy(r=>r.QuestId).Select(g=>g.Count()).Order().SequenceEqual(new[]{1,4,4,4,4}), "quest scope");
var before = db.ToDictionary(x=>x.Key,x=>codec.Serialize(x.Value,false)!);
Check(Repair.Apply(db.Values,cfg with {Enabled=false})==default, "disabled");
Check(db.All(kv=>before[kv.Key]==codec.Serialize(kv.Value,false)), "disabled mutated database");
var actual=Repair.Apply(db.Values,cfg);
Check(actual==new Report(5,17,17,1,0,0), $"unexpected stock SPT 5.0.x counts {actual}");
const string sideHustle = "6ac4c42976842fabb501d5b8";
int touched=0;
foreach (var (id,quest) in db)
{
    // Construct the expected serialized quest without changing a single non-localization field.
    var orig=before[id];
    var target=entries.Where(x=>x.QuestId==id).ToArray();
    var after=codec.Serialize(quest,false)!;
    if (target.Length==0 && id!=sideHustle)
    {
        Check(orig==after,"unexpected mutation outside patch scope: "+id);
        continue;
    }
    var expected=JsonNode.Parse(orig)!;
    var locales=expected["localization"]!;
    foreach (var row in target)
    {
        Check(!string.IsNullOrWhiteSpace(row.Chinese) && !string.IsNullOrWhiteSpace(row.English),"missing text");
        foreach (var lang in new[]{"ch","en"})
        {
            Check(string.IsNullOrWhiteSpace(locales[lang]![row.Key]?.GetValue<string>()),"nonblank stock field");
            locales[lang]![row.Key]=lang=="ch"?row.Chinese:row.English;
        }
    }
    if (id==sideHustle)
    {
        var key=id+" description";
        locales["ch"]![key]=locales["en"]![key]!.GetValue<string>();
    }
    Check(JsonNode.DeepEquals(expected,JsonNode.Parse(after)),"unexpected data change: "+id);
    touched++;
}
Check(touched==6, "affected quests");
var snapshot=db.ToDictionary(x=>x.Key,x=>codec.Serialize(x.Value,false)!);
Check(Repair.Apply(db.Values,cfg)==new Report(0,0,0,0,34,0),"second pass");
Check(db.All(kv=>snapshot[kv.Key]==codec.Serialize(kv.Value,false)), "not idempotent");

var row1=entries[0];
Quest Fresh(string? id=null)=>codec.Deserialize<Quest>(before[id??row1.QuestId])!;
var only=cfg with {FillMissingChineseFromEnglish=false};
var fallback=cfg with {RepairMissingRussianQuestText=false};
var q=Fresh();
q.Localization!["ch"][row1.Key]="本地已有的译名";
q.Localization["en"][row1.Key]="Existing title";
Check(Repair.Apply([q],only).Fields==6 && q.Localization["ch"][row1.Key]=="本地已有的译名" &&
    q.Localization["en"][row1.Key]=="Existing title","custom translation overwritten");
q=Fresh();
q.Localization!["ru"][row1.Key]+=" changed";
Check(Repair.Apply([q],cfg).Fields==6 && string.IsNullOrEmpty(q.Localization["ch"][row1.Key]) &&
    string.IsNullOrEmpty(q.Localization["en"][row1.Key]),"mismatched source");
q=Fresh();
q.Localization!.Remove("ru");
Check(Repair.Apply([q],only).Skipped==34 && !q.Localization.ContainsKey("ru"),"missing Russian");
q=Fresh();
q.Localization!.Remove("en");
Check(Repair.Apply([q],only).Fields==4 && !q.Localization.ContainsKey("en"),"missing English");
q=Fresh();
q.Localization!.Remove("ch");
Check(Repair.Apply([q],cfg).Fields==4 && !q.Localization.ContainsKey("ch"),"missing Chinese");
q=Fresh();
q.Localization!["en"]=q.Localization["ch"];
Check(Repair.Apply([q],cfg).Fields==0,"shared language table");
q=Fresh();
q.Localization!["ch"][row1.Key]=" \t";
q.Localization["en"].Remove(row1.Key);
Check(Repair.Apply([q],only).Fields==8,"whitespace, absent key or fallback off");
q=Fresh();
Check(Repair.Apply([q,q],cfg).Fields==0,"duplicate quest ID");
q=Fresh();
foreach(var row in entries.Take(4)) q.Localization!["en"][row.Key]="sample";
Check(Repair.Apply([q],fallback).Fallback==3 &&
    string.IsNullOrWhiteSpace(q.Localization!["ch"][entries[2].Key]),"fallback copied a trader message");
Check(Repair.Apply([Fresh(sideHustle)],only).Fallback==0,"fallback disabled");
Check(Repair.Apply([Fresh()],fallback).Fields==0,"catalog disabled");
Check(Repair.Apply([],cfg).Skipped==34,"empty database");
foreach (var sample in new[]{"{", "{}", "null", "{\"Enabled\":false,\"Enabled\":true}",
    File.ReadAllText(args[1]).Replace("\"Enabled\"", "\"Unknown\""),
    File.ReadAllText(args[1]).Replace("true", "1")})
{
    bool rejected=false;
    try { Settings.Parse(sample); }
    catch (Exception ex) when (ex is JsonException or InvalidDataException) {rejected=true;}
    Check(rejected, "invalid configuration accepted");
}
Console.WriteLine($"PASS {checks} checks, {db.Count} quests. {actual}. {touched} changed, all other data preserved.");
