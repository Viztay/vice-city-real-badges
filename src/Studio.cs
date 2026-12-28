// Vice City Real Badges 2.6 by Viztay. Build an uninstalled local Studio project.
using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

namespace Viztay {
public static class Studio {
    const string Expected="834ec388aca8227d3136494802fb1993535df47cf26f9fb6c0f8484675e51c70";
    const string ToolHash="20676c240008897a917284eedc6d2d7370783f07fcb57d82a416833724936f98";
    static readonly string[] Chunks={"af942960fdeec41fa05b8853a53a1f73eec26a9ba34335e2d6099624a289ff16",
        "37e5348d937fdfda88a5f43421d71711e73fb6c101a51fd578f663805cc1368b",
        "3368e7288e9cb6daff47cbc78afba7bc61eb82ea7f20c865f1254b2541b7dc6f",
        "d931b6ea737d5efaaae9f0745d8bab4bc7462967d4364d77c1f153230a82d82d",
        "c1f4f8183bc69d0e044c7e1c145e0473c4f91632c3f87b1585543e6f7971933d",
        "503179f046d0ed2e945042ffa1a980f1e5c797d734b721fca3689e5f6319d1bf",
        "3a859eea7450a09c1a0297bf87b8948bfdc0965b3bb862803eaa7f8bc40f3a96",
        "f268bdeb9f40580cd34c412642072f7e2632bc9db5e9f4c74d4437b2006237bb",
        "e5347393e7e8d8e16f565dec0c8d05e9a1cae93fdefa60146d645b14bf5c3187",
        "0db85cc8293565afd17e1efb56f0a2e5ad369996bed5e81202b94aaa5505bc12",
        "eb905a87bdf2b097cb97f11e827696d4f4516859e8dcee0c132422a4fd95f68f",
        "a2ccaa092614b3381922306512f25b75d4d72b5260800d771a235a6da99d16ff",
        "e44f93c42a4715ef55f70438e13580141dcecce2784a94e1dde681abfac3cc90",
        "a1a43c781b66a105b770103e9ec7345a9540b1161db5cdc3eb7e867f4cc9c359",
        "978a35b659e06a4762e03f235b57f730428a43a420520ba4d5042f2227970fa6",
        "ef3d34c039fbd3320028168d65fcd6b1725f60aba96f2fec17b1925f02aebd68"};
    static void Require(bool good,string message){if(!good)throw new IOException(message);}
    static string Hash(Stream f){using(var alg=SHA256.Create())return BitConverter.ToString(alg.ComputeHash(f)).Replace("-","").ToLowerInvariant();}
    static string Hash(string path){using(var f=File.OpenRead(path))return Hash(f);}
    static string Hash(byte[] bytes){using(var f=new MemoryStream(bytes,false))return Hash(f);}
    static Stream Package(string data) {
        string main=Path.Combine(data,"Bodywork.vcm");
        Stream stream=null;
        try {
            if(File.Exists(main)){
                Port.Safe(main);
                stream=File.OpenRead(main);
            } else {
                stream=new MemoryStream(284059829);
                for(int n=0;n<Chunks.Length;n++){
                    var file=main+"."+(n+1).ToString("000",System.Globalization.CultureInfo.InvariantCulture);
                    Port.Safe(file);
                    Require(Port.Regular(file) && new FileInfo(file).Length<=18874368 && Hash(file)==Chunks[n],"Missing or damaged Studio project data. Extract all files from the player ZIP.");
                    using(var part=File.OpenRead(file))part.CopyTo(stream);
                }
                stream.Position=0;
            }
            Require(stream.Length==284059829 && Hash(stream)==Expected,"Studio data did not pass verification.");
            stream.Position=0;
            return stream;
        }catch{if(stream!=null)stream.Dispose();throw;}
    }
    public static void Check(string data){using(var s=Package(data)){}}
    static int Number(byte[] d,ref int p){
        long x=0;
        for(int shift=0;shift<35 && p<d.Length;shift+=7){
            int b=d[p++];x|=(long)(b&127)<<shift;
            if(b<128)return checked((int)x);
        }
        throw new IOException("Incomplete change record.");
    }
    static byte[] Assemble(byte[] old,byte[] d){
        checked{
            int p=0,length=Number(d,ref p),cmd=Number(d,ref p),stop=p+cmd,lit=stop,last=0,k=0;
            Require(length>0&&length<=67108864 && stop<=d.Length,"Invalid model patch size.");
            var b=new byte[length];
            while(p<stop){
                int n=Number(d,ref p);
                if(n>0){Buffer.BlockCopy(d,lit,b,k,n);lit+=n;k+=n;}
                if(p==stop)break;
                int mv=Number(d,ref p),amount=Number(d,ref p);
                int start=last+n+((mv>>1)^-(mv&1));
                if(amount>0){Buffer.BlockCopy(old,start,b,k,amount);k+=amount;}
                last=start+amount;
            }
            Require(k==length && p==stop && lit==d.Length,"Incomplete model patch.");
            return b;
        }
    }
    static byte[] Apply(string[] a,ZipArchive zip,byte[] src){
        Require(Hash(src)==a[3],"Wrong original file. Check Xbox build 1.0.2.1 and other mods.\n"+a[2]);
        byte[] b=src;
        if(a[0]!="-1"){
            var entry=zip.GetEntry(a[0]);
            using(var fs=entry.Open())using(var bytes=new MemoryStream()){
                fs.CopyTo(bytes);
                b=Assemble(src,bytes.ToArray());
            }
        }
        if(a[5]!="-")foreach(string patch in a[5].Split(',')){
            var fields=patch.Split(':');
            int pos=int.Parse(fields[0]);
            for(int j=0;j<fields[1].Length;j+=2)b[pos++]=Convert.ToByte(fields[1].Substring(j,2),16);
        }
        long virt=long.Parse(a[4]);
        if(virt>0){
            int len=checked(b.Length+(int)((virt-b.Length)&65535));
            Array.Resize(ref b,len+16);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes("VCSVIRT\0"),0,b,len,8);
            Buffer.BlockCopy(BitConverter.GetBytes(virt),0,b,len+8,8);
        }
        Require(Hash(b)==a[6],"Output check failed for "+a[2]);
        return b;
    }
    static string Execute(string app,string game,string names,params string[] args){
        var all=args.Concat(new[]{"--names",names}).ToArray();
        Require(!all.Any(a=>a.Contains("\"") || a.EndsWith("\\")),"Unsupported path.");
        var psi=new ProcessStartInfo(app,String.Join(" ",all.Select(a=>"\""+a+"\""))){
            UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=game,
            RedirectStandardOutput=true,RedirectStandardError=true
        };
        var output=new StringBuilder();var errors=new StringBuilder();
        using(var proc=new Process{StartInfo=psi}){
            proc.OutputDataReceived+=delegate(object o,DataReceivedEventArgs e){if(e.Data!=null && output.Length<2048)output.AppendLine(e.Data);};
            proc.ErrorDataReceived+=delegate(object o,DataReceivedEventArgs e){if(e.Data!=null && errors.Length<2048)errors.AppendLine(e.Data);};
            proc.Start();proc.BeginOutputReadLine();proc.BeginErrorReadLine();
            proc.WaitForExit();
            Require(proc.ExitCode==0,"Studio could not process "+args[1]+".\n"+output.ToString()+errors.ToString());
        }
        return output.ToString();
    }
    public static string VerifyProject(string data,string folder,Action<int,string> progress) {
        if(progress==null)progress=delegate(int n,string msg){};
        Port.Safe(folder);
        string manifest=Path.Combine(folder,"vicerpf-mod.json");
        Port.Safe(manifest);
        var map=Port.Json(manifest);
        Require(Port.Val(map,"build")=="1.0.2.1" && Port.Val(map,"version")=="2.6.0","Choose the VCRB26 project folder containing its 2.6.0 Studio manifest.");
        object value;
        Require(map.TryGetValue("files",out value) && value is System.Collections.IEnumerable,"Missing Studio file list.");
        var names=new HashSet<string>(((System.Collections.IEnumerable)value).Cast<object>().Select(x=>(x as string??"").Replace('\\','/')),Port.CI);
        Require(names.Count==1056,"The manifest must list all 1,056 resources.");
        progress(1,"Checking the package hashes...");
        using(var packed=Package(data))
        using(var zip=new ZipArchive(packed,ZipArchiveMode.Read,false))
        using(var reader=new StreamReader(zip.GetEntry("records.tsv").Open())){
            string record;int count=0;
            while((record=reader.ReadLine())!=null) {
                var a=record.Split('\t');
                string key=a[1]+"/"+a[2];
                Require(names.Remove(key),"Missing resource in manifest. "+key);
                string file=Path.Combine(folder,key.Replace('/','\\'));
                Port.Safe(file);
                if(count%10==0)progress(3+count*96/1056,"Checking project   "+count+" / 1056   "+a[2]);
                Require(Port.Regular(file) && Hash(file)==a[6],"Missing or changed file. "+key);
                ++count;
            }
            Require(count==1056 && names.Count==0,"Incomplete local project.");
        }
        return "Verified the manifest and all 1,056 local project files, including 22 distant badges. This checks the export only. In-game rendering is untested.";
    }

