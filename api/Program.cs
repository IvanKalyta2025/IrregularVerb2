using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

// ── Verb data ─────────────────────────────────────────────────────────────────

static List<Verb> GetAllVerbs() => new()
{
    new("be","was/were","been"),new("begin","began","begun"),
    new("break","broke","broken"),new("bring","brought","brought"),
    new("buy","bought","bought"),new("build","built","built"),
    new("choose","chose","chosen"),new("come","came","come"),
    new("cost","cost","cost"),new("cut","cut","cut"),
    new("do","did","done"),new("draw","drew","drawn"),
    new("drive","drove","driven"),new("eat","ate","eaten"),
    new("feel","felt","felt"),new("find","found","found"),
    new("get","got","got"),new("give","gave","given"),
    new("go","went","gone"),new("have","had","had"),
    new("hear","heard","heard"),new("hold","held","held"),
    new("keep","kept","kept"),new("know","knew","known"),
    new("leave","left","left"),new("lead","led","led"),
    new("let","let","let"),new("lie","lay","lain"),
    new("lose","lost","lost"),new("make","made","made"),
    new("mean","meant","meant"),new("meet","met","met"),
    new("pay","paid","paid"),new("put","put","put"),
    new("run","ran","run"),new("say","said","said"),
    new("see","saw","seen"),new("sell","sold","sold"),
    new("send","sent","sent"),new("set","set","set"),
    new("sit","sat","sat"),new("speak","spoke","spoken"),
    new("spend","spent","spent"),new("stand","stood","stood"),
    new("take","took","taken"),new("teach","taught","taught"),
    new("tell","told","told"),new("think","thought","thought"),
    new("understand","understood","understood"),new("wear","wore","worn"),
    new("win","won","won"),new("write","wrote","written"),
};

// ── Persistence ────────────────────────────────────────────────────────────────

const string ProgressFile = "progress.json";
const string GlobalFile = "global.json";
var jOpts = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };

Dictionary<string, VerbProgress> LoadProgress()
{
    if (!File.Exists(ProgressFile)) return new();
    try { return JsonSerializer.Deserialize<Dictionary<string, VerbProgress>>(File.ReadAllText(ProgressFile), jOpts) ?? new(); }
    catch { return new(); }
}
void SaveProgress(Dictionary<string, VerbProgress> p) =>
    File.WriteAllText(ProgressFile, JsonSerializer.Serialize(p, jOpts));

GlobalStats LoadGlobal()
{
    if (!File.Exists(GlobalFile)) return new();
    try { return JsonSerializer.Deserialize<GlobalStats>(File.ReadAllText(GlobalFile), jOpts) ?? new(); }
    catch { return new(); }
}
void SaveGlobal(GlobalStats g) =>
    File.WriteAllText(GlobalFile, JsonSerializer.Serialize(g, jOpts));

VerbProgress GetOrCreate(Dictionary<string, VerbProgress> progress, string verb)
{
    if (!progress.TryGetValue(verb, out var vp)) { vp = new(); progress[verb] = vp; }
    return vp;
}

// ── XP & Levels ───────────────────────────────────────────────────────────────

static int CalcXP(bool correct, int hints, int streak)
{
    if (!correct) return 0;
    int baseXP = hints == 0 ? 10 : hints == 1 ? 6 : hints == 2 ? 3 : 1;
    int bonus = streak >= 10 ? 5 : streak >= 5 ? 3 : streak >= 3 ? 1 : 0;
    return baseXP + bonus;
}
static int XPForLevel(int level) => level * 100;
static int LevelFromXP(int xp)
{
    int lvl = 1, used = 0;
    while (used + XPForLevel(lvl) <= xp) { used += XPForLevel(lvl); lvl++; }
    return lvl;
}
static int XPIntoCurrentLevel(int xp)
{
    int lvl = 1, used = 0;
    while (used + XPForLevel(lvl) <= xp) { used += XPForLevel(lvl); lvl++; }
    return xp - used;
}

// ── Achievements ──────────────────────────────────────────────────────────────

var AllAch = new Dictionary<string, AchievementDef>()
{
    ["first_step"] = new("first_step", "🎯 First Step", "First correct answer!"),
    ["on_fire"] = new("on_fire", "🔥 On Fire", "5 correct in a row"),
    ["unstoppable"] = new("unstoppable", "⚡ Unstoppable", "10 correct in a row"),
    ["scholar"] = new("scholar", "📚 Scholar", "25 correct answers total"),
    ["veteran"] = new("veteran", "🏅 Veteran", "50 correct answers total"),
    ["centurion"] = new("centurion", "💯 Centurion", "100 correct answers total"),
    ["no_hints_5"] = new("no_hints_5", "🧠 Sharp Mind", "5 correct in a row, no hints"),
    ["no_hints_10"] = new("no_hints_10", "✨ Pure Genius", "10 correct without any hints"),
    ["master_5"] = new("master_5", "⭐ Rising Star", "5 verbs mastered"),
    ["master_20"] = new("master_20", "🌟 Word Master", "20 verbs mastered"),
    ["master_all"] = new("master_all", "👑 Champion", "All 52 verbs mastered!"),
    ["level_5"] = new("level_5", "🎮 Level 5", "Reached level 5"),
    ["level_10"] = new("level_10", "🚀 Level 10", "Reached level 10"),
};

