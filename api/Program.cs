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
    new("be",         "was/were",   "been",        "She is a great teacher.",             "He was very tired yesterday.",          "They have been friends for years."),
    new("begin",      "began",      "begun",       "Let's begin the lesson.",             "She began to cry.",                     "The meeting has just begun."),
    new("break",      "broke",      "broken",      "Don't break the rules.",              "He broke his leg last winter.",         "Someone has broken the window."),
    new("bring",      "brought",    "brought",     "Please bring your passport.",         "She brought flowers to the party.",     "He has brought good news."),
    new("buy",        "bought",     "bought",      "I need to buy groceries.",            "They bought a new car last year.",      "She has bought a house."),
    new("build",      "built",      "built",       "We want to build a house.",           "They built the bridge in 1990.",        "He has built a successful company."),
    new("choose",     "chose",      "chosen",      "You can choose any color.",           "She chose the red dress.",             "He has chosen a difficult path."),
    new("come",       "came",       "come",        "Please come to the party.",           "She came home late last night.",       "The train has just come."),
    new("cost",       "cost",       "cost",        "How much does it cost?",              "The repairs cost a lot of money.",     "It has cost us everything."),
    new("cut",        "cut",        "cut",         "Please cut the bread.",               "She cut her finger while cooking.",    "He has cut the grass already."),
    new("do",         "did",        "done",        "I need to do my homework.",           "She did a great job yesterday.",       "He has done everything he can."),
    new("draw",       "drew",       "drawn",       "Can you draw a map?",                 "The artist drew a beautiful portrait.","She has drawn many sketches."),
    new("drive",      "drove",      "driven",      "I drive to work every day.",          "He drove all night to get there.",     "She has driven across the country."),
    new("eat",        "ate",        "eaten",       "We eat dinner at seven.",             "They ate pizza last Friday.",          "Have you eaten breakfast yet?"),
    new("feel",       "felt",       "felt",        "I feel much better today.",           "She felt nervous before the exam.",    "He has felt this way before."),
    new("find",       "found",      "found",       "I can't find my keys.",               "She found a wallet on the street.",    "They have found a solution."),
    new("get",        "got",        "got",         "I need to get some sleep.",           "He got a new job last month.",         "She has got everything ready."),
    new("give",       "gave",       "given",       "Give me a hand, please.",             "She gave him a birthday present.",     "He has given his best."),
    new("go",         "went",       "gone",        "I go to the gym every morning.",      "They went to Paris last summer.",      "She has gone to the store."),
    new("have",       "had",        "had",         "I have two cats.",                    "She had a headache yesterday.",        "He has had many adventures."),
    new("hear",       "heard",      "heard",       "Can you hear the music?",             "I heard a strange noise last night.",  "She has heard the news already."),
    new("hold",       "held",       "held",        "Hold the door open, please.",         "He held her hand tightly.",            "The event has been held twice."),
    new("keep",       "kept",       "kept",        "Keep the change.",                    "She kept all his letters.",            "He has kept his promise."),
    new("know",       "knew",       "known",       "Do you know the answer?",             "She knew the truth all along.",        "He has known her for years."),
    new("leave",      "left",       "left",        "I leave for work at eight.",          "They left the party early.",           "She has left the building."),
    new("lead",       "led",        "led",         "He likes to lead the team.",          "She led the project last year.",       "He has led many expeditions."),
    new("let",        "let",        "let",         "Let me help you.",                    "She let him borrow her car.",          "He has let the cat out."),
    new("lie",        "lay",        "lain",        "I need to lie down.",                 "The dog lay on the floor all day.",    "She has lain awake all night."),
    new("lose",       "lost",       "lost",        "Don't lose your ticket.",             "He lost his wallet on the train.",     "She has lost a lot of weight."),
    new("make",       "made",       "made",        "Can you make some tea?",              "She made a delicious cake.",           "He has made a huge mistake."),
    new("mean",       "meant",      "meant",       "What do you mean by that?",           "I meant to call you earlier.",         "She has meant every word."),
    new("meet",       "met",        "met",         "Let's meet for lunch.",               "They met at a coffee shop.",           "Have you met my sister?"),
    new("pay",        "paid",       "paid",        "I need to pay the bill.",             "She paid for dinner last time.",       "He has paid all his debts."),
    new("put",        "put",        "put",         "Put your phone away.",                "She put the baby to sleep.",           "He has put a lot of effort in."),
    new("run",        "ran",        "run",         "I run five kilometres every morning.","She ran a marathon last year.",        "He has run this route many times."),
    new("say",        "said",       "said",        "What did you say?",                   "She said she would be late.",          "He has said nothing about it."),
    new("see",        "saw",        "seen",        "I can see the mountains from here.",  "We saw a great film last night.",      "Have you seen my glasses?"),
    new("sell",       "sold",       "sold",        "They sell fresh bread here.",         "She sold her old car last week.",      "He has sold thousands of books."),
    new("send",       "sent",       "sent",        "Please send me the file.",            "She sent him a message this morning.", "He has sent the report already."),
    new("set",        "set",        "set",         "Set the alarm for six.",              "She set a new world record.",          "He has set high goals."),
    new("sit",        "sat",        "sat",         "Please sit down.",                    "They sat by the fire all evening.",    "She has sat there for hours."),
    new("speak",      "spoke",      "spoken",      "Do you speak any other languages?",   "He spoke at the conference.",          "She has spoken to the manager."),
    new("spend",      "spent",      "spent",       "I spend too much on coffee.",         "They spent the weekend at the beach.", "He has spent all his savings."),
    new("stand",      "stood",      "stood",       "Please stand up.",                    "We stood in line for an hour.",        "She has stood by him through everything."),
    new("take",       "took",       "taken",       "Take an umbrella just in case.",      "She took a taxi to the airport.",      "He has taken the wrong road."),
    new("teach",      "taught",     "taught",      "She loves to teach children.",        "He taught English for ten years.",     "She has taught hundreds of students."),
    new("tell",       "told",       "told",        "Tell me a story.",                    "She told him the truth.",              "He has told everyone the news."),
    new("think",      "thought",    "thought",     "I think you are right.",              "She thought about it all night.",      "He has thought of a great idea."),
    new("understand", "understood", "understood",  "Do you understand the question?",     "She understood the problem immediately.","He has finally understood the lesson."),
    new("wear",       "wore",       "worn",        "What should I wear tonight?",         "She wore a beautiful red dress.",      "He has worn that jacket every day."),
    new("win",        "won",        "won",         "We can win this game.",               "They won the championship last year.", "She has won three gold medals."),
    new("write",      "wrote",      "written",     "I write in my journal every night.",  "He wrote a letter to his parents.",   "She has written three novels."),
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
        exInf = verb.ExInf,
        exPast = verb.ExPast,
        exPerf = verb.ExPerf,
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

