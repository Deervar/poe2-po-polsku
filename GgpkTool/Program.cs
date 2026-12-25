// Content.ggpk side of the Polish patch (standalone client).
//   extract   <ggpk> <outDir>   read-only: copy the index and the bundles the build needs
//   status    <ggpk> [pkg]      read-only
//   selftest  <ggpk> <pkg>      install + uninstall on an in-memory overlay; the file is opened read-only
//   install   <ggpk> <pkg>      writes the game archive
//   uninstall <ggpk> <pkg>      restores the original index
using System.Security.Cryptography;
using System.Text.Json;
using LibGGPK3;
using LibGGPK3.Records;
using Index = LibBundle3.Index;

const string DataName = "LibGGPK3/0.bundle.bin";
Console.OutputEncoding = System.Text.Encoding.UTF8;
if (args.Length is 2 or 3 && args[0] is "auto-install" or "auto-uninstall" or "auto-status") return Auto(args[0][5..], args[1], args.Length > 2 ? args[2] : null);
if (args.Length < 2) { Console.Error.WriteLine("extract|status|selftest|install|uninstall <Content.ggpk> <dir>"); return 1; }
try {
    switch (args[0]) {
        case "extract": Extract(args[1], args[2]); break;
        case "status": Status(args[1], args.Length > 2 ? args[2] : null); break;
        case "selftest": SelfTest(args[1], args[2]); break;
        case "install": Guard(); using (var g = new GGPK(args[1])) Install(g, args[2]); break;
        case "uninstall": Guard(); using (var g = new GGPK(args[1])) Uninstall(g, args[2]); break;
        default: throw new Exception("Nieznane polecenie: " + args[0]);
    }
    return 0;
} catch (Exception e) {
    Console.Error.WriteLine("BŁĄD: " + e.Message);
    if (Environment.GetEnvironmentVariable("GGPK_DEBUG") is not null) Console.Error.WriteLine(e);
    return 1;
}

