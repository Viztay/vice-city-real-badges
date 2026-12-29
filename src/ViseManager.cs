// Optional handoff to the official VISE Manager for Windows x64.
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Diagnostics;

namespace Viztay {
internal sealed class ViseManager {
    internal const string ReleasePage="https://github.com/"+UpdateService.Vise+"/releases/latest";
    const string Name="VISE-Manager.exe";
    const string PinnedZip="edd5b47282d1283e64e473300fb95c2e7c641e65c6ead79d50c666f8d51a367d";
    const string PinnedExe="163a79e33c617e7112dffff71021aa3f0db00c7d27699fa2c1568f1e028bb751";
    readonly Asset zip,sums;
    internal readonly string Number;
    internal sealed class Verified {
        internal readonly string PathName, Hash;
        internal Verified(string path,string hash){PathName=path;Hash=hash;}
        internal void Check(Stream stream){
            if(stream.Length>67108864 || Digest(UpdateService.Read(stream,67108864))!=Hash)
                throw new InvalidDataException("Cached Manager does not match the verified archive.");
        }
        internal void Open(){
            Port.Safe(PathName);
            using(var check=File.Open(PathName,FileMode.Open,FileAccess.Read,FileShare.Read)){
                Check(check);
                using(var process=Process.Start(new ProcessStartInfo {
                    FileName=PathName,WorkingDirectory=Path.GetDirectoryName(PathName),UseShellExecute=false
                }))if(process==null)throw new IOException("Unable to start the official Manager.");
            }
        }
    }
    static string Digest(byte[] bytes){
        using(var alg=SHA256.Create())return BitConverter.ToString(alg.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
    }
    static Asset Match(Release release,string name,int limit){
        string url="https://github.com/"+UpdateService.Vise+"/releases/download/"+release.tag_name+"/"+name;
        var a=release.assets.SingleOrDefault(x=>x!=null && x.name==name);
        if(a==null || (!a.PageAsset && a.size<1) || a.size>limit || a.browser_download_url!=url || a.state!="uploaded" ||
            !Regex.IsMatch(a.digest??"",@"\Asha256:[0-9a-f]{64}\z"))
            throw new InvalidDataException("Missing or unsupported package metadata for "+name+".");
        return a;
    }
    internal ViseManager(Release release){
        if(release==null || release.draft!=false || release.prerelease!=false || release.assets==null ||
            !Regex.IsMatch(release.tag_name??"",@"\Av[0-9]+\.[0-9]+\.[0-9]+\z") ||
            release.Number=="" || new Version(release.Number)<new Version(1,2,1))
            throw new InvalidDataException("A verified stable VISE release is unavailable.");
        Number=release.Number;
        zip=Match(release,"VISE-Manager-"+Number+"-windows-x64.zip",33554432);
        sums=Match(release,"SHA256SUMS.txt",131072);
        if(Number=="1.2.1" && zip.digest!="sha256:"+PinnedZip)throw new InvalidDataException("Unexpected VISE 1.2.1 archive.");
    }
    static void CheckAsset(Asset item,byte[] data){
        if((!item.PageAsset && data.Length!=item.size) || "sha256:"+Digest(data)!=item.digest)
            throw new InvalidDataException(item.name+" failed SHA-256 verification. Nothing was launched.");
    }
    internal byte[] Unpack(byte[] archive,byte[] manifest){
        CheckAsset(sums,manifest);
        CheckAsset(zip,archive);
        string line="(?m)^"+zip.digest.Substring(7)+@"[ \t]+\*?"+Regex.Escape(zip.name)+@"\r?$";
        if(!Regex.IsMatch(Encoding.UTF8.GetString(manifest),line))throw new InvalidDataException("VISE checksum list does not match.");
        using(var content=new ZipArchive(new MemoryStream(archive,false),ZipArchiveMode.Read)){
            if(content.Entries.Count!=1 || content.Entries[0].FullName!=Name || content.Entries[0].Length>67108864 ||
                content.Entries[0].Length<1024)throw new InvalidDataException("Unexpected VISE Manager archive.");
            using(var stream=content.Entries[0].Open()){
                byte[] exe=UpdateService.Read(stream,(int)content.Entries[0].Length);
                if(exe.Length!=content.Entries[0].Length || exe[0]!=77 || exe[1]!=90 || (Number=="1.2.1" && Digest(exe)!=PinnedExe))
                    throw new InvalidDataException("VISE Manager verification failed.");
                return exe;
            }
        }
    }
    internal Verified Prepare(string root){
        if(!Environment.Is64BitOperatingSystem)throw new IOException("VISE Manager requires 64-bit Windows.");
        string folder=Path.Combine(root,"Viztay","VCRB","VISE-Manager-"+Number);
        string file=Path.Combine(folder,Name);
        Port.Safe(file);
        byte[] manifest=UpdateService.Fetch(sums.browser_download_url,sums.PageAsset?131072:(int)sums.size,false);
        byte[] binary=Unpack(UpdateService.Fetch(zip.browser_download_url,zip.PageAsset?33554432:(int)zip.size,false),manifest);
        var verified=new Verified(file,Digest(binary));
        Port.Safe(file);
        if(!File.Exists(file)){
            Directory.CreateDirectory(folder);
            Port.Safe(folder);
            string temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
            try {
                using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                    output.Write(binary,0,binary.Length);
                File.Move(temp,file);
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
        Port.Safe(file);
        using(var stream=File.OpenRead(file))verified.Check(stream);
        return verified;
    }
}
}