List<string> CheckAchievements(GlobalStats g, Dictionary<string, VerbProgress> progress)
{
    var unlocked = new List<string>();
    int totalCorrect = progress.Values.Sum(v => v.Correct);
    int mastered = progress.Values.Count(v => v.Streak >= 3);
    int level = LevelFromXP(g.TotalXP);

    void Try(string id, bool cond)
    {
        if (cond && !g.UnlockedAchievements.Contains(id))
        { g.UnlockedAchievements.Add(id); unlocked.Add(id); }
    }

    Try("first_step", totalCorrect >= 1);
    Try("on_fire", g.MaxStreak >= 5);
    Try("unstoppable", g.MaxStreak >= 10);
    Try("scholar", totalCorrect >= 25);
    Try("veteran", totalCorrect >= 50);
    Try("centurion", totalCorrect >= 100);
    Try("no_hints_5", g.NoHintStreak >= 5);
    Try("no_hints_10", g.NoHintStreak >= 10);
    Try("master_5", mastered >= 5);
    Try("master_20", mastered >= 20);
    Try("master_all", mastered >= 52);
    Try("level_5", level >= 5);
    Try("level_10", level >= 10);

    return unlocked;
}

// ── Weighted random ───────────────────────────────────────────────────────────

Verb PickNextVerb(List<Verb> verbs, Dictionary<string, VerbProgress> progress, string? last)
{
    var rng = new Random();
    var candidates = verbs.Where(v => v.Base != last).ToList();
    if (candidates.Count == 0) candidates = verbs;

    var weights = candidates.Select(v =>
    {
        var p = progress.TryGetValue(v.Base, out var vp) ? vp : new VerbProgress();
        return p.TotalAttempts == 0 ? 12 : 1 + p.Errors * 3 + (p.Streak == 0 ? 2 : 0);
    }).ToList();

    int total = weights.Sum(), roll = rng.Next(total), cum = 0;
    for (int i = 0; i < candidates.Count; i++) { cum += weights[i]; if (roll < cum) return candidates[i]; }
    return candidates.Last();
}

// ── API ───────────────────────────────────────────────────────────────────────

app.MapGet("/api/verbs", () => Results.Ok(GetAllVerbs()));

app.MapGet("/api/next", (string? last) =>
{
    var verbs = GetAllVerbs();
    var progress = LoadProgress();
    var verb = PickNextVerb(verbs, progress, last);
    var vp = GetOrCreate(progress, verb.Base);
    bool isNew = vp.TotalAttempts == 0;
    return Results.Ok(new
    {
        verb = verb.Base,
        pastSimple = verb.PastSimple,
        pastParticiple = verb.PastParticiple,
        isNew,
        errors = vp.Errors,
        correct = vp.Correct,
        streak = vp.Streak,
    });
});

app.MapPost("/api/submit", async (HttpRequest req) =>
{
    var body = await JsonSerializer.DeserializeAsync<SubmitRequest>(req.Body, jOpts);
    if (body?.Verb is null) return Results.BadRequest("Invalid body");

    var verbs = GetAllVerbs();
    var verbData = verbs.FirstOrDefault(v => v.Base == body.Verb);
    if (verbData is null) return Results.NotFound("Unknown verb");

    var progress = LoadProgress();
    var global = LoadGlobal();
    var vp = GetOrCreate(progress, body.Verb);

    bool ps = CheckAnswer(body.PastSimple, verbData.PastSimple);
    bool pp = CheckAnswer(body.PastParticiple, verbData.PastParticiple);
    bool ok = ps && pp;
    int hints = body.HintsUsed ?? 0;

    vp.TotalAttempts++;
    if (ok) { vp.Correct++; vp.Streak++; }
    else { vp.Errors++; vp.Streak = 0; }

    int xpGained = CalcXP(ok, hints, vp.Streak);
    global.TotalXP += xpGained;

    if (ok)
    {
        global.CurrentStreak++;
        if (global.CurrentStreak > global.MaxStreak) global.MaxStreak = global.CurrentStreak;
        if (hints == 0) global.NoHintStreak++;
        else global.NoHintStreak = 0;
    }
    else { global.CurrentStreak = 0; global.NoHintStreak = 0; }

    var newIds = CheckAchievements(global, progress);
    var newAchs = newIds.Where(AllAch.ContainsKey).Select(id => AllAch[id]).ToList();

    int level = LevelFromXP(global.TotalXP);
    int xpInLvl = XPIntoCurrentLevel(global.TotalXP);
    int xpForLvl = XPForLevel(level);

    SaveProgress(progress);
    SaveGlobal(global);

    return Results.Ok(new
    {
        correct = ok,
        pastSimpleOk = ps,
        pastParticipleOk = pp,
        correctPastSimple = verbData.PastSimple,
        correctParticiple = verbData.PastParticiple,
        streak = vp.Streak,
        errors = vp.Errors,
        xpGained,
        totalXP = global.TotalXP,
        level,
        xpInLevel = xpInLvl,
        xpForLevel = xpForLvl,
        currentStreak = global.CurrentStreak,
        newAchievements = newAchs,
    });
});

