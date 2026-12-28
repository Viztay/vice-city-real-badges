// Vice City Real Badges 2.6 | Viztay
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Security.Cryptography;

namespace Viztay {
public sealed class BadgeSetup {
    public const string Script="VCRB_English.luau";
    const string Current="0cbb7e840d10488b5f265187a4f0d5fe52de8c136389b9d3180d00cd6550bd85";
    const string Visible="e46b3a0624179ecf2d2429a3b1d84c0cab1249d958006170b4872fbf1aec34e5";
    const string Release23="53934536c9ee6ba8e16058d472d4118f4e0899eccf06500d930f27e1ed4927e3";
    const string Release22="bf0c0e560419618534b520c0f707413f01acc04d3f8925dae4da7e753f973cf0";
    const string Previous="82d75b7537eae68f8ef377df87ed8606ad748b90a111bc4c8a1a8745b73a1827";
    readonly string data,game;
    readonly string[] selected,watch;
    readonly Action<int,string> progress;
    readonly bool textures;
    public BadgeSetup(string assets,string folder,string[] ports,bool useTextures,string[] runningCheck,Action<int,string> notify) {
        data=assets;game=folder;
        selected=(ports??new string[0]).Distinct(Port.CI).ToArray();
        watch=runningCheck??new string[0];
        textures=useTextures;
        progress=notify??delegate(int p,string t){};
    }
    static void Check(bool state,string text) {if(!state) throw new IOException(text);}
    static string Kind(byte[] bytes) {
        using (var alg=new SHA256CryptoServiceProvider()) {
            string sha=BitConverter.ToString(alg.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
            return sha=="aed72d97a3ae4d8df206ad81556986e60d1255c9cca262de405f9cb913f12ad1"?"2.5":sha=="37b5c89a3e2713d314ca7ba339684bbf7f8936bd64095c1f35ca8c4b73c9cd5b"?"2.5 visible":sha==Current?"2.6":sha==Visible?"2.6 visible":sha=="37978a04711390e5ab0a7762adb8b4aa9a3ce78b24196c7c5b2f8367b3b43d1c"?"2.4":sha=="c714adf9789bf44192a1b12bfdc0a62270cab6aa59e0e48b8d0bb2c39fb1c374"?"2.4 visible":sha==Release23?"2.3":sha==Release22?"2.2":sha==Previous?"2.1":"";
        }
    }
    static byte[] ReadOwned(string p) {
        Port.Safe(p);
        if(Directory.Exists(p))throw new IOException("Folder in place of a script.\n"+p);
        if(!File.Exists(p))return null;
        Check(Port.Regular(p) && new FileInfo(p).Length<262144,"Cannot verify this file. It was preserved.\n"+p);
        byte[] file=File.ReadAllBytes(p);
        Check(Kind(file)!="","A different VCRB_English.luau already exists. Your file was preserved.\n"+p);
        return file;
    }
    public static string State(Port p) {
        if((p.Modern || p.Direct) && !p.Ready && !File.Exists(p.Script))return "Requires VISE";
        try {
            var b=ReadOwned(p.Script);
            return b==null?"Not installed":("Installed "+Kind(b));
        }catch{return "Conflict";}
    }
    static byte[] Source(string dir) {
        var b=ReadOwned(Path.Combine(dir,Script));
        Check(b!=null && Kind(b)=="2.6","Missing or damaged English script. Extract a clean copy of the ZIP.");
        return b;
    }
    public static void CheckAssets(string dir) {TextureSetup.CheckData(dir);Source(dir);Studio.Check(dir);}
    static void WriteNew(string path,byte[] content) {
        string dir=Path.GetDirectoryName(path);
        Port.Safe(dir);
        Directory.CreateDirectory(dir);
        Port.Safe(dir);
        string temp=Path.Combine(dir,".vcrb-"+Guid.NewGuid().ToString("N")+".tmp");
        bool mine=false;
        try {
            using(var f=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                mine=true; f.Write(content,0,content.Length); f.Flush(true);
            }
            Check(ReadOwned(temp).SequenceEqual(content),"Could not verify the new script.");
            File.Move(temp,path); mine=false;
        } finally { if(mine && File.Exists(temp))File.Delete(temp); }
    }
    static void RemoveMatching(string path,byte[] expected) {
        var actual=ReadOwned(path);
        Check(actual!=null && actual.SequenceEqual(expected),"The script changed. It has been preserved.\n"+path);
        File.Delete(path);
    }
    public bool HideSharedPrefixes = true;
    static byte[] Profile(byte[] source,bool hide) {
        if(hide)return source;
        var utf8=new System.Text.UTF8Encoding(false,true);
        var visible=utf8.GetBytes(utf8.GetString(source).Replace("local hideShared = true","local hideShared = false"));
        Check(Kind(visible)=="2.6 visible","Alternate name profile did not pass verification.");
        return visible;
    }
    static void ReplaceOwned(string path,byte[] before,byte[] next) {
        var temp=Path.Combine(Path.GetDirectoryName(path),".vcrb-"+Guid.NewGuid().ToString("N")+".tmp");
        bool mine=false;
        try {
            WriteNew(temp,next);
            mine=true;
            var fresh=ReadOwned(path);
            Check(fresh!=null && fresh.SequenceEqual(before),"The name script changed. It was preserved.");
            File.Replace(temp,path,null);
            mine=false;
        } finally { if(mine && File.Exists(temp))File.Delete(temp); }
    }
    static readonly Lazy<HashSet<uint>> Keys=new Lazy<HashSet<uint>>(delegate {
        var keys=new HashSet<uint>();
        foreach(string hex in "8777EE43 FDAEBF27 E8EE6CE3 2D6D913B 45D56ADA B98738F8 32F45821 D3D366B1 258C9364 08852855 CC8A305C C1E908D2 44546439 FEFD644F 17B17BF8 50A8BEE2 AB092C04 194C4397 E5BA6858 3DEE5EDA 3FC5D440 FF2CD77B D756460C EDD516C6 36F2D2CF AFBB2CA4 F3A5F200 7B8AB45F 00ABB0C0 C29F8F4E 16186345 0D4E5F4D 14D69010 17420102 440851D8 C189E231 28B67ACA 067BC037 3C4E2113 98F65A5E 68A5D1EF 0443B4F4 FA9D4065 4C3FFF49 04CE68AC 196F9418 E5B3ACA1 E0011FC7 E2234987 D2389392 9C669788 28EAB80F 462FE277 0BBA2261 4EE74355 D7278283 6882FA73 794CB30C 25676EAF 3A196CEA E43C11E5 3944D5A0 7836CE2F CB84DF29 734C5E50 817AFAAD 9628879C 1677CBB9 D7C7B446 EDB3AEBD 7EAAC5F4 4DC079D7 70CB15B3 EA6A047F 00E83C17 23CA25F2 E3788BB1 F55D2F7A AC33179C 34DD8AA1 BB78956A 1B8165D3 F38C4245 F8C2E0E7 CE0B9F22 2A083060 26321E67 57A536C6 63171D46 81634188 A5325278 49863E9C 8A6354B8 36848602 ED7EADA4 E1B7C320 4E393796 16C43D15 91CA96EE 4B70D427 E550775B 615872F5 D80F4A44 E9805550 D3BE5F0C 831A21D5 59E0FBF3 20FE4623 BB6B404F 8A7C7AC3 A4D99B7D 52DB01E0 B802DD46 D77E5276 39DD8BB8 B9AB1496 A4A4E453 457926D1 F26CEFF9 4543B74D 2EF89E46 DDC0337E 5255A737 A774B5A6 CFF986EB FC878C91 4E4EFE36 AE679517 875550CE 2B7F9DE3 0AAA8B43 CFB3870C 5F1CDE43 A6A7128A A7EDE74D 2BD3B846 33F2DEA5 3ADB9758 39DA2754 CC891FEB B5D306A4 1044926F 3E3D1F59 02E19879 BA5334AC 31FF82BB 56D42971 1004EDA4 FD128DFD A42FC3A5 11CBC051 1635C007 78529595 AE2CC02A 56CDEE7D 62D848C4 FE77EAE6 8CF5CAE1 DCBE2E3F 070DA056 47BBCF2E 6F946279 8EF5E388 3D29CD2B B8E2AE18 DE05FB87 D757D97D 002BABD1 00EFB3CE 01519F03 02E02C1D 03D78E1A 04958E4B 04F3BBF0 05A4A086 07273A7A 0794A2F3 0A79F3CC 0AD3DE5F 0C6D2ED0 0D9F285D 0F6B1440 1009F931 125D62D4 13E7F8DA 13E8CB42 176B6781 182983EA 196C2053 1A3D59DD 1A9460CE 1AB936B5 1AF56593 1E29D964 1F12C572 21B14035 22050CBA 22D2BE42 232DA19A 2332B10F 24B34D8D 24CE6D0D 25405521 25B4B9EC 26A8DD4E 2949D15F 2A8BFA7C 2AA01198 2ADB8EA2 2C42E1C5 2C4CD136 2D545273 2D7AA234 2E82F914 2EF0B157 30B83C28 315B509A 360A3663 36FBBD2B 37526505 382D92B7 38B0FA0D 39765D5C 39A13708 3AF51647 3DB8889A 3EC2313D 42910C28 43F1D7E8 44196C58 44FC364E 4567AB75 476DDB38 4894D561 48BF8226 4B0A8E93 4F90B50D 543E4719 55216069 569FB1C7 581BC633 58B6BBAA 5BD64063 5D28091B 60BBFFAF 61C839A8 6262A91E 62A81B50 63B8805A 64B018B5 64BBF62F 6520B92A 653FCCA9 667D0C36 68141703 68BE683D 6A4449A6 6AB23E6C 6C2BDC21 6C72BFB8 6C96B42C 6D9E413B 6E665ECF 6F77D629 729A76FE 74E900D6 75254F68 7737E70B 775B729A 780A94AF 78E22BB0 79E49649 7A60A59D 7AE06D5E 7B29426E 7D34F7FD 7E5A811A 7FCE9F46 8006F112 8053560D 82578848 832D816C 86DA4ECE 87881428 8B58BFEF 8B6CCF05 8B80361F 8C81A736 8D8D4E37 8E1E525F 8EA76150 91AA392F 91B675B1 93172C90 934A9470 93CE7A63 95232555 98952249 9A21708C 9B2A43F1 9C5545C3 A16B8DAD A28F5649 A3D5D25F A440C8FC A5124652 A5B4D110 A7795BF5 A815AEAD AA04CA1B AA84C049 AA9D4987 AB03C968 AB74FB7E ABBF56DC AC03A3D8 AC6D0503 AD6841A4 AE5589AF AE9B5D13 AF6BDA09 AFD6A98F AFDBAF06 B06635E3 B0985881 B304CC86 B41A0090 B4AE0285 B5284392 B621BB11 B71CBC3B B746B54D B7E993A4 BBA84B85 BDFA58ED BF18F3F3 C089CE72 C1154DE3 C1D11AFE C2F208EC C35FE33B C3644CBE C3AF42E9 C48E95BE C49DDACD C5B0F5B4 C66A58A5 CA01C28C CA3AACE3 CCB8D69C CE9276A1 CEB2100D CED624DA D237D00E D3E08B82 D4569B5A D858AB9A D8B94E26 DA0BD96D DA589323 DA77110C DAFD6E67 DB32E778 DF04B729 DF9D1E88 E2BAB2E4 E417604B E45CDD23 E69BAC05 E887C3B6 E8CB8702 E9BFB74A E9CA2331 EA84C752 EFB7D88F F1E183E3 F3575FF2 F61364C4 F66762D6 F8B250DA F8FC087D F9529437 FA954786 FDE424E7 FEF27923 2283966D 2C051A39 377360E3 388872FF 3D60C83D 4FB08E27 55176180 59489036 60BC6183 60D20B39 700921DC 705B85BD 75D5817E 9257F5D5 928D8F43 9E9CFC9D 9F5DEAEA A449DAD3 A5EA3D46 AD7B0D61 BC06A36A CFBB35AA D425FE2C E70FDAE9 F6776436 F6CC87D3 FBCEA1B7 025F4E84 0284BF88 07935274 0881C14E 09F8D750 190A0949 2CE8C1E0 2D22FA8D 3A96D083 3D3FA7D9 3EEB5437 4135760F 451F9125 46E6CA25 4AA25307 542676C6 55CA9055 5BAB7D3F 5C6DB91F 5D8D764D 629D02CC 636B832E 667E1AD0 69F6929E 742044F6 7632B9C2 7A64F672 850EB5A6 866FC728 909C7668 91CBDDAA 981CF7EA 98653EB9 A0ABD19C A2E8FF9E A4C91100 A6818353 AA3B9841 B1377CD4 B3B4BC71 B53451E9 CDA6A1A1 D44CF553 E74AD09B E8162FA5 ED00EFBA F58270E3 F703A778 FA83B7DA FB7F4F4B FF93B502 3D9CC777 43F665B1 555CBC21 5E278718 64A6746F 705F9089 737DAEC2 844F38F7 8E3131D9 A0BE9A09 ACD7918C C1F2E09D C33EC64C E2640AF2".Split(' '))keys.Add(Convert.ToUInt32(hex,16));
        return keys;
    });
    static string OtherMods(Port p) {
        if(!Directory.Exists(p.Scripts))return "";
        try {
            var adjacent=new List<string>();
            foreach(string path in Directory.EnumerateFiles(p.Scripts,"*.luau").Take(128)) {
                if(Port.CI.Equals(path,p.Script)||!Port.Regular(path)||new FileInfo(path).Length>1048576)continue;
                string text=File.ReadAllText(path);
                if(text.IndexOf("text_override",StringComparison.Ordinal)<0)continue;
                foreach(System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text,@"\b0[xX]([0-9a-fA-F]{1,8})\b")){
                    if(!Keys.Value.Contains(Convert.ToUInt32(m.Groups[1].Value,16)))continue;
                    adjacent.Add(Path.GetFileName(path));break;
                }
            }
            if(adjacent.Count>0)return " / Possible label overlap: "+String.Join(", ",adjacent.Take(4));
            return "";
        } catch {return " / Could not check nearby text scripts";}
    }

