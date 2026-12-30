using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using CampCheck.Panel;

// The control panel of the hosted server: a page that only this computer can open. docs/reference/control-panel.md
string Option(string name, string otherwise) => Array.IndexOf(args, "--" + name) is >= 0 and var i && i + 1 < args.Length ? args[i + 1] : otherwise;
string project = Option("project", Directory.GetCurrentDirectory());
int port = int.Parse(Option("port", "27990"));
bool quiet = args.Contains("--no-window");
if (args.Contains("--check")) return (await PageAsync("panel.html")).Length > 0 && (await PageAsync("HostPage.html")).Length > 0 ? 0 : 1;
// For checks: everything of a release that happens on this computer, into a new folder. Nothing goes to a server.
if (Option("try-build", "") is { Length: > 0 } trial)
{
    try
    {
        Directory.CreateDirectory(trial);
        var made = await new Builder(project, Option("godot", "")).BuildAsync(trial, new Shelf(project).Login, "", "beta-v0.0.0", Console.WriteLine, default);
        if (OperatingSystem.IsWindows()) await Builder.CopyAsync(made.Setup, default);
        Console.WriteLine($"Setup: {made.Setup}\nGame: {made.Game}\nServer: {made.Server}\nProtocol: {made.Protocol}");
        return 0;
    }
    catch (Problem problem) { Console.WriteLine("Failed: " + problem.Message); return 1; }
}
if (Option("after", "") is { Length: > 0 } before) Self.WaitFor(before);

var setup = WebApplication.CreateSlimBuilder(new WebApplicationOptions { Args = [] });
setup.Logging.ClearProviders();
setup.WebHost.ConfigureKestrel(k => { k.ListenLocalhost(port); k.Limits.MaxRequestBodySize = 64 * 1024; });
var app = setup.Build();

// Whoever opens the page needs this word, which only the window that the panel opens has. Other programs and sites on this computer do not.
string word = Option("word", Environment.GetEnvironmentVariable(Self.WordKey) ?? Convert.ToHexString(RandomNumberGenerator.GetBytes(24)));
Environment.SetEnvironmentVariable(Self.WordKey, null);
var self = new Self(project, Option("godot", ""), port, word, Option("own", "") is { Length: > 0 } own ? own : null);
if (await self.HandOverAsync(args)) return 0;
string site = $"http://localhost:{port}";
using var desk = new Desk(new Builder(project, Option("godot", "")), new Shelf(project));

