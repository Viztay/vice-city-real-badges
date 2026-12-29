// Vice City Real Badges 2.6 | Viztay
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Data.OleDb;

namespace Viztay {
public sealed class Port {
    public readonly string Folder, Name, Version, Status, Game, LogStatus;
    public readonly bool Preferred, Ready, Unconfirmed, Modern, Direct;
    public readonly string[] Processes;
    public readonly string EngineVersion="", LauncherVersion="", SuspectHome="", PortVersion="", RuntimeExe="";
    public readonly bool IsClassic;
    public readonly string PortRoot="";
    // Observe only installation metadata. A different timestamp triggers a new read, never a write.
    internal static string Stamp(Port[] ports){
        var files=new HashSet<string>(CI);
        foreach(var p in ports) {
            if(p.Modern && p.SuspectHome.Length>0){
                foreach(string item in new[]{@"launcher\launcher-started.txt",@"launcher\config.json","versions","native"})
                    files.Add(Path.Combine(p.SuspectHome,item));
                files.Add(Path.Combine(p.PortRoot,p.IsClassic?"suspect-install.json":"suspect-native.json"));
                files.Add(Path.Combine(p.PortRoot,p.IsClassic?"suspect-classic.exe":"suspect-native.exe"));
                if(!p.IsClassic)files.Add(Path.Combine(p.PortRoot,"native"));
            }
            foreach(string item in new[]{"vise-bundle.json","vise_core.dll",@"plugins\vise-luau.asi","release-manifest.json",
                "larp-manifest.json","release.json","version.json","SOURCE.txt","LinkoArts-Launcher.exe","vise.log"})
                files.Add(Path.Combine(p.Folder,item));
            if(!p.Modern && p.RuntimeExe!="")files.Add(Path.Combine(p.Folder,p.RuntimeExe+".exe"));
        }
        var result=new StringBuilder();
        foreach(string path in files.OrderBy(x=>x,CI)){
            try{result.Append(path).Append(':').Append(File.GetLastWriteTimeUtc(path).Ticks);}catch{result.Append('-');}
            result.Append('|');
        }
        return result.ToString();
    }
    public string Scripts { get {return Path.Combine(Folder,"scripts");} }
    public string Script { get {return Path.Combine(Scripts,BadgeSetup.Script);} }
    public const string Build="1.0.2.1";
    public static readonly StringComparer CI=StringComparer.OrdinalIgnoreCase;
    public static void Safe(string path) {
        if (String.IsNullOrWhiteSpace(path) || path.Length<3 || path[1]!=':' || (path[2]!='\\' && path[2]!='/') ||
            path.IndexOf(':',2)>=0) throw new IOException("Choose a local folder on a drive.");
        for (var dir=new DirectoryInfo(path); dir!=null; dir=dir.Parent) {
            try {
                if ((File.GetAttributes(dir.FullName)&FileAttributes.ReparsePoint)!=0)
                    throw new IOException("Linked folders are not supported.\n"+dir.FullName);
            } catch(FileNotFoundException){} catch(DirectoryNotFoundException){}
        }
    }
    public static bool Regular(string path) {
        try {
            var f=new FileInfo(path);
            return f.Exists && f.Length>0 && (f.Attributes & FileAttributes.ReparsePoint)==0;
        } catch {return false;}
    }
    internal static Dictionary<string,object> Json(string path) {
        try {
            if (Regular(path) && new FileInfo(path).Length<1048576) {
                var j=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(File.ReadAllText(path));
                if (j!=null) return j;
            }
        } catch {}
        return new Dictionary<string,object>();
    }
    internal static string Val(Dictionary<string,object> obj,params string[] keys) {
        foreach(string key in keys) {
            object v;
            if(obj.TryGetValue(key,out v) && v is string && !String.IsNullOrWhiteSpace((string)v)) return ((string)v).Trim();
        }
        return "";
    }
    static string Log(string file) {
        try {
            if (!Regular(file)) return "";
            using (var f=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)) {
                // Never combine build and plugin evidence from different boots.
                const int limit=1048576;
                bool truncated=f.Length>limit;
                if(truncated)f.Position=f.Length-limit;
                using(var reader=new StreamReader(f,Encoding.UTF8)) {
                    var chars=new char[limit];
                    string text=new string(chars,0,reader.ReadBlock(chars,0,chars.Length));
                    int start=text.LastIndexOf("vise_core bootstrap started",StringComparison.OrdinalIgnoreCase);
                    if(start>=0)return text.Substring(start);
                    return truncated?"":text;
                }
            }
        } catch {return "";}
    }
    internal static string ConfigGame(Dictionary<string,object> c) {
        string path=Val(c,"game_dir","gameDir","gamePath","game_path","gameRoot","game_root");
        if(path.Length==0) return "";
        return Library.GameRoot(path);
    }
    public Port(string path) : this(path,false) {}
    static string VersionAt(string path,string manifest) {
        return Val(Json(Path.Combine(path,manifest)),"version","tag").TrimStart('v','V');
    }
    static string Started(string home) {
        try {
            string signal=Path.Combine(home,@"launcher\launcher-started.txt");
            Safe(signal);
            if(!Regular(signal) || new FileInfo(signal).Length>128)return "";
            return Regex.Match(File.ReadAllText(signal).Trim(),@"\A(\d+\.\d+\.\d+) [1-9][0-9]{0,9}\z").Groups[1].Value;
        }catch{return "";}
    }
    static bool IsPackage(string path) {
        if(String.IsNullOrEmpty(path) || !Regular(Path.Combine(path,"suspect-native.exe")))return false;
        string inner=Path.Combine(path,"native");
        Safe(inner);
        return Regular(Path.Combine(inner,"darner_native.dll")) || Regular(Path.Combine(inner,"suspect_native.dll"));
    }
    static string Header(string path) {
        try {
            if(Regular(path) && new FileInfo(path).Length<131072)
                using(var stream=File.OpenText(path))return stream.ReadLine()??"";
        }catch{}
        return "";
    }
    // Match VISE 1.2.1's package root. The launcher receipt stays outside the runtime.
    internal Port(string path,bool manual) {
        Safe(path);
        string requested=Path.GetFullPath(path).TrimEnd('\\');
        if(!Directory.Exists(requested) || requested.Length<4)throw new IOException("Select a VISE port folder.");
        string parent=Path.GetDirectoryName(requested);
        bool inner=CI.Equals(Path.GetFileName(requested),"native") && IsPackage(parent);
        PortRoot=inner?parent:requested;
        Folder=inner || IsPackage(PortRoot)?Path.Combine(PortRoot,"native"):PortRoot;
        Safe(Folder);
        string core=Path.Combine(Folder,"vise_core.dll");
        string manifest=Path.Combine(Folder,"vise-bundle.json");
        bool sc=Regular(Path.Combine(PortRoot,"suspect-classic.exe"));
        bool sn=Regular(Path.Combine(PortRoot,"suspect-native.exe"));
        if(sc && sn)throw new IOException("Ambiguous Suspect engine folder.");
        Modern=sc||sn;
        IsClassic=sc;
        if(!Modern && (Regular(Path.Combine(Folder,"victory-suspect.exe")) || Regular(Path.Combine(Folder,"suspect-install.json")) ||
            Regex.IsMatch(Folder,@"(?i)\\(?:VIctorySuspect|Suspect)\\versions\\[^\\]+(?:\\|$)")))
            throw new IOException("Select a Suspect 3.0.1 or later engine folder.");
        bool vise=Regular(core) || Regular(manifest) || Regular(Path.Combine(Folder,@"plugins\vise-luau.asi"));
        // A generic victory.exe or larp.exe alone cannot identify its publisher.
        bool sand=!Modern && Regular(Path.Combine(Folder,"victory.exe")) &&
            Header(Path.Combine(Folder,"SOURCE.txt")).StartsWith("VIctory-SandBar ",StringComparison.OrdinalIgnoreCase);
        bool lmb=!Modern && Regular(Path.Combine(Folder,"larp-launcher.exe")) &&
            Regular(Path.Combine(Folder,"release-manifest.json")) &&
            Header(Path.Combine(Folder,"README.txt")).StartsWith("LMB LAUNCHER ",StringComparison.OrdinalIgnoreCase);
        string linkoFile=Path.Combine(Folder,"LinkoArts-Launcher.exe");
        bool linko=!Modern && !lmb && !sand && Regular(linkoFile);
        if(!Modern && !vise && !manual && !lmb && !sand && !linko)throw new IOException("A VISE installation is required for names.");
        Direct=!Modern && !vise;
        var dir=new DirectoryInfo(PortRoot);
        var exes=Directory.GetFiles(Folder,"*.exe").Where(p=>!Regex.IsMatch(Path.GetFileName(p),
            @"(?i)setup|install|launcher|helper|updater|crash|^unins|^vc_redist|^Vice City Real Badges|^game_")).ToArray();
        Processes=exes.Select(p=>Path.GetFileNameWithoutExtension(p))
            .Concat(sn?new[]{"suspect-native"}:new string[0]).Distinct(CI).ToArray();
        var runner=Processes.OrderByDescending(s=>Library.Known.IsMatch(s)).ThenBy(s=>s.Length).FirstOrDefault();
        RuntimeExe=linko?"LinkoArts Launcher":sand?"VIctory-SandBar":lmb?"LMB":runner??"";
        if(!Modern && runner!=null) {
            var file=exes.FirstOrDefault(e=>CI.Equals(Path.GetFileNameWithoutExtension(e),runner));
            if(file!=null && Regular(file))try {
                PortVersion=UpdateService.Numeric(System.Diagnostics.FileVersionInfo.GetVersionInfo(file).ProductVersion);
            }catch{}
            foreach(string f in new[]{"larp-manifest.json","release.json","version.json"}) {
                string version=UpdateService.Numeric(VersionAt(Folder,f));
                if(version!=""){PortVersion=version;break;}
            }
        }
        if(lmb)PortVersion=UpdateService.Numeric(VersionAt(Folder,"release-manifest.json"));
        if(sand)PortVersion=UpdateService.Numeric(Header(Path.Combine(Folder,"SOURCE.txt")).Substring("VIctory-SandBar ".Length));
        if(linko){
            PortVersion="";
            try {
                var info=System.Diagnostics.FileVersionInfo.GetVersionInfo(linkoFile);
                PortVersion=UpdateService.Numeric(info.ProductVersion);
                if(PortVersion=="")PortVersion=UpdateService.Numeric(info.FileVersion);
            }catch{}
        }
        if(Regex.IsMatch(PortVersion,@"^0(?:\.0){1,3}$"))PortVersion="";
        bool suspect=Processes.Any(p=>CI.Equals(p,"victory-suspect"));
        bool native=Regular(Path.Combine(Folder,"suspect_native.dll")) || Regular(Path.Combine(Folder,"hustler_game.dll")) || Regular(Path.Combine(Folder,"darner_native.dll"));
        string label=suspect?"VIctory Suspect":runner??(native?"Native mode":"VISE");
        if(CI.Equals(label,"victory")) label="VIctory";
        if(CI.Equals(label,"vodka")) label="VODKA";
        if(CI.Equals(label,"revictory")) label="ReVIctory";
        if(CI.Equals(label,"lmb")) label="LMB";
        if(CI.Equals(label,"cnf-larp")) label="CNF-Larp";
        if(lmb || sand || linko)label=RuntimeExe;
        string suffix=dir.Name;
        if(dir.Parent!=null && Regex.IsMatch(suffix,"^(bin|runtime|engine|native|release|diag|dist|fast)$",RegexOptions.IgnoreCase))
            suffix=dir.Parent.Name;
        Name=label+(CI.Equals(suffix,label)?"":"  /  "+suffix);
        var cfg=new Dictionary<string,object>();
        for(var d=dir;d!=null && d!=dir.Root;d=d.Parent) {
            if(CI.Equals(d.Name,"versions") && d.Parent!=null) {
                string home=d.Parent.FullName;
                cfg=Json(Path.Combine(home,@"launcher\config.json"));
                if(cfg.Count==0) cfg=Json(Path.Combine(home,"config.json"));
                string sel=Val(cfg,"selected").TrimStart('v','V');
                string relative=Folder.Substring(d.FullName.Length).TrimStart('\\').Split('\\')[0];
                Preferred=!CI.Equals(Val(cfg,"engine"),"native") && sel.Length>0 && CI.Equals(sel,relative.TrimStart('v','V'));
                break;
            }
            if(Folder.Length-d.FullName.Length>160) break;
        }
        if(sn && dir.Parent!=null) {
            cfg=Json(Path.Combine(dir.Parent.FullName,@"launcher\config.json"));
            if(cfg.Count==0)cfg=Json(Path.Combine(dir.Parent.FullName,"config.json"));
            Preferred=CI.Equals(Val(cfg,"engine"),"native");
        }
        if(Modern) {
            string build=VersionAt(PortRoot,sn?"suspect-native.json":"suspect-install.json");
            if(build=="" && sc)build=dir.Name.TrimStart('V','v');
            var root=dir.Parent;
            if(sc && root!=null && CI.Equals(root.Name,"versions"))root=root.Parent;
            SuspectHome=root==null?"":root.FullName;
            LauncherVersion=SuspectHome==""?"":Started(SuspectHome);
            EngineVersion=UpdateService.Numeric(build);
            PortVersion=EngineVersion;
            if(EngineVersion=="" || new System.Version(EngineVersion).Major<3 || EngineVersion.Split('.').Length!=3 || EngineVersion!=build)
                throw new IOException("Select a Suspect engine with a stable version receipt.");
            // In the 3.0.1 distribution only Classic used the earlier 3.0.0 engine.
            if(EngineVersion=="3.0.0"){
                bool paired=LauncherVersion!="" && UpdateService.Ordered(LauncherVersion)>=new Version(3,0,1);
                if(!paired && LauncherVersion=="" && SuspectHome!=""){
                    string other=Path.Combine(SuspectHome,"native");
                    Safe(other);
                    paired=Regular(Path.Combine(other,"suspect-native.exe")) && VersionAt(other,"suspect-native.json")=="3.0.1";
                }
                if(!sc || !paired)throw new IOException("Older Suspect engine.");
            }
            // The product release and the engine build need not be the same.
            Name="Suspect "+(LauncherVersion==""?"":LauncherVersion+" / ")+(sc?"Classic ":"Native ")+EngineVersion;
        }
        Game=ConfigGame(cfg);
        if(Game=="") Game=ConfigGame(Json(Path.Combine(Folder,"config.json")));
        if(Game=="") Game=ConfigGame(Json(Path.Combine(Folder,"launcher-config.json")));
        if(Game=="" && Directory.Exists(Path.Combine(Folder,@"data\ttdb\vehicles")))Game=Library.GameRoot(Folder);
        if(Direct){
            if(lmb || sand || linko){
                Name=RuntimeExe+(PortVersion==""?"":" "+PortVersion);
                Status=Game==""?"Choose game folder":"Shared textures";Version="";LogStatus="";return;
            }
            if(Game=="" || !exes.Any()) throw new IOException("Select a folder with a runner and game files or a supported config file.");
            Name=runner??dir.Name;Status="Shared textures";Version="";LogStatus="";return;
        }
        var bundle=Json(manifest);
        string log=Log(Path.Combine(Folder,"vise.log"));
        var labels=Regex.Matches(log,@"\[VCRB (2\.[123456])\] English labels submitted: (\d+/(?:413|463|477))");
        LogStatus=labels.Count==0?"":labels[labels.Count-1].Groups[1].Value+" "+labels[labels.Count-1].Groups[2].Value;
        string ver=Val(bundle,"version");
        if(ver=="") ver=Regex.Match(log,@"(?im)vise_core bootstrap started;\s*version=v?([\d.]+)").Groups[1].Value;
        if(ver=="" && Regular(core)) {
            try {ver=System.Diagnostics.FileVersionInfo.GetVersionInfo(core).ProductVersion??"";}catch{}
        }
        Version=Regex.Match(ver,@"^[vV]?(\d+\.\d+\.\d+)").Groups[1].Value;
        System.Version parsed;
        string target=Val(bundle,"target_build");
        string platform=Val(bundle,"platform");
        string profile=Path.Combine(Folder,@"profiles\1.0.2.1.json");
        string profileBuild=Val(Json(profile),"build");
        bool provesBuild=target==Build || profileBuild==Build || log.Contains("matched target image: build='1.0.2.1'");
        object menu;
        bool off=!Modern && cfg.TryGetValue("mod_menu",out menu) && menu is bool && !(bool)menu;
        bool proxyDisabled=File.Exists(Path.Combine(Folder,"xinput1_4.dll.off")) && !Regular(Path.Combine(Folder,"xinput1_4.dll"));
        Unconfirmed=Version.Length==0;
        if(!Regular(core)) Status=Modern?"Textures only":"Missing VISE core";
        else if(platform!="" && !platform.StartsWith("win",StringComparison.OrdinalIgnoreCase)) Status="Windows only";
        else if(!Regular(Path.Combine(Folder,@"plugins\vise-luau.asi"))) Status="Luau plugin missing";
        else if(proxyDisabled || off) Status="VISE disabled";
        else if((target!="" && target!=Build) || (profileBuild!="" && profileBuild!=Build) || !provesBuild) Status="Check build 1.0.2.1";
        else if(Version!="" && (!System.Version.TryParse(Version,out parsed) || parsed<new System.Version(0,9,5))) Status="Update VISE";
        else if(Modern && (log.IndexOf("matched target image: build='1.0.2.1'",StringComparison.OrdinalIgnoreCase)<0 ||
                log.IndexOf("loaded plugin 'vise-luau.asi'",StringComparison.OrdinalIgnoreCase)<0))
            Status="VISE load unverified";
        else if(runner==null && !native && !Regular(Path.Combine(Folder,"xinput1_4.dll")) && log.Length==0) Status="Check port folder";
        else {
            Ready=true;
            Status=Unconfirmed?"Confirm VISE version":Preferred?"Launcher selection":"Ready";
        }
    }
}

