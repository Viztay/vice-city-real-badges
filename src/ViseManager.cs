// Optional, user-initiated handoff to the official VISE Manager for Windows.
using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Diagnostics;

namespace Viztay {
internal static class ViseManager {
    internal const string Release = "https://github.com/letilav0/VISE/releases/tag/v1.2.0";
    const string Download = "https://github.com/letilav0/VISE/releases/download/v1.2.0/VISE-Manager-1.2.0-windows-x64.zip";
    const string ZipDigest = "eb2016852b25548f850b3aefe694fd9945f3a5209bbede6cb2fd3a00050d92b4";
    const string ExeDigest = "1b6dca69e91201164eee9375fb403ed4d34a0da4e5dab0bfe47c3b8f6f083644";
    const string Name = "VISE-Manager.exe";
    const int PackageBytes = 3127923, ManagerBytes = 7008768;

    static byte[] ReadPayload(Stream source, int expected, string hash) {
        byte[] bytes = new byte[expected];
        int offset = 0;
        while (offset < expected) {
            int n = source.Read(bytes, offset, expected-offset);
            if (n == 0) throw new InvalidDataException("Incomplete VISE Manager file.");
            offset += n;
        }
        if (source.ReadByte() != -1) throw new InvalidDataException("Unexpected VISE Manager file size.");
        using (var alg=SHA256.Create()) {
            string digest=BitConverter.ToString(alg.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
            if (digest!=hash) throw new InvalidDataException("VISE Manager failed SHA-256 verification. Nothing was launched.");
        }
        return bytes;
    }
    internal static byte[] Unpack(Stream zip) {
        byte[] checkedZip=ReadPayload(zip,PackageBytes,ZipDigest);
        using (var archive=new ZipArchive(new MemoryStream(checkedZip,false),ZipArchiveMode.Read)) {
            if (archive.Entries.Count!=1 || archive.Entries[0].FullName!=Name ||
                archive.Entries[0].Length!=ManagerBytes) throw new InvalidDataException("Unexpected VISE Manager archive.");
            using (var input=archive.Entries[0].Open()) return ReadPayload(input,ManagerBytes,ExeDigest);
        }
    }
    internal static byte[] Fetch() {
        // Use TLS 1.2 on legacy Framework defaults. Keep OS defaults on newer runtimes.
        if ((int)ServicePointManager.SecurityProtocol!=0)
            ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;
        var url=new Uri(Download);
        for (int attempt=0;attempt<4;attempt++) {
            if (url.Scheme!=Uri.UriSchemeHttps || !url.IsDefaultPort || url.UserInfo!="" ||
                (url.Host!="github.com" && url.Host!="release-assets.githubusercontent.com" &&
                 url.Host!="objects.githubusercontent.com"))
                throw new IOException("Unexpected redirect from the official VISE download.");
            var req=(HttpWebRequest)WebRequest.Create(url);
            req.AllowAutoRedirect=false;
            req.Timeout=25000;req.ReadWriteTimeout=25000;
            req.UserAgent="ViceCityRealBadges/2.6 (VISE Manager setup)";
            using (var response=(HttpWebResponse)req.GetResponse()) {
                int status=(int)response.StatusCode;
                if (status==301 || status==302 || status==303 || status==307 || status==308) {
                    var redirect=response.Headers["Location"];
                    if (String.IsNullOrEmpty(redirect)) break;
                    url=new Uri(url,redirect);
                    continue;
                }
                if (response.StatusCode!=HttpStatusCode.OK) break;
                using (var input=response.GetResponseStream()) return Unpack(input);
            }
        }
        throw new IOException("The official VISE Manager download is unavailable.");
    }
    static void CheckManager(string file) {
        Port.Safe(file);
        using(var input=File.OpenRead(file)) ReadPayload(input,ManagerBytes,ExeDigest);
    }
    internal static string Prepare(string root) {
        if(!Environment.Is64BitOperatingSystem)throw new IOException("VISE Manager requires 64-bit Windows.");
        string folder=Path.Combine(root,"Viztay","VCRB","VISE-Manager-1.2.0");
        string file=Path.Combine(folder,Name);
        Port.Safe(file);
        if (!File.Exists(file)) {
            byte[] binary=Fetch();
            Port.Safe(file);
            Directory.CreateDirectory(folder);
            Port.Safe(folder);
            string temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
            using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                output.Write(binary,0,binary.Length);
            }
            try {CheckManager(temp);File.Move(temp,file);}
            finally {if (File.Exists(temp)) File.Delete(temp);}
        }
        CheckManager(file);
        return file;
    }
    internal static void Open(string file) {
        Port.Safe(file);
        using(var check=File.Open(file,FileMode.Open,FileAccess.Read,FileShare.Read)) {
            ReadPayload(check,ManagerBytes,ExeDigest);
            using(var process=Process.Start(new ProcessStartInfo {
                FileName=file, WorkingDirectory=Path.GetDirectoryName(file),UseShellExecute=true
            })) {
                if(process==null) throw new IOException("Open VISE Manager manually from its official release.");
            }
        }
    }
}
}