// Used by the .bat files: find every PoE2 on this computer and act on the one the user means.
static int Auto(string cmd, string pkg, string? given) {
    try {
        var games = given is not null ? new List<string> { given.Trim('"') } : FindGames();
        if (games.Count == 0) throw new Exception("Nie znalazłem Path of Exile 2. Przeciągnij plik Content.ggpk (albo folder gry ze Steama) na ten plik .bat.");
        var game = games[0];
        if (games.Count > 1) {
            for (int i = 0; i < games.Count; i++) Console.WriteLine($"  {i + 1}. {games[i]}");
            Console.Write("Znalazłem kilka gier. Wpisz numer i naciśnij Enter: ");
            if (!int.TryParse(Console.ReadLine(), out var n) || n < 1 || n > games.Count) throw new Exception("Zły numer. Nic nie zmieniono.");
            game = games[n - 1];
        }
        Console.WriteLine("Gra: " + game);
        bool ggpk = game.EndsWith(".ggpk", StringComparison.OrdinalIgnoreCase);
        if (!ggpk && !File.Exists(Path.Combine(game, "Bundles2", "_.index.bin"))) {
            if (File.Exists(Path.Combine(game, "Content.ggpk"))) { game = Path.Combine(game, "Content.ggpk"); ggpk = true; }
            else throw new Exception("To nie jest folder Path of Exile 2.");
        }
        if (cmd == "status") { if (ggpk) Status(game, pkg); else SteamStatus(game, pkg); return 0; }
        Guard();
        Console.WriteLine("Pracuję, nie zamykaj okna i nie wyłączaj komputera...");
        if (!ggpk) { if (cmd == "install") SteamInstall(game, pkg); else SteamUninstall(game, pkg); return 0; }
        using var g = new GGPK(game);
        if (cmd == "install") Install(g, pkg); else Uninstall(g, pkg);
        return 0;
    } catch (UnauthorizedAccessException) {
        Console.Error.WriteLine("BŁĄD: Brak uprawnień do plików gry. Kliknij plik .bat prawym przyciskiem i wybierz \"Uruchom jako administrator\".");
    } catch (IOException e) when ((e.HResult & 0xFFFF) is 32 or 33) {
        Console.Error.WriteLine("BŁĄD: Pliki gry są zajęte. Zamknij grę i launcher, potem spróbuj ponownie.");
    } catch (Exception e) { Console.Error.WriteLine("BŁĄD: " + e.Message); }
    return 1;
}
static List<string> FindGames() {
    var found = new List<string>();
    void Add(string p) { if (!found.Contains(p, StringComparer.OrdinalIgnoreCase)) found.Add(p); }
    void Dir(string d) {
        var gg = Path.Combine(d, "Content.ggpk");
        if (File.Exists(gg)) Add(gg); else if (File.Exists(Path.Combine(d, "Bundles2", "_.index.bin"))) Add(d);
    }
    foreach (var drv in DriveInfo.GetDrives()) {
        if (drv.DriveType != DriveType.Fixed || !drv.IsReady) continue;
        var r = drv.RootDirectory.FullName;
        foreach (var b in new[] { "", "Program Files (x86)", "Program Files", "Games", "Gry" }) {
            Dir(Path.Combine(r, b, "Grinding Gear Games", "Path of Exile 2"));
            Dir(Path.Combine(r, b, "Path of Exile 2"));
            foreach (var st in new[] { "Steam", "SteamLibrary" }) Dir(Path.Combine(r, b, st, "steamapps", "common", "Path of Exile 2"));
        }
    }
    if (OperatingSystem.IsWindows() && Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) is string sp) {
        sp = Path.GetFullPath(sp); Dir(Path.Combine(sp, "steamapps", "common", "Path of Exile 2"));
        var vdf = Path.Combine(sp, "steamapps", "libraryfolders.vdf");
        if (File.Exists(vdf)) foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
            Dir(Path.Combine(m.Groups[1].Value.Replace(@"\\", @"\"), "steamapps", "common", "Path of Exile 2"));
    }
    return found;
}
// Steam keeps the same files loose in Bundles2; the index hash decides whether the patch fits.
static (string idx, string dir, string bak) SteamPaths(string game, string pkg) =>
    (Path.Combine(game, "Bundles2", "_.index.bin"), Path.Combine(game, "Bundles2", "LibGGPK3"), Path.Combine(pkg, "backup", "_.index.bin"));
static void SteamStatus(string game, string pkg) => Report(Sha(File.ReadAllBytes(SteamPaths(game, pkg).idx)), Load(pkg));
static void SteamInstall(string game, string pkg) {
    var m = Load(pkg); var (idx, dir, bak) = SteamPaths(game, pkg);
    var ni = File.ReadAllBytes(Path.Combine(pkg, "Bundles2", "_.index.bin")); var nd = File.ReadAllBytes(Path.Combine(pkg, "Bundles2", "LibGGPK3", "0.bundle.bin"));
    if (Sha(ni) != m.patchedIndexSha256 || Sha(nd) != m.dataSha256) throw new Exception("Pliki paczki są uszkodzone. Nic nie zmieniono.");
    var old = File.ReadAllBytes(idx); var live = Sha(old);
    if (live == m.patchedIndexSha256) { Console.WriteLine("Spolszczenie jest już zainstalowane."); return; }
    if (live != m.baseIndexSha256) throw new Exception($"Ta paczka jest dla wersji {m.gameVersion}, a gra ma inne dane (pewnie był update albo stare spolszczenie). Nic nie zmieniono.");
    Directory.CreateDirectory(Path.GetDirectoryName(bak)!); File.WriteAllBytes(bak, old);
    if (Sha(File.ReadAllBytes(bak)) != live) throw new Exception("Kopia zapasowa się nie zapisała. Nic nie zmieniono.");
    var data = Path.Combine(dir, "0.bundle.bin");
    try {
        Directory.CreateDirectory(dir); File.WriteAllBytes(data, nd); File.WriteAllBytes(idx, ni);
        if (Sha(File.ReadAllBytes(data)) != m.dataSha256 || Sha(File.ReadAllBytes(idx)) != m.patchedIndexSha256) throw new Exception("zapisane dane nie zgadzają się z paczką");
    } catch (Exception e) when (e is not UnauthorizedAccessException) {
        File.WriteAllBytes(idx, old); throw new Exception("Instalacja nieudana (" + e.Message + "). Przywrócono oryginał.");
    }
    Console.WriteLine("Gotowe. W grze: Options -> Language -> English.");
}
static void SteamUninstall(string game, string pkg) {
    var m = Load(pkg); var (idx, dir, bak) = SteamPaths(game, pkg);
    var live = Sha(File.ReadAllBytes(idx));
    if (live == m.baseIndexSha256) { Console.WriteLine("Spolszczenie nie jest zainstalowane."); return; }
    if (live != m.patchedIndexSha256) throw new Exception("Gra ma inne dane niż ta paczka (pewnie był update). Nic nie zmieniono.");
    if (!File.Exists(bak)) throw new Exception("Brak kopii zapasowej (folder backup).");
    var orig = File.ReadAllBytes(bak); if (Sha(orig) != m.baseIndexSha256) throw new Exception("Kopia zapasowa jest uszkodzona. Nic nie zmieniono.");
    File.WriteAllBytes(idx, orig);
    File.Delete(Path.Combine(dir, "0.bundle.bin")); if (Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any()) Directory.Delete(dir);
    Console.WriteLine("Gotowe. Gra jest znowu oryginalna.");
}
static void Report(string h, Manifest m) =>
    Console.WriteLine(h == m.patchedIndexSha256 ? "Spolszczenie jest zainstalowane." : h == m.baseIndexSha256 ? "Gra jest oryginalna i pasuje do tej paczki." : "Gra ma inną wersję niż ta paczka. Nie da się jej zainstalować.");

static void Guard() {
    foreach (var p in System.Diagnostics.Process.GetProcesses())
        if (p.ProcessName.StartsWith("PathOfExile", StringComparison.OrdinalIgnoreCase)) throw new Exception("Gra jest włączona. Zamknij Path of Exile i spróbuj ponownie.");
}
static string Sha(byte[] b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
static FileStream OpenRead(string p) => new(p, new FileStreamOptions { Mode = FileMode.Open, Access = FileAccess.Read, Share = FileShare.ReadWrite | FileShare.Delete, Options = FileOptions.RandomAccess });
static DirectoryRecord Bundles(GGPK g) => (DirectoryRecord)(g.Root["Bundles2"] ?? throw new Exception("Brak Bundles2 w ggpk"));
static FileRecord IndexOf(GGPK g) => (FileRecord)(Bundles(g)["_.index.bin"] ?? throw new Exception("Brak _.index.bin w ggpk"));
static Manifest Load(string pkg) => JsonSerializer.Deserialize<Manifest>(File.ReadAllText(Path.Combine(pkg, "patch.json"))) ?? throw new Exception("Zły patch.json");

static void Extract(string ggpk, string outDir) {
    using var fs = OpenRead(ggpk);
    var g = new GGPK(fs, true);
    var b2 = Bundles(g);
    Console.WriteLine("Bundles2: " + string.Join(", ", b2.Select(n => n.Name)));
    var idxBytes = IndexOf(g).Read();
    var dst = Path.Combine(outDir, "Bundles2");
    Directory.CreateDirectory(dst);
    File.WriteAllBytes(Path.Combine(dst, "_.index.bin"), idxBytes);
    using var index = new Index(new MemoryStream(idxBytes), false, false, new LibBundle3.DriveBundleFactory(dst));
    Console.WriteLine("unparsed paths: " + index.ParsePaths());
    var need = new SortedSet<string>(StringComparer.Ordinal);
    int files = 0;
    foreach (var f in index.Files.Values) {
        if (f.BundleRecord.Path.StartsWith("LibGGPK3")) Console.WriteLine("CUSTOM BUNDLE FILE: " + f.Path);
        var p = f.Path?.ToLowerInvariant(); if (p is null) continue;
        bool take = p.StartsWith("data/statdescriptions/") && p.EndsWith(".csd")
            || p.StartsWith("data/balance/") && p.EndsWith(".datc64") && p.IndexOf('/', 13) < 0
            || p == "data/balance/german/clientstrings.datc64";
        if (take) { files++; need.Add(f.BundleRecord.Path); }
    }
    long total = 0;
    foreach (var n in need) {
        if (!b2.TryFindNode(n, out var node) || node is not FileRecord fr) throw new Exception("Brak paczki " + n);
        var t = Path.Combine(dst, n); Directory.CreateDirectory(Path.GetDirectoryName(t)!);
        var data = fr.Read();
        if (!SHA256.HashData(data).AsSpan().SequenceEqual(System.Runtime.InteropServices.MemoryMarshal.AsBytes(new[] { fr.Hash }.AsSpan()))) throw new Exception("Zła suma: " + n);
        File.WriteAllBytes(t, data); total += data.Length;
    }
    Console.WriteLine($"files {files}, bundles {need.Count}, {total / 1e6:F0} MB, index sha256 {Sha(idxBytes)}");
}

static void Status(string ggpk, string? pkg) {
    using var fs = OpenRead(ggpk);
    var h = Sha(IndexOf(new GGPK(fs, true)).Read());
    Console.WriteLine("Indeks gry: " + h);
    if (pkg is null) return;
    var m = Load(pkg);
    Report(h, m);
}

static void Install(GGPK g, string pkg) {
    var m = Load(pkg);
    var newIndex = File.ReadAllBytes(Path.Combine(pkg, "Bundles2", "_.index.bin"));
    var newData = File.ReadAllBytes(Path.Combine(pkg, "Bundles2", "LibGGPK3", "0.bundle.bin"));
    if (Sha(newIndex) != m.patchedIndexSha256 || Sha(newData) != m.dataSha256) throw new Exception("Pliki paczki są uszkodzone. Nic nie zmieniono.");
    var idx = IndexOf(g);
    var old = idx.Read();
    var live = Sha(old);
    if (live == m.patchedIndexSha256) { Console.WriteLine("Spolszczenie jest już zainstalowane."); return; }
    if (live != m.baseIndexSha256) throw new Exception($"Ta paczka jest dla wersji {m.gameVersion}, a gra ma inne dane (pewnie był update). Nic nie zmieniono.");
    if (Bundles(g).TryFindNode(DataName, out _)) throw new Exception("W grze jest już inny plik " + DataName + ". Nic nie zmieniono.");
    var bak = Path.Combine(pkg, "backup"); Directory.CreateDirectory(bak);
    var bakFile = Path.Combine(bak, "_.index.bin");
    File.WriteAllBytes(bakFile, old);
    if (Sha(File.ReadAllBytes(bakFile)) != live) throw new Exception("Kopia zapasowa się nie zapisała. Nic nie zmieniono.");
    Console.WriteLine("Kopia zapasowa: " + bakFile);
    try {
        // Data first: until the index points at it, the game ignores it.
        Bundles(g).FindOrAddFile(DataName, out var d, newData.Length);
        d.Write(newData); g.Flush();
        IndexOf(g).Write(newIndex); g.Flush();
        if (!Bundles(g).TryFindNode(DataName, out var n) || Sha(((FileRecord)n).Read()) != m.dataSha256 || Sha(IndexOf(g).Read()) != m.patchedIndexSha256)
            throw new Exception("zapisane dane nie zgadzają się z paczką");
    } catch (Exception e) {
        Restore(g, old);
        throw new Exception("Instalacja nieudana (" + e.Message + "). Przywrócono oryginał.");
    }
    Console.WriteLine("Gotowe. W grze: Options -> Language -> English.");
}
static void Restore(GGPK g, byte[] original) {
    var idx = IndexOf(g);
    if (Sha(idx.Read()) != Sha(original)) idx.Write(original);
    g.Flush();
    if (Bundles(g).TryFindNode(DataName, out var n)) { var dir = n.Parent!; n.Remove(); if (dir.Count == 0) dir.Remove(); }
    g.Flush();
}
static void Uninstall(GGPK g, string pkg) {
    var m = Load(pkg);
    var live = Sha(IndexOf(g).Read());
    if (live == m.baseIndexSha256) { Console.WriteLine("Spolszczenie nie jest zainstalowane."); return; }
    if (live != m.patchedIndexSha256) throw new Exception("Gra ma inne dane niż ta paczka (pewnie był update). Nic nie zmieniono.");
    var orig = File.ReadAllBytes(Path.Combine(pkg, "backup", "_.index.bin"));
    if (Sha(orig) != m.baseIndexSha256) throw new Exception("Kopia zapasowa jest uszkodzona. Nic nie zmieniono.");
    Restore(g, orig);
    if (Sha(IndexOf(g).Read()) != m.baseIndexSha256) throw new Exception("Po cofnięciu indeks się nie zgadza.");
    Console.WriteLine("Gotowe. Gra jest znowu oryginalna.");
}

static void SelfTest(string ggpk, string pkg) {
    var m = Load(pkg);
    using var fs = OpenRead(ggpk);
    using var ov = new Overlay(fs);
    var before = Snapshot(new GGPK(ov, true));
    Console.WriteLine($"plików przed: {before.Count}");
    void Fresh(Action<GGPK> act) { using var g = new GGPK(ov, true); act(g); }
    Fresh(g => Install(g, pkg));
    var mid = Snapshot(new GGPK(ov, true));
    Compare(before, mid, "po instalacji");
    { using var g = new GGPK(ov, true); CheckLayout(g, ov.Length); }
    // Read every patched file through the freshly written archive, as the game would.
    using (var g = new LibBundledGGPK3.BundledGGPK(ov, true, false)) {
        int n = 0, bad = 0;
        var root = Directory.Exists(Path.Combine(pkg, "..", "staging")) ? Path.Combine(pkg, "..", "staging") : Path.Combine(pkg, "..", "out", "staging");
        foreach (var f in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)) {
            var rel = Path.GetRelativePath(root, f).Replace('\\', '/');
            if (!g.Index.TryGetFile(rel, out var fr) || !fr.Read().Span.SequenceEqual(File.ReadAllBytes(f))) { bad++; Console.WriteLine("ZŁE: " + rel); }
            n++;
        }
        Console.WriteLine($"odczytane z archiwum pliki spolszczenia: {n}, złe: {bad}");
        if (bad > 0) throw new Exception("złe pliki");
    }
    Fresh(g => Uninstall(g, pkg));
    var after = Snapshot(new GGPK(ov, true));
    Compare(before, after, "po cofnięciu");
    { using var g = new GGPK(ov, true); CheckLayout(g, ov.Length); }
    if (Sha(IndexOf(new GGPK(ov, true)).Read()) != m.baseIndexSha256) throw new Exception("indeks nie wrócił");
    Console.WriteLine($"zapisy trzymane w pamięci: {ov.Dirty / 1e6:F0} MB; prawdziwy plik otwarty tylko do odczytu");
    Console.WriteLine("SELFTEST OK");
}
// path -> (hash, length) for every file in the archive
static Dictionary<string, (string, int)> Snapshot(GGPK g) {
    var d = new Dictionary<string, (string, int)>();
    void Walk(DirectoryRecord r, string p) { foreach (var n in r) if (n is DirectoryRecord c) Walk(c, p + c.Name + "/"); else if (n is FileRecord f) d[p + f.Name] = (f.Hash.ToString(), f.DataLength); }
    Walk(g.Root, ""); return d;
}
static void Compare(Dictionary<string, (string, int)> a, Dictionary<string, (string, int)> b, string label) {
    var diff = a.Keys.Union(b.Keys).Where(k => !a.TryGetValue(k, out var x) || !b.TryGetValue(k, out var y) || x != y).ToArray();
    Console.WriteLine($"zmienione pliki {label}: {diff.Length} [{string.Join(", ", diff.Take(5))}]");
}
// No live record may overlap another or a free block, and all must lie inside the file.
static void CheckLayout(GGPK g, long length) {
    var l = new List<(long o, long e, string n)>();
    void Walk(DirectoryRecord r) { l.Add((r.Offset, r.Offset + r.Length, "dir " + r.Name)); foreach (var n in r) if (n is DirectoryRecord c) Walk(c); else l.Add((n.Offset, n.Offset + n.Length, n.Name)); }
    Walk(g.Root);
    foreach (var f in g.FreeRecords) l.Add((f.Offset, f.Offset + f.Length, "free"));
    l.Sort();
    for (int i = 1; i < l.Count; i++) if (l[i].o < l[i - 1].e) throw new Exception($"nachodzące rekordy: {l[i - 1]} / {l[i]}");
    if (l[^1].e > length) throw new Exception("rekord poza plikiem");
    Console.WriteLine($"układ archiwum OK ({l.Count} rekordów)");
}

record Manifest(string gameVersion, string baseIndexSha256, string patchedIndexSha256, string dataSha256);

// Read-through, write-to-memory stream over a read-only file.
sealed class Overlay(FileStream b) : Stream {
    const int P = 1 << 16; readonly Dictionary<long, byte[]> pages = []; long len = b.Length, pos;
    public long Dirty => (long)pages.Count * P;
    byte[] Base(long i) { var a = new byte[P]; b.Position = i * P; b.ReadAtLeast(a, P, false); return a; }
    public override int Read(Span<byte> s) {
        int n = (int)Math.Min(s.Length, Math.Max(0, len - pos)), done = 0;
        while (done < n) {
            long i = pos / P; int o = (int)(pos % P), c = Math.Min(P - o, n - done);
            if (pages.TryGetValue(i, out var pg)) pg.AsSpan(o, c).CopyTo(s[done..]);
            else { b.Position = pos; var t = s.Slice(done, c); t.Clear(); b.ReadAtLeast(t, c, false); }
            pos += c; done += c;
        }
        return n;
    }
    public override int Read(byte[] a, int o, int c) => Read(a.AsSpan(o, c));
    public override void Write(ReadOnlySpan<byte> s) {
        while (s.Length > 0) {
            long i = pos / P; int o = (int)(pos % P), c = Math.Min(P - o, s.Length);
            if (!pages.TryGetValue(i, out var pg)) pages[i] = pg = Base(i);
            s[..c].CopyTo(pg.AsSpan(o)); s = s[c..]; pos += c;
        }
        if (pos > len) len = pos;
    }
    public override void Write(byte[] a, int o, int c) => Write(a.AsSpan(o, c));
    public override long Seek(long o, SeekOrigin w) => pos = w == SeekOrigin.Begin ? o : w == SeekOrigin.Current ? pos + o : len + o;
    public override void SetLength(long v) => len = v;
    public override void Flush() { }
    public override bool CanRead => true; public override bool CanSeek => true; public override bool CanWrite => true;
    public override long Length => len; public override long Position { get => pos; set => pos = value; }
}