    internal static void CheckClosed(IEnumerable<Port> chosen,string[] more) {
        var names=new HashSet<string>(more,Port.CI);
        foreach(var p in chosen)foreach(var n in p.Processes)names.Add(n);
        foreach(var name in new[]{"suspect-native","suspect-classic","victory-suspect","game_scarlett_master","victory","vodka","revictory","larp","vesper","bandaid","lmb","xmem","xmem-win"})names.Add(name);
        string running=null;
        foreach(var proc in System.Diagnostics.Process.GetProcesses()) {
            using(proc) {
                try {if(names.Contains(proc.ProcessName))running=proc.ProcessName;}catch{}
            }
        }
        Check(running==null,"Close the game and its launcher first.\nStill running: "+running+".exe");
    }
    string Operate(string action) {
        bool verify=action=="Verify",install=action=="Install",restore=action=="Restore";
        Check(verify||install||restore,"Unknown operation.");
        Check(textures||selected.Length>0,"Select textures or at least one port.");
        var ports=selected.Select(f=>new Port(f)).GroupBy(p=>p.Folder,Port.CI).Select(g=>g.First()).ToList();
        if(!verify)CheckClosed(ports,watch.Concat(new[]{"suspect-launcher","victory-suspect-launcher"}).ToArray());
        var original=new Dictionary<string,byte[]>(Port.CI);
        var changed=new List<Port>();
        var report=new List<string>();
        var src=install && ports.Count>0?Profile(Source(data),HideSharedPrefixes):null;
        progress(1,"Checking selected ports and folders...");
        foreach(var p in ports) {
            if(install) Check(p.Ready,p.Name+" - "+p.Status+"\n"+p.Folder);
            var before=ReadOwned(p.Script);
            original.Add(p.Folder,before);
            if(install && before==null && Directory.Exists(p.Scripts)) {
                Check(Directory.GetFiles(p.Scripts,"*.luau").Length<32 && Directory.GetFileSystemEntries(p.Scripts).Length<128,
                    "Check the number of active scripts in "+p.Scripts+". The default script limit has been reached.");
            }
        }
        var tex=textures?new TextureSetup(data,game,progress):null;
        string backup=textures?Path.Combine(TextureSetup.GameFolder(game),TextureSetup.Backup):"";
        bool existing=textures && Directory.Exists(backup);
        if(install && textures)TextureSetup.CheckData(data);
        try {
            foreach(var p in ports) {
                byte[] before=original[p.Folder];
                string state=before!=null?"Verified "+Kind(before):"Not installed";
                if(install && before==null) {
                    WriteNew(p.Script,src);
                    changed.Add(p);
                    Check(ReadOwned(p.Script).SequenceEqual(src),"Failed to verify the installed script.");
                    state="Installed "+Kind(src);
                } else if(install && !before.SequenceEqual(src)) {
                    ReplaceOwned(p.Script,before,src);
                    changed.Add(p);
                    Check(ReadOwned(p.Script).SequenceEqual(src),"Failed to verify the updated script.");
                    state="Updated "+Kind(before)+" to "+Kind(src);
                } else if(install) state="Reused "+Kind(before);
                if(verify && before!=null && !Kind(before).StartsWith("2.6"))state+=" / Select Install to update names";
                if(verify && before!=null && Kind(before).StartsWith("2.6") && ((Kind(before)=="2.6")!=HideSharedPrefixes))state+=" / Select Install to switch prefixes";
                if(restore && before!=null) {
                    RemoveMatching(p.Script,before);
                    changed.Add(p);
                    state="Removed "+Kind(before);
                }
                if(verify && !p.Ready)state+=" / "+p.Status;
                if(!restore)state+=OtherMods(p);
                if(verify && p.LogStatus!="")state+=" / Last log "+p.LogStatus;
                if(p.Unconfirmed && !restore)state+=" / Check VISE version";
                report.Add(p.Name+"  -  "+state);
            }
            if(textures) {
                if(restore && !existing) report.Insert(0,tex.Run("Verify"));
                else report.Insert(0,tex.Run(action));
            }
        } catch(Exception failure) {
            var failed=new List<string>();
            changed.Reverse();
            foreach(var p in changed) {
                try {
                    if(install && original[p.Folder]!=null) ReplaceOwned(p.Script,src,original[p.Folder]);
                    else if(install) RemoveMatching(p.Script,src);
                    else WriteNew(p.Script,original[p.Folder]);
                } catch {failed.Add(p.Script);}
            }
            if(failed.Count>0)throw new IOException(failure.Message+"\nCheck these paths after rollback:\n"+String.Join("\n",failed));
            throw;
        }
        return String.Join("\r\n",report);
    }
    public string Run(string action) {
        using(var mutex=new Mutex(false,@"Local\ViztayVcrbNames21")) {
            bool locked=false;
            try {
                try {locked=mutex.WaitOne(0);}catch(AbandonedMutexException){locked=true;}
                Check(locked,"Another copy of setup is busy. Wait for it to finish.");
                return Operate(action);
            }finally{if(locked)mutex.ReleaseMutex();}
        }
    }
}
}