app.MapGet("/api/stats", () =>
{
    var verbs = GetAllVerbs();
    var progress = LoadProgress();
    var global = LoadGlobal();
    int mastered = progress.Values.Count(v => v.Streak >= 3);
    int totalCorrect = progress.Values.Sum(v => v.Correct);
    int totalErrors = progress.Values.Sum(v => v.Errors);
    int level = LevelFromXP(global.TotalXP);
    int xpInLvl = XPIntoCurrentLevel(global.TotalXP);
    int xpForLvl = XPForLevel(level);

    var worstVerbs = progress.Where(kv => kv.Value.Errors > 0)
        .OrderByDescending(kv => kv.Value.Errors).Take(10)
        .Select(kv =>
        {
            var vd = verbs.First(v => v.Base == kv.Key);
            return new
            {
                verb = kv.Key,
                pastSimple = vd.PastSimple,
                pastParticiple = vd.PastParticiple,
                errors = kv.Value.Errors,
                correct = kv.Value.Correct,
                streak = kv.Value.Streak
            };
        }).ToList();

    var allVerbStats = verbs.Select(v =>
    {
        progress.TryGetValue(v.Base, out var vp);
        return new
        {
            verb = v.Base,
            pastSimple = v.PastSimple,
            pastParticiple = v.PastParticiple,
            correct = vp?.Correct ?? 0,
            errors = vp?.Errors ?? 0,
            streak = vp?.Streak ?? 0,
            attempts = vp?.TotalAttempts ?? 0
        };
    }).ToList();

    var allAchievements = AllAch.Values.Select(a => new
    {
        a.Id,
        a.Name,
        a.Description,
        unlocked = global.UnlockedAchievements.Contains(a.Id)
    }).ToList();

    return Results.Ok(new
    {
        total = verbs.Count,
        seen = progress.Count,
        mastered,
        totalCorrect,
        totalErrors,
        accuracy = totalCorrect + totalErrors == 0 ? 0 :
                   (int)Math.Round(totalCorrect * 100.0 / (totalCorrect + totalErrors)),
        totalXP = global.TotalXP,
        level,
        xpInLevel = xpInLvl,
        xpForLevel = xpForLvl,
        currentStreak = global.CurrentStreak,
        maxStreak = global.MaxStreak,
        worstVerbs,
        allVerbStats,
        allAchievements,
    });
});

app.MapPost("/api/reset", () =>
{
    if (File.Exists(ProgressFile)) File.Delete(ProgressFile);
    if (File.Exists(GlobalFile)) File.Delete(GlobalFile);
    return Results.Ok(new { message = "Reset." });
});

app.Run("http://localhost:5000");

// ── Helpers ───────────────────────────────────────────────────────────────────

static bool CheckAnswer(string? input, string correct)
{
    if (string.IsNullOrWhiteSpace(input)) return false;
    return correct.ToLowerInvariant()
        .Split('/', StringSplitOptions.RemoveEmptyEntries)
        .Select(s => s.Trim())
        .Any(a => a == input.Trim().ToLowerInvariant());
}

// ── Models ────────────────────────────────────────────────────────────────────

record Verb(string Base, string PastSimple, string PastParticiple);
record SubmitRequest(string? Verb, string? PastSimple, string? PastParticiple, int? HintsUsed);
record AchievementDef(string Id, string Name, string Description);

class VerbProgress
{
    public int TotalAttempts { get; set; }
    public int Correct { get; set; }
    public int Errors { get; set; }
    public int Streak { get; set; }
}

class GlobalStats
{
    public int TotalXP { get; set; }
    public int CurrentStreak { get; set; }
    public int MaxStreak { get; set; }
    public int NoHintStreak { get; set; }
    public List<string> UnlockedAchievements { get; set; } = new();
}