public sealed class Library {
    public readonly List<Port> Ports=new List<Port>();
    public readonly List<string> Games=new List<string>();
    public bool Limited;
    public int Examined;
    readonly HashSet<string> visited=new HashSet<string>(Port.CI);
    readonly HashSet<string> gamePaths=new HashSet<string>(Port.CI);
    readonly HashSet<string> portPaths=new HashSet<string>(Port.CI);
    internal static readonly Regex Known=new Regex(
        @"(?i)linkoarts|^la-port$|gta[\s._-]*(6|vi)|vice[\s._-]*city|vise|victory|suspect|vodka|larp|vesper|bandaid|^lmb|larpmorebetter|cnf|aura|coroq|xmem|cointosser|fidelity|inevitable|scarlett|thanos|kittygasm|dilih|jaxe|sousa|gimz|gimmz|minixs|minivi|darner|oceandrive|clancy|ctavi|darlinglucia|fatality|flint.vi|justcity|kestrel|kovak|leila|leonida|palmline|pengvin|ravana|revive|sixmoon|vivid|^xcl|whiskey|vice.tay|foxhound|ditto|hustler|americas|ignition|xsemu|vilauncher|vicelauncher|^ports?$|^games?$|^mods$|^gaming$|^launchers?$|^runners?$|^xboxgames$|^juegos$|^jeux$|^jogos$|^spiele$|^bin$|^runtime$|^versions$|^engine$|^target$|^native$|^vice$|whiplash|sandbar|slaktarnvi|cgbj|delusion|mandy|longroad|oldwolf|razda4a|kilo.nvidia|cool.fox|hitman.v7");
    static readonly Regex Ignore=new Regex(@"(?i)^(\..*|node_modules|__pycache__|windows|system volume information|recycle.bin|\$recycle.bin|cache|code cache|gpucache|temp|shadercache|logs|profiles|plugins|scripts|saves|screenshots|crashdumps|data|packages|obj|intermediate|appdata|d3d12|licenses)$");
    public static string GameRoot(string raw) {
        try {
            if(String.IsNullOrWhiteSpace(raw)) return "";
            string p=raw.Trim().Trim('"');
            Port.Safe(p);
            if(File.Exists(p)) p=Path.GetDirectoryName(p);
            return TextureSetup.GameFolder(p);
        } catch{return "";}
    }
    void Game(string raw) {
        string p=GameRoot(raw);
        if(p.Length>0 && gamePaths.Add(p)) Games.Add(p);
    }
    void Probe(string p) {
        if(Directory.Exists(Path.Combine(p,@"data\ttdb\vehicles"))) Game(p);
        bool direct=Directory.Exists(Path.Combine(p,@"data\ttdb\vehicles")) ||
            File.Exists(Path.Combine(p,"launcher-config.json")) || File.Exists(Path.Combine(p,"config.json"));
        if(!direct && !File.Exists(Path.Combine(p,"suspect-classic.exe")) && !File.Exists(Path.Combine(p,"suspect-native.exe")) &&
           !File.Exists(Path.Combine(p,"LinkoArts-Launcher.exe")) &&
           !File.Exists(Path.Combine(p,"larp-launcher.exe")) && !File.Exists(Path.Combine(p,"SOURCE.txt")) &&
           !File.Exists(Path.Combine(p,"vise_core.dll")) && !File.Exists(Path.Combine(p,"vise-bundle.json")) &&
           !File.Exists(Path.Combine(p,@"plugins\vise-luau.asi"))) return;
        try {
            var b=new Port(p,direct);
            if(portPaths.Add(b.Folder)) Ports.Add(b);
            Game(b.Game);
        }catch{}
    }
    void Walk(string raw,int depth,int budget,bool targeted) {
        if(String.IsNullOrWhiteSpace(raw)) return;
        int stop=Examined+budget;
        var pending=new Queue<KeyValuePair<string,int>>();
        try {
            string root=raw.Trim().Trim('"');
            Port.Safe(root);
            if(File.Exists(root)) root=Path.GetDirectoryName(root);
            if(!Directory.Exists(root)) return;
            pending.Enqueue(new KeyValuePair<string,int>(Path.GetFullPath(root),0));
        }catch{return;}
        while(pending.Count>0) {
            if(Examined>=stop){Limited=true;break;}
            var next=pending.Dequeue();
            string p=next.Key;
            try {
                if((File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0) continue;
                string key=p.TrimEnd('\\');
                if(visited.Add(key)){ Examined++; Probe(p); }
                if(next.Value>=depth || Directory.Exists(Path.Combine(p,@"data\ttdb\vehicles")) && next.Value>1) continue;
                foreach(string child in Directory.EnumerateDirectories(p)) {
                    if(pending.Count+Examined>=stop){Limited=true;break;}
                    string name=Path.GetFileName(child);
                    if(Ignore.IsMatch(name))continue;
                    if(next.Value==0 && targeted && !Known.IsMatch(name)) {
                        if(File.Exists(Path.Combine(child,"vise_core.dll")) || File.Exists(Path.Combine(child,"vise-bundle.json")) || Directory.Exists(Path.Combine(child,@"data\ttdb\vehicles"))) {
                            try { Port.Safe(child); Probe(child); }catch{}
                        }
                        continue;
                    }
                    pending.Enqueue(new KeyValuePair<string,int>(child,next.Value+1));
                }
            }catch{}
        }
    }
    void Launcher(string folder) {
        string json=Path.Combine(folder,"launcher-config.json");
        var c=Port.Json(json);
        object paths;
        if(c.TryGetValue("paths",out paths) && paths is Dictionary<string,object>) {
            var x=(Dictionary<string,object>)paths;
            Walk(Port.Val(x,"larpExe","larp_exe","runnerExe","runner_exe"),2,130,false);
            Game(Port.ConfigGame(x));
        }
        Game(Port.ConfigGame(c));
    }
    // Query only local VISE installations. A missing Windows Search service is fine.
    void Indexed() {
        try {
            using(var db=new OleDbConnection("Provider=Search.CollatorDSO;Extended Properties='Application=Windows';Connect Timeout=2")) {
                db.Open();
                using(var query=db.CreateCommand()) {
                    query.CommandText="SELECT TOP 512 System.ItemPathDisplay FROM SYSTEMINDEX WHERE System.FileName = 'vise_core.dll' OR System.FileName = 'vise-bundle.json'";
                    query.CommandTimeout=3;
                    using(var rows=query.ExecuteReader()) {
                        while(rows.Read()) {
                            try {
                                string path=rows.GetString(0);
                                if(path.Length<4 || path[1]!=':' || !(Port.CI.Equals(Path.GetFileName(path),"vise_core.dll") || Port.CI.Equals(Path.GetFileName(path),"vise-bundle.json")))continue;
                                if(new DriveInfo(path.Substring(0,3)).DriveType!=DriveType.Fixed)continue;
                                Walk(Path.GetDirectoryName(path),0,1,false);
                            }catch{}
                        }
                    }
                }
            }
        }catch{}
    }
    // A saved mapping grants discovery of the selected port, never its entire drive.
    public static Library Search(string[] extra,bool auto) {return Search(extra,auto,new string[0]);}
    internal static Library Search(string[] extra,bool auto,string[] tracked) {
        var lib=new Library();
        foreach(string saved in tracked){
            try {
                Port.Safe(saved);
                if(Directory.Exists(saved))lib.Probe(saved);
            }catch{}
        }
        if(extra!=null) foreach(var p in extra){
            lib.Walk(p,10,12000,false);
            try {lib.Launcher(p);} catch{}
        }
        if(auto) {
            var local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var roaming=Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            lib.Game(Environment.GetEnvironmentVariable("VCRB_GAME_DIR"));
            lib.Walk(Environment.GetEnvironmentVariable("VICTORY_SUSPECT_HOME"),5,500,false);
            lib.Walk(Environment.GetEnvironmentVariable("SUSPECT_HOME"),5,500,false);
            foreach(string home in new[]{"Suspect","VIctorySuspect"}) {
                string baseDir=Path.Combine(local,home);
                try {
                    string path=Path.Combine(baseDir,"home.txt");
                    Port.Safe(path);
                    if(Port.Regular(path) && new FileInfo(path).Length<4096)lib.Walk(File.ReadAllText(path).Trim(),5,500,false);
                }catch{}
                lib.Walk(baseDir,5,500,false);
            }
            lib.Walk(Path.Combine(local,"VIctoryBogdy"),6,500,false);
            lib.Indexed();
            foreach(string k in new[]{"VCRB_PORTS","VISE_ROOT","VISE_HOME"}) {
                string roots=Environment.GetEnvironmentVariable(k)??"";
                foreach(var p in roots.Split(';'))lib.Walk(p,8,4500,false);
            }
            foreach(string b in new[]{local,roaming}) {
                foreach(string sub in new[]{"app.skuza.vodka","VODKA","AmericasLauncher","Ignition"}) lib.Launcher(Path.Combine(b,sub));
                lib.Walk(b,6,1800,true);
                lib.Walk(Path.Combine(b,"Programs"),6,750,true);
            }
            string user=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            foreach(string root in new[]{Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                    Path.Combine(user,"Downloads"), Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),Path.Combine(user,"Games"),
                    Path.Combine(user,@"source\repos"), Path.Combine(user,"Saved Games")})
                lib.Walk(root,6,1800,true);
            foreach(var d in DriveInfo.GetDrives()) {
                try {if(d.DriveType==DriveType.Fixed && d.IsReady)lib.Walk(d.Name,7,3200,true);} catch{}
            }
        }
        // Classic versions can coexist. Keep the selected engine, otherwise the newest one.
        foreach(var group in lib.Ports.Where(x=>x.IsClassic).GroupBy(x=>x.SuspectHome,Port.CI).ToArray()){
            var keep=group.OrderByDescending(x=>x.Preferred).ThenByDescending(x=>new System.Version(x.EngineVersion)).First();
            foreach(var stale in group)if(stale!=keep)lib.Ports.Remove(stale);
        }
        lib.Ports.Sort(delegate(Port a,Port b) {
            if(a.Preferred!=b.Preferred)return a.Preferred?-1:1;
            if(a.Modern!=b.Modern)return a.Modern?-1:1;
            if(a.Ready!=b.Ready)return a.Ready?-1:1;
            if(a.Unconfirmed!=b.Unconfirmed)return a.Unconfirmed?1:-1;
            int c=Port.CI.Compare(a.Name,b.Name);
            return c!=0?c:Port.CI.Compare(a.Folder,b.Folder);
        });
        return lib;
    }
}
}
