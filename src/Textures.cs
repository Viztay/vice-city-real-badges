// Vice City Real Badges 2.6 | 3D Badge Restoration | Viztay
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace Viztay {
public sealed class TextureSetup {
    public const string Backup = ".vcrb-2.1-backup";
    const string Marker = "VCRB-2.1-textures.txt";
    const string MarkerText = "Vice City Real Badges 2.1 - backups. Keep this folder. Use Install.bat to restore.";
    const string PackageHash = "d66bad22ec465f3435cd653b22fc545a9dcd15269500705a1edb3588a8f5b682";
    const string Subdir = @"data\ttdb\vehicles";
    const long Required = 2100000000L;
    static readonly string[] Names = { "ttdb_vehicles.ttpf", "ttdb_vehicles_loose_0_1.ttpf", "ttdb_vehicles_loose_1_1.ttpf" };
    static readonly long[] Lengths = { 195418624L, 838474496L, 890206208L };
    static readonly int[] Counts = { 211, 189, 201 };
    static readonly string[] Clean = {
        "02add8dc1c4f8f485ef8abc5b4480b746e24fa4a546eb488ec37ff1b4d3c4e34",
        "0e90a8dbda5e32fb6c47a4ecabf821451a59abd349755c8030c380d4a9e9f834",
        "a3aae83237fedd1f7c32e8ab2adc8bf9a87d8b019a2242c5181547714b00f8cc"
    };
    static readonly string[] Updated = {
        "bb4d2c391a1ef82400fbc4a8cfece694ea7cbb62e46130ff1211010af61bab74",
        "75743a137580bf9fe7ef42880bd27a18f30abfe4f3a429107af0ceebb9e0e75e",
        "2c6d1c2e88b2a9d791d9eaa92d7ec965ee0b0188c0d791417371b6f02c039518"
    };
    static readonly string[] Prior25 = {
        "fce2a6d99dc1d9f19d0e8d394aded308b32b1191bc0a7a6b2344bbc70649cfaa",
        "75743a137580bf9fe7ef42880bd27a18f30abfe4f3a429107af0ceebb9e0e75e",
        "abd43526cdf4301847b1ee8c0169fc3e33f5bf93e536770f42a19afd728b928c"
    };
    static readonly string[] Prior24 = {
        "2a4205037de88ae173930c823d777b99e83ee81a234e693f6b1d8df17068f814",
        "75743a137580bf9fe7ef42880bd27a18f30abfe4f3a429107af0ceebb9e0e75e",
        "abd43526cdf4301847b1ee8c0169fc3e33f5bf93e536770f42a19afd728b928c"
    };
    static readonly string[] Rev23 = {
        "19dece7b86d18fbed27ddf45d487e7b687bad6387be07a76071f42aa75083589",
        "ff1e467367d4c9a622a4d444756641dd21dc4a9258d0bc3f26020c7e2a66dbac",
        "3d0697c789a1d25b163dcd321211d906659d2f66546bab9e66570cac7095340c"
    };
    static readonly string[] Prior23 = {
        "6a5456736139956d185b39dae3ca6f07a31830db611c42997252c0c4bb43a9b0",
        "ff1e467367d4c9a622a4d444756641dd21dc4a9258d0bc3f26020c7e2a66dbac",
        "335a97c695bbd944de1b351cc55d54b6046e7be867b04fbcebb419a858cc12a6"
    };
    static readonly string[] Legacy = {
        "a95f3e54bcf2e1809c477f575118f63f21587b66385514029901b7a12c4ff0fd",
        "ff1e467367d4c9a622a4d444756641dd21dc4a9258d0bc3f26020c7e2a66dbac",
        "97bcbd0a821db4c1b007083eb4bbfee6a4ef56ad2effe2129d636baab5f3e06c"
    };
    readonly string root, dir, save, marker, package;
    readonly Action<int,string> progress;
    public TextureSetup(string data, string game, Action<int,string> notify) {
        package = Path.Combine(data, "Badges.vcrb");
        root = GameFolder(game);
        dir = Path.Combine(root, Subdir);
        save = Path.Combine(root, Backup);
        marker = Path.Combine(save, Marker);
        progress = notify ?? delegate(int p, string s) {};
    }
    static void Check(bool state, string error) { if (!state) throw new IOException(error); }
    static void Plain(string p) {
        try {
            var a = File.GetAttributes(p);
            Check((a & FileAttributes.ReparsePoint) == 0, "A linked file or folder was found. Choose a local game folder.\n" + p);
        } catch (FileNotFoundException) {} catch (DirectoryNotFoundException) {}
    }
    public static string GameFolder(string raw) {
        Check(!String.IsNullOrWhiteSpace(raw), "Choose the game folder containing data\\ttdb\\vehicles.");
        string s = raw.Trim().Trim('"');
        Check(s.Length >= 3 && s[1] == ':' && (s[2] == '\\' || s[2] == '/'), "Choose a full local folder path.");
        s = Path.GetFullPath(s);
        if (s.Length > 3) s = s.TrimEnd('\\');
        if (s.EndsWith("\\" + Subdir, StringComparison.OrdinalIgnoreCase))
            s = Directory.GetParent(s).Parent.Parent.FullName;
        Check(Directory.Exists(Path.Combine(s, Subdir)), "Select the game folder containing data\\ttdb\\vehicles, or the vehicles folder itself.");
        Check(s.Length < 185, "This path is too long. Use a shorter local game folder path.");
        for (DirectoryInfo d = new DirectoryInfo(Path.Combine(s, Subdir)); d != null; d = d.Parent)
            Plain(d.FullName);
        return s;
    }
    string Live(int i) { return Path.Combine(dir, Names[i]); }
    string Old(int i) { return Path.Combine(save, Names[i]+".original"); }
    string Temp(int i) { return Path.Combine(save, Names[i]+".new"); }
    static string Hash(Stream f) {
        using (var alg = new SHA256CryptoServiceProvider()) {
            f.Position = 0;
            return BitConverter.ToString(alg.ComputeHash(f)).Replace("-", "").ToLowerInvariant();
        }
    }
    static string Identity(string path, int i) {
        Plain(path);
        Check(!Directory.Exists(path), "A folder is in the way.\n" + path);
        if (!File.Exists(path)) return "";
        using (var f = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read)) {
            Check(f.Length == Lengths[i], "Unexpected file size. This edition requires the original Xbox 1.0.2.1 texture files.\n" + path);
            return Hash(f);
        }
    }
    // The release ZIP has one file. The repository has three binary parts
    // small enough for a web upload. Verify the same exact bytes in both cases.
    static Stream OpenPackage(string path) {
        if (File.Exists(path)) return File.OpenRead(path);
        const int length = 52897197;
        const int chunk = 18 * 1024 * 1024;
        byte[] all = new byte[length];
        int offset = 0;
        for (int i = 1; i <= 3; i++) {
            string part = path + ".00" + i.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Plain(part);
            int expected = Math.Min(length - offset, chunk);
            Check(File.Exists(part), "Texture data missing. Extract the entire release ZIP, including the Data folder.");
            using (var file = File.OpenRead(part)) {
                Check(file.Length == expected, "Unexpected texture part size. Extract a clean copy of the ZIP.");
                for (int left = expected; left > 0;) {
                    int n = file.Read(all, offset, left);
                    Check(n > 0, "Incomplete texture data.");
                    left -= n;
                    offset += n;
                }
            }
        }
        Check(offset == length, "Incomplete texture data.");
        return new MemoryStream(all, false);
    }
    static void ValidatePackage(Stream f) {
        Check(f.Length == 52897197L && Hash(f) == PackageHash, "Badges.vcrb does not match this release. Extract a clean copy of the ZIP.");
        f.Position = 0;
    }
    public static void CheckData(string data) {
        using (var f = OpenPackage(Path.Combine(data, "Badges.vcrb"))) ValidatePackage(f);
    }
    void CheckSave() {
        Plain(save); Plain(marker);
        Check(Directory.Exists(save) && File.Exists(marker) && new FileInfo(marker).Length < 512 &&
              File.ReadAllText(marker) == MarkerText, "Backup folder not recognized. Keep its contents and check the selected game folder.");
        for (int i = 0; i < 3; i++) { Plain(Old(i)); Plain(Temp(i)); Plain(Previous(i)); }
    }
    void Prepare(BinaryReader r, int i, bool upgrade=false) {
        int count = r.ReadInt32();
        Check(count == Counts[i], "Texture count mismatch.");
        bool created = false;
        try {
            using (var src = File.Open(upgrade?Old(i):Live(i),FileMode.Open,FileAccess.Read,FileShare.Read))
            using (var dst = new FileStream(Temp(i),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)) {
                created = true;
                src.CopyTo(dst,1048576);
                long end = 0;
                for (int j = 0; j < count; ++j) {
                    int off = r.ReadInt32(), len = r.ReadInt32();
                    Check(off >= end && len > 0 && len <= 2097152 && (long)off + len <= Lengths[i], "Invalid texture range.");
                    end = (long)off + len;
                    byte[] delta = r.ReadBytes(len);
                    Check(delta.Length == len, "Incomplete texture package.");
                    byte[] block = new byte[len];
                    dst.Position = off;
                    int done = 0;
                    while (done < len) {
                        int n = dst.Read(block,done,len-done);
                        Check(n > 0, "Incomplete vehicle texture file.");
                        done += n;
                    }
                    for (int k = 0; k < len; ++k) block[k] ^= delta[k];
                    dst.Position = off;
                    dst.Write(block,0,len);
                }
                dst.Flush(true);
                Check(Hash(dst) == Updated[i], "The prepared file failed verification.\n" + Names[i]);
            }
        } catch {
            if (created) File.Delete(Temp(i));
            throw;
        }
    }
    static bool OwnedTexture(string hash, int i) {
        return hash == Updated[i] || hash == Prior25[i] || hash == Prior24[i] || hash == Legacy[i] || hash == Prior23[i] || hash == Rev23[i];
    }
    string Inspect() {
        Plain(save);
        bool has = Directory.Exists(save);
        if (has) {
            CheckSave();
            for(int i=0;i<3;i++) Check(!File.Exists(Temp(i)) && !File.Exists(Previous(i)), "Pending texture update. Use Restore selected first.");
        }
        int clean = 0, patched = 0, legacy = 0, prior23 = 0, rev23 = 0, prior24 = 0, prior25 = 0;
        for (int i = 0; i < 3; i++) {
            progress(10+28*i,"Checking " + Names[i]);
            string current = Identity(Live(i),i);
            if (current == Clean[i]) clean++;
            else if (OwnedTexture(current,i)) {
                if (current == Updated[i]) patched++;
                if (current == Legacy[i]) legacy++;
                if (current == Prior23[i]) prior23++;
                if (current == Prior25[i]) prior25++;
                if (current == Prior24[i]) prior24++;
                if (current == Rev23[i]) rev23++;
                Check(has && Identity(Old(i),i) == Clean[i], "Modified textures found without a valid matching backup.\n" + Names[i]);
            } else if (current == "" && has && Identity(Old(i),i) == Clean[i])
                throw new IOException("An installation was interrupted. Choose Restore before playing.");
            else
                throw new IOException("Missing or different vehicle texture file.\n" + Names[i] + "\nCheck your game build and any other texture mods.");
        }
        if (!has && clean == 3) return "3 of 3 original files verified. Ready to install.";
        if (has && patched == 3) return "Installed. All 3 texture files and all 3 backups verified.";
        if (has && prior25 == 3) return "Earlier 2.5 textures verified. Select Install to update to 2.6.";
        if (has && prior24 == 3) return "Earlier 2.4 textures verified. Select Install to update to 2.6.";
        if (has && rev23 == 3) return "Earlier 2.3 Revision 2 textures verified. Select Install to update to 2.6.";
        if (has && prior23 == 3) return "Earlier 2.3 textures verified. Select Install to update to 2.6.";
        if (has && legacy == 3) return "2.1/2.2 textures verified. Select Install to update to 2.6.";
        throw new IOException("An installation or restore was interrupted. Choose Restore to recover the originals.");
    }
    string Previous(int i) { return Path.Combine(save,Names[i]+".previous"); }
    string Upgrade() {
        string state=Inspect();
        if (state.StartsWith("Installed.")) return "Textures reused. All 3 files and backups verified.";
        Check(state.StartsWith("Earlier ")||state.StartsWith("2.1/2.2 "),state);
        Check(new DriveInfo(Path.GetPathRoot(root)).AvailableFreeSpace>=Required,"Free at least 2.1 GB before updating.");
        var prior=new string[3];
        for(int i=0;i<3;i++){
            Check(Identity(Temp(i),i)=="" && Identity(Previous(i),i)=="","Staged files found. Use Restore selected before installing.");
            prior[i]=Identity(Live(i),i);
            Check(OwnedTexture(prior[i],i),"A file changed before the upgrade.");
        }
        int swapped=0;
        try {
            using(var f=OpenPackage(package))
            using(var br=new BinaryReader(f)){
                ValidatePackage(f);
                Check(System.Text.Encoding.ASCII.GetString(br.ReadBytes(8))=="VCRB2101","Wrong texture package.");
                for(int i=0;i<3;i++){
                    progress(24+12*i,"Building 2.6 from the original backup "+(i+1)+" of 3");
                    Prepare(br,i,true);
                }
                Check(f.Position==f.Length,"Unexpected bytes in the texture package.");
            }
            for(int i=0;i<3;i++){
                progress(65+6*i,"Updating "+Names[i]);
                Check(Identity(Live(i),i)==prior[i] && Identity(Previous(i),i)=="","Texture state changed. Upgrade stopped.");
                File.Replace(Temp(i),Live(i),Previous(i));
                swapped++;
            }
            for(int i=0;i<3;i++){
                progress(84+5*i,"Verifying 2.6 and original backup "+(i+1)+" of 3");
                Check(Identity(Live(i),i)==Updated[i] && Identity(Old(i),i)==Clean[i] &&
                    Identity(Previous(i),i)==prior[i],"Upgrade verification failed.");
            }
        } catch(Exception problem){
            try {
                for(int i=swapped-1;i>=0;i--){
                    Check(Identity(Live(i),i)==Updated[i] && Identity(Previous(i),i)==prior[i],"A file changed. Keep all backup files.");
                    File.Replace(Previous(i),Live(i),null);
                }
                for(int i=0;i<3;i++){
                    Check(Identity(Live(i),i)==prior[i],"Old version could not be verified.");
                    if(Identity(Temp(i),i)==Updated[i]) File.Delete(Temp(i));
                }
            } catch(Exception recover){
                throw new IOException("Keep the backup and use Restore selected.\n"+problem.Message+"\n"+recover.Message);
            }
            throw new IOException("Upgrade stopped. The previous textures are intact.\n"+problem.Message);
        }
        for(int i=0;i<3;i++){
            try {
                if(Identity(Previous(i),i)!=prior[i])return "Updated to 2.6. Keep the backup and review the previous files.";
                File.Delete(Previous(i));
            } catch {return "Updated to 2.6. Temporary files remain in the backup folder. Keep the folder intact.";}
        }
        return "Updated to 2.6. All 3 files and original backups verified.";
    }

    string Revert() {
        CheckSave();
        bool[] change = new bool[3];
        for (int i = 0; i < 3; i++) {
            progress(5+13*i,"Checking backup " + (i+1) + " of 3");
            string live = Identity(Live(i),i), old = Identity(Old(i),i), pending = Identity(Temp(i),i);
            string prev=Identity(Previous(i),i);
            Check(prev=="" || OwnedTexture(prev,i),"Unexpected prior file. Keep the backup and inspect "+Previous(i));
            bool original = (live == Clean[i] && old == "");
            bool moved = (old == Clean[i] && (OwnedTexture(live,i) || live == ""));
            Check(original || moved, "Restore stopped. A file or its backup is missing or has changed.\n" + Names[i] + "\nKeep the backup folder.");
            Check(pending == "" || (OwnedTexture(pending,i) && !OwnedTexture(live,i)), "Unrecognized staged file. Keep the backup and inspect " + Temp(i));
            change[i] = moved;
        }
        for (int i = 2; i >= 0; --i) {
            if (!change[i]) continue;
            progress(50+7*(2-i),"Restoring " + Names[i]);
            if (File.Exists(Live(i))) {
                Check(OwnedTexture(Identity(Live(i),i),i), "A texture file changed during restore.");
                File.Move(Live(i),Temp(i));
            }
            try { File.Move(Old(i),Live(i)); }
            catch {
                if (!File.Exists(Live(i)) && File.Exists(Temp(i))) File.Move(Temp(i),Live(i));
                throw;
            }
        }
        for (int i = 0; i < 3; ++i) {
            progress(73+7*i,"Verifying restored file " + (i+1) + " of 3");
            Check(Identity(Live(i),i) == Clean[i], "Please keep the backup folder. Verification of the restored file failed.");
        }
        for (int i = 0; i < 3; ++i) {
            if (File.Exists(Previous(i))) {
                Check(OwnedTexture(Identity(Previous(i),i),i),"A prior file changed. Keep the backup.");
                File.Delete(Previous(i));
            }
            if (File.Exists(Temp(i))) {
                Check(OwnedTexture(Identity(Temp(i),i),i), "A staged file changed. Please inspect " + Temp(i));
                File.Delete(Temp(i));
            }
        }
        File.Delete(marker);
        if (Directory.GetFileSystemEntries(save).Length == 0) Directory.Delete(save);
        return "Restored and verified all 3 original files.";
    }
    string Apply() {
        Plain(save);
        Check(!Directory.Exists(save) && !File.Exists(save), "Backup found. Use Verify or Restore before installing.");
        Check(new DriveInfo(Path.GetPathRoot(root)).AvailableFreeSpace >= Required, "Free at least 2.1 GB on the game drive.");
        for (int i = 0; i < 3; ++i) {
            progress(3+7*i, "Checking original " + Names[i]);
            Check(Identity(Live(i),i) == Clean[i], "Unrecognized or missing texture file.\n" + Names[i] + "\nUse a clean Xbox 1.0.2.1 texture set.");
        }
        using (var stream = OpenPackage(package))
        using (var r = new BinaryReader(stream)) {
            ValidatePackage(stream);
            Check(System.Text.Encoding.ASCII.GetString(r.ReadBytes(8)) == "VCRB2101", "Unexpected package type.");
            Directory.CreateDirectory(save);
            Plain(save);
            using (var w = new StreamWriter(new FileStream(marker,FileMode.CreateNew,FileAccess.Write,FileShare.None))) w.Write(MarkerText);
            try {
                for (int i = 0; i < 3; ++i) {
                    progress(24+13*i, "Preparing verified copy " + (i+1) + " of 3");
                    Prepare(r,i);
                }
                Check(stream.Position == stream.Length, "Unexpected bytes in texture package.");
                for (int i = 0; i < 3; ++i) {
                    progress(65+6*i,"Saving original and installing " + Names[i]);
                    Check(Identity(Live(i),i) == Clean[i], "Original file changed during setup.");
                    File.Move(Live(i),Old(i));
                    File.Move(Temp(i),Live(i));
                }
                for (int i = 0; i < 3; i++) {
                    progress(84+5*i,"Verifying installation " + (i+1) + " of 3");
                    Check(Identity(Live(i),i) == Updated[i] && Identity(Old(i),i) == Clean[i], "Verification failed after installation.");
                }
            } catch (Exception problem) {
                try { Revert(); }
                catch (Exception rollback) {
                    throw new IOException("Setup stopped. Keep the backup folder. Close the game and use Restore.\n" + problem.Message + "\n" + rollback.Message);
                }
                throw new IOException("Setup stopped. The original files were restored.\n" + problem.Message);
            }
        }
        return "Installed. All 3 texture files and their backups passed verification.";
    }
    public string Run(string action) {
        using (var guard = new Mutex(false,@"Local\ViztayVcrbTextures21")) {
            bool locked = false;
            try {
                try { locked = guard.WaitOne(0); } catch (AbandonedMutexException) { locked = true; }
                Check(locked, "Another setup is already running. Wait for it to finish.");
                if (action == "Verify") return Inspect();
                if (action == "Install") return Directory.Exists(save)?Upgrade():Apply();
                if (action == "Restore") return Revert();
                throw new ArgumentException("Choose Install, Verify or Restore.");
            } finally { if (locked) guard.ReleaseMutex(); }
        }
    }
}


}
