// Release metadata only. Port updates stay in the port's own installer.
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Security.Cryptography;

namespace Viztay {
internal sealed class Asset {
    public string name {get;set;}
    public string browser_download_url {get;set;}
    public string state {get;set;}
    public string digest {get;set;}
    public long size {get;set;}
    internal bool PageAsset;
}
internal sealed class Release {
    public string tag_name {get;set;}
    public bool? draft {get;set;}
    public bool? prerelease {get;set;}
    public Asset[] assets {get;set;}
    internal string Number {get{return UpdateService.Numeric(tag_name);}}
    internal string CatalogClassic="", CatalogNative="";
    internal string Engine(bool classic) {
        string pattern=classic?@"\ASuspect-Classic-(\d+\.\d+\.\d+)\.zip\z":@"\ASuspect-Native-(\d+\.\d+\.\d+)\.exe\z";
        var hits=assets.Where(a=>a!=null && a.state=="uploaded" && (a.size>0 || a.PageAsset))
            .Select(a=>Regex.Match(a.name??"",pattern)).Where(m=>m.Success).ToArray();
        if(hits.Length==1)return UpdateService.Numeric(hits[0].Groups[1].Value);
        return classic?CatalogClassic:CatalogNative;
    }
}
// Fallback when a Suspect release doesn't repeat an unchanged engine as an asset.
internal sealed class EngineEntry {
    public string version {get;set;}
    public string min_launcher {get;set;}
}
internal sealed class StableCatalog {
    public int schema {get;set;}
    public string project {get;set;}
    public string channel {get;set;}
    public EngineEntry launcher {get;set;}
    public EngineEntry[] classic {get;set;}
    public EngineEntry native {get;set;}
}
internal sealed class Watch {
    public string Folder {get;set;}
    public string Project {get;set;}
    public string Version {get;set;}
}
internal sealed class UpdateSettings {
    public bool Manual {get;set;}
    public List<Watch> Watches {get;set;}
    public UpdateSettings(){Watches=new List<Watch>();}
    internal static string FilePath {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Viztay","VCRB","updates.json");}}
    internal static UpdateSettings Load() {
        try {
            Port.Safe(FilePath);
            if(Port.Regular(FilePath) && new FileInfo(FilePath).Length<131072) {
                var s=new JavaScriptSerializer().Deserialize<UpdateSettings>(File.ReadAllText(FilePath));
                if(s!=null && s.Watches!=null && s.Watches.Count<=30 &&
                    s.Watches.All(w=>w!=null && !String.IsNullOrEmpty(w.Folder) && UpdateService.Valid(w.Project) &&
                    (w.Version=="" || (w.Version!=null && UpdateService.Numeric(w.Version)==w.Version))))return s;
            }
        }catch{}
        return new UpdateSettings();
    }
    internal Watch Find(Port p){return Watches.FirstOrDefault(x=>Port.CI.Equals(x.Folder,p.PortRoot));}
    internal void Save(){
        string path=FilePath;
        Port.Safe(path);
        string folder=Path.GetDirectoryName(path);
        Directory.CreateDirectory(folder);
        string temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
        string data=new JavaScriptSerializer().Serialize(this);
        if(Encoding.UTF8.GetByteCount(data)>=131072 || Watches.Count>30)throw new IOException("Track up to 30 additional ports.");
        try {
            using(var f=new StreamWriter(new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)))f.Write(data);
            Port.Safe(path);
            if(File.Exists(path))File.Replace(temp,path,null);
            else File.Move(temp,path);
        } finally {if(File.Exists(temp))File.Delete(temp);}
    }
}
internal sealed class UpdateRow {
    internal string Label, Local, Repo, Remote, Status, Hint;
    internal Port Target;
    internal bool New, IsVise;
}
internal sealed class UpdateService {
    internal const string Suspect="DKSus17/Suspect", Vise="letilav0/VISE";
    internal readonly Dictionary<string,Release> Found=new Dictionary<string,Release>(Port.CI);
    internal DateTime Last;
    internal Release Latest(string project){Release r;return Found.TryGetValue(project,out r)?r:null;}
    internal static bool Valid(string project){
        return project!=null && !project.Contains("..") &&
            Regex.IsMatch(project,@"\A[a-zA-Z0-9][a-zA-Z0-9-]{0,38}/[a-zA-Z0-9_][a-zA-Z0-9._-]{0,99}\z");
    }
    internal static string Numeric(string raw){
        string v=(raw??"").Trim();
        v=Regex.Replace(v,@"\A(?:(?:launcher|release|stable)[-_])?v?","",RegexOptions.IgnoreCase);
        Version parsed;
        return Regex.IsMatch(v,@"\A[0-9]{1,9}(?:\.[0-9]{1,9}){1,3}\z") &&
            Version.TryParse(v,out parsed)?v:"";
    }
    internal static Version Ordered(string s){
        var v=new Version(s);
        return new Version(v.Major,v.Minor,Math.Max(0,v.Build),Math.Max(0,v.Revision));
    }
    internal static byte[] Read(Stream stream,int limit){
        using(var result=new MemoryStream()){
            byte[] buf=new byte[32768];
            int len;
            while((len=stream.Read(buf,0,buf.Length))>0){
                if(result.Length+len>limit)throw new InvalidDataException("Unexpected file size.");
                result.Write(buf,0,len);
            }
            return result.ToArray();
        }
    }
    internal static byte[] Fetch(string address,int limit,bool api){
        if((int)ServicePointManager.SecurityProtocol!=0)ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;
        Uri url=new Uri(address);
        for(int i=0;i<4;i++){
            if(url.Scheme!="https" || !url.IsDefaultPort || url.UserInfo!="" ||
                (api ? url.Host!="api.github.com" : url.Host!="github.com" &&
                    url.Host!="release-assets.githubusercontent.com" && url.Host!="objects.githubusercontent.com"))
                throw new IOException("Unexpected GitHub download address.");
            var req=(HttpWebRequest)WebRequest.Create(url);
            req.Timeout=req.ReadWriteTimeout=api?8500:25000;
            req.AllowAutoRedirect=false;
            req.UserAgent="ViceCityRealBadges/2.6.0.5";
            req.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
            using(var res=(HttpWebResponse)req.GetResponse()){
                int code=(int)res.StatusCode;
                if(!api && (code==301 || code==302 || code==303 || code==307 || code==308)){
                    url=new Uri(url,res.Headers["Location"]);continue;
                }
                if(code!=200 || res.ContentLength>limit)break;
                using(var stream=res.GetResponseStream())return Read(stream,limit);
            }
        }
        throw new IOException("GitHub download unavailable.");
    }
    internal static Release Parse(string text){
        var r=new JavaScriptSerializer().Deserialize<Release>(text);
        if(r==null || r.draft!=false || r.prerelease!=false || r.Number=="" || r.assets==null)
            throw new InvalidDataException("Unrecognized stable release.");
        return r;
    }
    internal static string Source(Port port,UpdateSettings settings){
        if(port.Modern)return Suspect;
        Watch choice=settings.Find(port);
        if(choice!=null)return choice.Project;
        switch(Regex.Replace(port.RuntimeExe.ToLowerInvariant(),@"[ \._-]","")){
            case "linkoartslauncher":return "linkoovosh/LA-Port";
            case "larpmorebetter":case "lmb":return "larp-more-better/larp-more-better";
            case "sandbar":case "victorysandbar":return "SandBar-developer/VIctory-SandBar";
        }
        return "";
    }
    // GitHub's public Latest link also works when API requests are exhausted.
    // Accept only an exact redirect on this project and hashes in the same asset row.
    internal static Release PublicPage(string project){
        if(!Valid(project))throw new InvalidDataException("Invalid GitHub project.");
        string baseUrl="https://github.com/"+project+"/releases/";
        var req=(HttpWebRequest)WebRequest.Create(baseUrl+"latest");
        req.AllowAutoRedirect=false;req.Timeout=req.ReadWriteTimeout=8500;
        req.UserAgent="ViceCityRealBadges/2.6.0.5";
        req.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
        string tag;
        using(var response=(HttpWebResponse)req.GetResponse()){
            string target=response.Headers["Location"];
            string prefix=baseUrl+"tag/";
            if((int)response.StatusCode!=302 || target==null || !target.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("No stable release link.");
            tag=target.Substring(prefix.Length);
            if(tag.Trim()!=tag || Numeric(tag)=="")throw new InvalidDataException("Invalid stable version.");
        }
        var entries=new List<Asset>();
        if(project==Vise || project==Suspect){
            string html=Encoding.UTF8.GetString(Fetch(baseUrl+"expanded_assets/"+tag,1048576,false));
            string prefix="/"+project+"/releases/download/"+tag+"/";
            foreach(string item in html.Split(new[]{"</li>"},StringSplitOptions.None)){
                MatchCollection links=Regex.Matches(item,"<a href=\""+Regex.Escape(prefix)+"([A-Za-z0-9._-]+)\"");
                MatchCollection digests=Regex.Matches(item,">(sha256:[a-f0-9]{64})</span>");
                if(links.Count!=1 || digests.Count!=1)continue;
                string file=links[0].Groups[1].Value;
                entries.Add(new Asset{name=file,state="uploaded",digest=digests[0].Groups[1].Value,
                    browser_download_url="https://github.com"+prefix+file,PageAsset=true});
            }
        }
        return new Release{tag_name=tag,prerelease=false,draft=false,assets=entries.ToArray()};
    }
    static long apiRetryTicks;
    static Release Lookup(string project){
        if(DateTime.UtcNow.Ticks>=System.Threading.Interlocked.Read(ref apiRetryTicks)){
            try{
                byte[] data=Fetch("https://api.github.com/repos/"+project+"/releases/latest",1048576,true);
                return Parse(Encoding.UTF8.GetString(data));
            }catch(WebException ex){
                using(var response=ex.Response as HttpWebResponse){
                    if(response==null)throw;
                    int status=(int)response.StatusCode;
                    if((status==403 && response.Headers["X-RateLimit-Remaining"]=="0") || status==429){
                        long epoch;
                        DateTime retry=DateTime.UtcNow.AddHours(1);
                        if(Int64.TryParse(response.Headers["X-RateLimit-Reset"],out epoch) && epoch>0 && epoch<4102444800L)
                            retry=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(epoch+1);
                        System.Threading.Interlocked.Exchange(ref apiRetryTicks,retry.Ticks);
                    }else if(status<500)throw;
                }
            }
        }
        return PublicPage(project);
    }
    internal static void ApplyCatalog(Release release,byte[] data,string expected){
        if(!Regex.IsMatch(expected??"",@"\Asha256:[a-f0-9]{64}\z"))return;
        using(var sha=SHA256.Create()){
            if("sha256:"+BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant()!=expected)return;
        }
        var c=new JavaScriptSerializer().Deserialize<StableCatalog>(Encoding.UTF8.GetString(data));
        if(c==null || c.schema!=1 || c.project!="victory-suspect" || c.channel!="stable" ||
            c.launcher==null || Numeric(c.launcher.version)!=release.Number)return;
        Func<EngineEntry,bool> compatible=e=>e!=null && Numeric(e.version)!="" && Ordered(Numeric(e.version)).Major>=3 &&
            (String.IsNullOrEmpty(e.min_launcher) || (Numeric(e.min_launcher)!="" && Ordered(Numeric(e.min_launcher))<=Ordered(release.Number)));
        if(c.classic!=null)release.CatalogClassic=c.classic.Where(compatible).Select(e=>Numeric(e.version))
            .OrderByDescending(v=>Ordered(v)).FirstOrDefault()??"";
        if(compatible(c.native))release.CatalogNative=Numeric(c.native.version);
    }
    static void FillGaps(Release release){
        if(release.Engine(true)!="" && release.Engine(false)!="")return;
        string url="https://github.com/"+Suspect+"/releases/download/"+release.tag_name+"/stable.json";
        var a=release.assets.FirstOrDefault(x=>x!=null && x.name=="stable.json" && x.state=="uploaded" &&
            x.browser_download_url==url && (x.PageAsset || (x.size>0 && x.size<=1048576)));
        if(a!=null)ApplyCatalog(release,Fetch(url,1048576,false),a.digest);
    }
    internal void Query(string[] projects){
        System.Threading.Tasks.Parallel.ForEach(projects.Where(Valid).Distinct(Port.CI),
            new System.Threading.Tasks.ParallelOptions{MaxDegreeOfParallelism=4},delegate(string project){
                Release release=null;
                try {
                    release=Lookup(project);
                    if(project==Suspect)FillGaps(release);
                }catch(Exception){}
                lock(Found)Found[project]=release;
            });
        Last=DateTime.Now;
    }
    internal List<UpdateRow> Rows(Port[] ports,UpdateSettings settings){
        var rows=new List<UpdateRow>();
        var loaded=ports.Where(p=>Port.Regular(Path.Combine(p.Folder,"vise_core.dll"))).ToArray();
        if(loaded.Length==0)rows.Add(Row("VISE","",Vise,"No VISE core detected",null,"",true));
        foreach(var p in loaded)
            rows.Add(Row("VISE / "+(p.Modern?(p.IsClassic?"Suspect Classic":"Suspect Native"):p.Name),p.Version,Vise,"Unknown version",null,p.Folder,true));
        var homes=ports.Where(p=>p.Modern).GroupBy(p=>p.SuspectHome,Port.CI).ToList();
        if(homes.Count==0)rows.Add(Row("Suspect launcher","",Suspect,"No engine detected",null,""));
        foreach(var home in homes){
            rows.Add(Row("Suspect launcher",home.First().LauncherVersion,Suspect,"Unknown version",null,home.Key));
            foreach(var p in home.OrderByDescending(x=>x.IsClassic))
                rows.Add(Row(p.IsClassic?"Suspect Classic":"Suspect Native",p.EngineVersion,Suspect,"Unknown version",p,p.PortRoot));
        }
        foreach(var p in ports.Where(p=>!p.Modern)){
            var watch=settings.Find(p);
            string version=p.PortVersion;
            bool typed=version=="" && watch!=null && watch.Version!="";
            if(typed)version=watch.Version;
            rows.Add(Row(p.Name+(typed?" *":""),version,Source(p,settings),"Unknown version",p,p.PortRoot+(typed?"  /  * Manual version":"")));
        }
        return rows;
    }
    UpdateRow Row(string label,string local,string project,string missing,Port port,string hint,bool isVise=false){
        Release r=Latest(project);
        bool engine=port!=null && port.Modern;
        string latest=r==null?"":engine?r.Engine(port.IsClassic):r.Number;
        string v=Numeric(local);
        string status;
        bool newer=false;
        if(project=="")status="Choose source";
        else if(!Found.ContainsKey(project))status="Not checked";
        else if(latest=="")status="Unavailable";
        else if(v=="")status=missing;
        else {
            int diff=Ordered(latest).CompareTo(Ordered(v));
            newer=diff>0;
            status=newer?"Update available":diff==0?"Up to date":"Local is newer";
        }
        return new UpdateRow{Label=label,Local=v,Remote=latest,Repo=project,Status=status,Target=port,Hint=hint,New=newer,IsVise=isVise};
    }
}
}