app.Use(async (http, next) =>
{
    http.Response.Headers.CacheControl = "no-store";
    http.Response.Headers.XContentTypeOptions = "nosniff";
    http.Response.Headers["Referrer-Policy"] = "no-referrer";
    http.Response.Headers["Content-Security-Policy"] = "default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; connect-src 'self'; frame-src 'self'; frame-ancestors 'self'; form-action 'self'";
    if (http.Request.Host.Value != $"localhost:{port}") { http.Response.StatusCode = 403; return; }
    if (http.Request.Path == "/" && http.Request.Query["word"] == word)
    {
        http.Response.Cookies.Append("panel", word, new() { HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/" });
        http.Response.Redirect("/");
        return;
    }
    if (http.Request.Cookies["panel"] != word) { http.Response.StatusCode = 403; await http.Response.WriteAsync("Open the control panel with panel.cmd."); return; }
    if (http.Request.Method != "GET" && http.Request.Headers.Origin != site) { http.Response.StatusCode = 403; return; }
    try { await next(); }
    catch (Problem problem) when (!http.Response.HasStarted) { http.Response.StatusCode = 400; await http.Response.WriteAsync(problem.Message); }
    catch (OperationCanceledException) { }
});

static async Task<string> PageAsync(string name)
{
    using var stream = typeof(Desk).Assembly.GetManifestResourceStream(name)!;
    return await new StreamReader(stream).ReadToEndAsync();
}
static async Task<JsonNode?> BodyAsync(HttpContext http)
{
    try { return await JsonNode.ParseAsync(http.Request.Body); }
    catch (JsonException) { throw new Problem("That is not a request of the panel."); }
}
static async Task Json(HttpContext http, object? what)
{
    http.Response.ContentType = "application/json; charset=utf-8";
    await http.Response.WriteAsync(what is JsonNode node ? node.ToJsonString() : JsonSerializer.Serialize(what, JsonSerializerOptions.Web));
}

// The server that the page showed when somebody pressed something.
static string Shown(HttpContext http) => http.Request.Headers["X-Server"].ToString();

app.MapGet("/", async http => { http.Response.ContentType = "text/html; charset=utf-8"; await http.Response.WriteAsync(await PageAsync("panel.html")); });
app.MapGet("/api/state", async http => {
    self.Look();
    var state = desk.State(long.TryParse(http.Request.Query["after"], out long after) ? after : 0);
    state["self"] = self.State();
    await Json(http, state);
});
app.MapPost("/api/self", async http =>
{
    if (desk.IsBuilding) throw new Problem("A release is being made. Wait for it, or call it off.");
    self.Update(() => app.StopAsync());
    await Json(http, true);
});
app.MapPost("/api/do/{verb}", async (HttpContext http, string verb) => await Json(http, await desk.DoAsync(Shown(http), verb, await BodyAsync(http), http.RequestAborted)));
app.MapPost("/api/power", async http => { await desk.SwitchAsync(Shown(http), (await BodyAsync(http))?.GetValue<bool>() == true); await Json(http, true); });
app.MapPost("/api/key", async http => { var body = await BodyAsync(http); await desk.UseKeyAsync(body?["id"]?.GetValue<string>() ?? "", body?["secret"]?.GetValue<string>() ?? ""); await Json(http, true); });
app.MapPost("/api/login", async http => await Json(http, new { said = await desk.LoginAsync((await BodyAsync(http))?["line"]?.GetValue<string>() ?? "") }));
app.MapPost("/api/choose", async http => { desk.Choose((await BodyAsync(http))?.GetValue<string>() ?? ""); await Json(http, true); });
app.MapPost("/api/fleet", async http => { await desk.FleetAsync(await BodyAsync(http), http.RequestAborted); await Json(http, true); });
app.MapPost("/api/forget", async http => { desk.ForgetKey(); await Json(http, true); });
app.MapGet("/api/news", async http => await Json(http, await desk.NewsAsync(http.RequestAborted)));
app.MapPost("/api/release", async http => { if (self.Busy) throw new Problem("The panel is updating itself. Try again in a moment."); desk.MakeRelease(Shown(http), (await BodyAsync(http))?["number"]?.GetValue<string>() ?? ""); await Json(http, true); });
app.MapPost("/api/release/go", async http => { desk.GoOn(await BodyAsync(http)); await Json(http, true); });
app.MapPost("/api/release/send", async http => { desk.SendAgain(); await Json(http, true); });
app.MapPost("/api/release/show", async http => { desk.ShowSetup(); await Json(http, true); });
app.MapPost("/api/release/cancel", async http => { desk.CancelBuild(); await Json(http, true); });

// The server's own settings page, as it is there. Its requests go to the server, and come back without private tells.
app.MapGet("/host/{server}/", async http => { http.Response.ContentType = "text/html; charset=utf-8"; await http.Response.WriteAsync(await PageAsync("HostPage.html")); });
app.MapGet("/host/{server}/{**path}", async (HttpContext http, string server, string path) =>
{
    if (path == "state") { await Json(http, await desk.HostStateAsync(server, http.RequestAborted)); return; }
    var answer = await desk.DoAsync(server, "page", new JsonObject { ["path"] = "/" + path }, http.RequestAborted);
    http.Response.ContentType = "text/plain; charset=utf-8";
    await http.Response.WriteAsync(answer["text"]?.GetValue<string>() ?? "");
});
app.MapPost("/host/{server}/{**path}", async (HttpContext http, string server, string path) => await Json(http, await desk.HostAsync(server, "/" + path, await BodyAsync(http), http.RequestAborted)));

try { await app.StartAsync(); }
catch (IOException) { Console.WriteLine($"The control panel is open already, or another program uses port {port}. Close the other window first."); return 1; }
await self.ReadyAsync();
string address = $"{site}/?word={word}";
Console.WriteLine("The control panel is open. It closes by itself a little after its window does.");
if (quiet) Console.WriteLine(address);
else Open(address);
_ = Task.Run(async () =>
{
    while (!desk.IsLeft) await Task.Delay(1000);
    await app.StopAsync();
});
await app.WaitForShutdownAsync();
return 0;

static void Open(string address)
{
    // A window of its own, without the bars of a browser. Edge comes with Windows.
    foreach (string browser in new[] { "msedge", "chrome" })
        try { Process.Start(new ProcessStartInfo(browser, $"--app=\"{address}\"") { UseShellExecute = true }); return; }
        catch (System.ComponentModel.Win32Exception) { }
    try { Process.Start(new ProcessStartInfo(address) { UseShellExecute = true }); }
    catch (System.ComponentModel.Win32Exception) { Console.WriteLine("Open this address in a browser: " + address); }
}