// POST /api/speak — ElevenLabs proxy (avoids browser CORS)
app.MapPost("/api/speak", async (HttpContext ctx) =>
{
    const string apiKey = "c5de07bdb7b23bec696759bf7f757741c1db9795394ad4b20d0ab56a6ac983ec";
    const string voiceId = "pBZVCk298iJlHAcHQwLr"; // George — British Male
    const string model = "eleven_v3";

    var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    SpeakRequest? body;
    try { body = await JsonSerializer.DeserializeAsync<SpeakRequest>(ctx.Request.Body, opts); }
    catch { ctx.Response.StatusCode = 400; await ctx.Response.WriteAsync("Bad JSON"); return; }

    if (string.IsNullOrWhiteSpace(body?.Text))
    { ctx.Response.StatusCode = 400; await ctx.Response.WriteAsync("No text"); return; }

    var clean = body.Text.Split('/')[0].Trim();
    Console.WriteLine($"[speak] '{clean}'");

    using var http = new HttpClient();
    http.DefaultRequestHeaders.Add("xi-api-key", apiKey);
    http.DefaultRequestHeaders.Add("Accept", "audio/mpeg");

    var payload = JsonSerializer.Serialize(new
    {
        text = clean,
        model_id = model,
        voice_settings = new { stability = 0.4, similarity_boost = 0.8, speed = 0.85 }
    });

    HttpResponseMessage elResp;
    try
    {
        elResp = await http.PostAsync(
            $"https://api.elevenlabs.io/v1/text-to-speech/{voiceId}",
            new StringContent(payload, System.Text.Encoding.UTF8, "application/json"));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[speak] error: {ex.Message}");
        ctx.Response.StatusCode = 502;
        await ctx.Response.WriteAsync("Network error");
        return;
    }

    if (!elResp.IsSuccessStatusCode)
    {
        var err = await elResp.Content.ReadAsStringAsync();
        Console.WriteLine($"[speak] ElevenLabs {elResp.StatusCode}: {err}");
        ctx.Response.StatusCode = 502;
        await ctx.Response.WriteAsync($"ElevenLabs {elResp.StatusCode}");
        return;
    }

    var audio = await elResp.Content.ReadAsByteArrayAsync();
    Console.WriteLine($"[speak] OK {audio.Length} bytes");
    ctx.Response.ContentType = "audio/mpeg";
    ctx.Response.ContentLength = audio.Length;
    await ctx.Response.Body.WriteAsync(audio);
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

record Verb(string Base, string PastSimple, string PastParticiple, string ExInf, string ExPast, string ExPerf);
record SubmitRequest(string? Verb, string? PastSimple, string? PastParticiple, int? HintsUsed);
record SpeakRequest(string? Text);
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