    public static string Build(string data,string game,string app,string destination,Action<int,string> progress){
        if(progress==null)progress=delegate(int n,string msg){};
        Port.Safe(app);Port.Safe(destination);game=TextureSetup.GameFolder(game);
        BadgeSetup.CheckClosed(new List<Port>(),new string[0]);
        Require(Port.Regular(app)&&Hash(app)==ToolHash,"Choose the bundled tools\\vicerpf.exe from Vice City Studio 0.7.0.");
        string names=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(app),@"..\data\names.txt"));
        Require(Port.Regular(names),"Vice City Studio's name list is missing.");
        string parent=Path.GetFullPath(destination);
        Require(!parent.StartsWith(game+"\\",StringComparison.OrdinalIgnoreCase) && !Port.CI.Equals(parent,game),"Choose a Studio project folder outside the game.");
        Require(new DriveInfo(Path.GetPathRoot(parent)).AvailableFreeSpace>4900000000L,"Allow at least 5 GB free in your Studio project folder.");
        string final=Path.Combine(parent,"VCRB26");
        Require(!Directory.Exists(final) && !File.Exists(final),"VCRB26 already exists. Your project was preserved. Choose another destination for a new build.");
        Directory.CreateDirectory(parent);
        string temp=Path.Combine(parent,".vcrb-"+Guid.NewGuid().ToString("N").Substring(0,12));
        string mod=Path.Combine(temp,"Project"),raw=Path.Combine(temp,"Source");
        Require(!Directory.Exists(temp) && temp.Length<114,"Choose a shorter local destination.");
        Directory.CreateDirectory(mod);Directory.CreateDirectory(raw);
        string result="";
        using(var packed=Package(data))
        using(var zip=new ZipArchive(packed,ZipArchiveMode.Read,false)){
            string[] rows;
            using(var reader=new StreamReader(zip.GetEntry("records.tsv").Open()))
                rows=reader.ReadToEnd().Split('\n');
            Require(rows.Length==1056,"Incomplete Studio catalog.");
            int count=0;
            foreach(string record in rows){
                string[] a=record.Split('\t');
                Require(a.Length==7 && !a[1].Contains("..") && !a[2].Contains(".."),"Invalid project record.");
                string name=(a[1]+"/"+a[2]).Replace('/','\\');
                if(count%5==0)progress(3+count*90/rows.Length,"Preparing 3D project   "+count+" / 1056   "+a[2]);
                Execute(app,game,names,"extract",a[1],"-o",raw,"-p",a[2]);
                string infile=Path.Combine(raw,name),outfile=Path.Combine(mod,name);
                Port.Safe(infile);Port.Safe(outfile);
                Require(Port.Regular(infile) && new FileInfo(infile).Length<67108864,"Missing or unsupported source "+a[2]);
                byte[] b=Apply(a,zip,File.ReadAllBytes(infile));
                Directory.CreateDirectory(Path.GetDirectoryName(outfile));
                using(var fs=new FileStream(outfile,FileMode.CreateNew,FileAccess.Write,FileShare.None))fs.Write(b,0,b.Length);
                Require(Hash(outfile)==a[6],"Project file failed the final check.");
                File.Delete(infile);
                ++count;
            }
            progress(95,"Verifying 1,056 project files with Vice City Studio...");
            Execute(app,game,names,"mod","init",mod,"--name","Vice City Real Badges 2.6","--version","2.6.0","--author","Viztay","--game",game);
            result=Execute(app,game,names,"mod","check",game,mod,"--mods",temp).Trim();
            Require(File.Exists(Path.Combine(mod,"vicerpf-mod.json"))&&result.Contains("1056 files: 0 errors"),"Studio validation was inconclusive. Keep the staging folder for inspection.");
        }
        Port.Safe(final);Directory.Move(mod,final);
        try{
            foreach(string dir in Directory.GetDirectories(raw,"*",SearchOption.AllDirectories).OrderByDescending(x=>x.Length))Directory.Delete(dir,false);
            Directory.Delete(raw,false);Directory.Delete(temp,false);
        }catch(IOException){}catch(UnauthorizedAccessException){}
        return "Local project validated. 1,056 files with zero errors." + (result.Contains("0 warnings")?"":" Review the loader warning in Studio.") +"\r\n"+final+"\r\nNo loader was installed in the test folder. Review in Vice City Studio before use. Do not share generated files.";
    }
}
}
