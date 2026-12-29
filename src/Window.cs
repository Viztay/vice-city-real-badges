// Vice City Real Badges 2.6 | Viztay
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Viztay {
public sealed class SetupWindow : Form {
    readonly string data;
    readonly Color ink=Color.FromArgb(21,34,52),muted=Color.FromArgb(59,79,103),light=Color.FromArgb(225,234,242);
    readonly ListView ports=new ListView();
    readonly ComboBox game=new ComboBox();
    readonly CheckBox names, textures, hide;
    readonly Button scan,add,all,browse,install,verify,restore,studio,checkProject,copy,vise;
    readonly ProgressBar bar=new ProgressBar();
    readonly TextBox status=new TextBox();
    readonly Label count,detail;
    readonly List<string> extra=new List<string>();
    bool busy,changing,managerPending,leftForManager;
    Label Line(Control parent,string text,int x,int y,int w,int h,float em,Color color,FontStyle style) {
        var label=new Label{Text=text,Location=new Point(x,y),Size=new Size(w,h),Font=new Font("Segoe UI",em,style),
            ForeColor=color,UseMnemonic=false,BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
        parent.Controls.Add(label);return label;
    }
    Button Make(string title,int x,int y,int width,int h,Color bg,Color fg) {
        var b=new Button{Text=title,Location=new Point(x,y),Size=new Size(width,h),BackColor=bg,ForeColor=fg,FlatStyle=FlatStyle.Flat,
            UseVisualStyleBackColor=false,Cursor=Cursors.Hand,Font=new Font("Segoe UI",9.6f,FontStyle.Bold)};
        b.FlatAppearance.BorderSize=0;Controls.Add(b);return b;
    }
    CheckBox Toggle(string title,int y) {
        var c=new CheckBox{Text=title,Location=new Point(24,y),Size=new Size(220,28),Checked=true,
            Font=new Font("Segoe UI",11,FontStyle.Bold),ForeColor=ink};
        Controls.Add(c);return c;
    }
    public SetupWindow(string assets,bool enableUpdates=true) {
        online=enableUpdates;
        preferences=online?UpdateSettings.Load():new UpdateSettings();
        interval.Tick+=delegate{
            if(!preferences.Manual && CanRefresh())Scan(true,true);
        };
        monitor.Tick+=delegate{CheckLocal();};
        FormClosed+=delegate{interval.Dispose();monitor.Dispose();};
        data=assets;
        SuspendLayout();
        Text="Vice City Real Badges 2.6 Stable - Multi-Port Edition  |  Viztay";
        Font=new Font("Segoe UI",10);AutoScaleMode=AutoScaleMode.None;
        ClientSize=new Size(806,700);
        AutoScroll=true; FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
        Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        BackColor=Color.FromArgb(246,249,252);
        var head=new Panel{BackColor=ink,Location=Point.Empty,Size=new Size(806,86)};Controls.Add(head);
        Line(head,"VIZTAY      /      2.6 STABLE      /      MULTI-PORT EDITION",22,7,500,24,9,Color.FromArgb(99,232,205),FontStyle.Bold);
        Line(head,"Vice City Real Badges",19,27,325,51,22,Color.White,FontStyle.Bold);
        Line(head,"XBOX  1.0.2.1",640,15,144,26,10,Color.FromArgb(235,240,246),FontStyle.Bold);
        updates=Make("Updates",634,42,146,31,light,ink);
        updates.Click+=delegate{ShowUpdates();};
        head.Controls.Add(updates);
        alerts=Line(head,"",352,26,252,50,9.3f,Color.FromArgb(99,232,205),FontStyle.Bold);
        alerts.BringToFront();
        alerts.Cursor=Cursors.Hand;
        alerts.Click+=delegate{if(updates.Enabled)ShowUpdates();};
        var stripe=new Panel{Bounds=new Rectangle(610,18,2,46),BackColor=Color.FromArgb(57,92,105)};head.Controls.Add(stripe);
        Line(this,"Detected ports",22,94,217,38,13,ink,FontStyle.Bold);
        names=Toggle("English names",272);
        all=Make("Select ready",443,99,108,33,light,ink);
        scan=Make("Rescan",561,99,88,33,light,ink);
        add=Make("Add folder...",659,99,122,33,light,ink);
        count=Line(this,"Searching ports...",247,103,188,28,9,muted,FontStyle.Regular);
        ports.Bounds=new Rectangle(25,140,756,104);ports.View=View.Details;
        ports.CheckBoxes=true;ports.FullRowSelect=true;ports.HideSelection=false;ports.MultiSelect=false;
        ports.BorderStyle=BorderStyle.FixedSingle;ports.ForeColor=ink;ports.ShowItemToolTips=true;
        ports.HeaderStyle=ColumnHeaderStyle.Nonclickable;ports.AccessibleName="Detected ports";
        ports.Columns.Add("Port / release",257);ports.Columns.Add("VISE",84);
        ports.Columns.Add("Support",181);ports.Columns.Add("English names",203);Controls.Add(ports);
        detail=Line(this,"",23,245,760,24,9,muted,FontStyle.Regular);
        Line(this,"Requires a compatible VISE host with Luau and Game UI.",246,272,387,28,9.2f,muted,FontStyle.Regular);
        vise=Make("Install VISE...",640,270,141,32,Color.FromArgb(21,62,81),Color.White);
        vise.AccessibleDescription="Get and open the official VISE Manager for supported Windows ports.";
        vise.Click+=delegate{OfferVise();};
        hide=Toggle("Hide shared prefixes",303);
        Line(this,"Hides 14 shared labels. This may also affect 27 other vehicles.",246,303,538,28,9.3f,muted,FontStyle.Regular);
        var sep=new Panel{Bounds=new Rectangle(25,338,756,1),BackColor=Color.FromArgb(205,219,229)};Controls.Add(sep);
        textures=Toggle("Badge textures",348);
        Line(this,"One game folder per run. All ports using that folder share the textures.",246,348,538,28,9.5f,muted,FontStyle.Regular);
        game.Bounds=new Rectangle(25,382,620,29);game.DropDownStyle=ComboBoxStyle.DropDown;
        game.AllowDrop=true;game.AccessibleName="Xbox 1.0.2.1 game folder";Controls.Add(game);
        browse=Make("Browse...",659,379,122,35,light,ink);
        Line(this,"Allow 2.1 GB for textures. Close the game and its launchers before making changes.",23,416,764,24,9.4f,muted,FontStyle.Regular);
        install=Make("Install / Update",25,451,244,43,Color.FromArgb(0,108,95),Color.White);
        verify=Make("Verify files",281,451,244,43,ink,Color.White);
        restore=Make("Restore selected",537,451,244,43,light,ink);
        var panel=new Panel{Bounds=new Rectangle(25,508,756,63),BackColor=Color.FromArgb(226,237,245)};
        Line(panel,"3D project",13,3,200,26,10,ink,FontStyle.Bold);
        Line(panel,"Private export for Vice City Studio 0.7.0",13,26,339,26,9,muted,FontStyle.Regular);
        studio=Make("Build project...",370,521,198,36,Color.FromArgb(21,62,81),Color.White);
        checkProject=Make("Verify project...",580,521,189,36,Color.White,ink);
        panel.Controls.Add(studio);studio.Location=new Point(345,13);
        panel.Controls.Add(checkProject);checkProject.Location=new Point(555,13);
        Controls.Add(panel);
        studio.Click+=delegate{BuildLocal();};
        checkProject.Click+=delegate{ReviewProject();};
        bar.Bounds=new Rectangle(25,584,756,7);Controls.Add(bar);
        copy=Make("Copy result",655,605,126,33,light,ink);
        copy.Click+=delegate{
            try{if(status.Text.Length>0){Clipboard.SetText(status.Text);copy.Text="Copied";}}
            catch(Exception){copy.Text="Try again";}
        };
        status.TextChanged+=delegate{copy.Text="Copy result";};
        status.Bounds=new Rectangle(25,605,617,78);
        status.ReadOnly=true;status.Multiline=true;status.ScrollBars=ScrollBars.Vertical;
        status.BorderStyle=BorderStyle.None;status.BackColor=BackColor;status.ForeColor=ink;
        status.Font=new Font("Segoe UI",10);status.AccessibleName="Results";Controls.Add(status);
        ports.ItemCheck+=delegate(object sender,ItemCheckEventArgs e){
            if(changing || e.NewValue!=CheckState.Checked)return;
            var p=(Port)ports.Items[e.Index].Tag;
            if(!p.Ready && !File.Exists(p.Script)){
                e.NewValue=CheckState.Unchecked;
                status.Text="No compatible VISE host detected. Use Badge textures. Install VISE is optional for supported ports.";
            } else if(!names.Checked)names.Checked=true;
        };
        ports.ItemChecked+=delegate {if(!changing)RefreshState();};
        ports.DoubleClick+=delegate{
            if(!busy && ports.SelectedItems.Count==1) {
                var p=(Port)ports.SelectedItems[0].Tag;
                if(p.Game!="")game.Text=p.Game;
            }
        };
        ports.SelectedIndexChanged+=delegate{if(!changing)ShowPath();};
        names.CheckedChanged+=delegate {RefreshState();};
        textures.CheckedChanged+=delegate {RefreshState();};
        game.TextChanged+=delegate {if(!changing)RefreshState();};
        game.DragEnter+=delegate(object s,DragEventArgs e){if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
        game.DragDrop+=delegate(object s,DragEventArgs e){
            var files=e.Data.GetData(DataFormats.FileDrop) as string[];
            if(files!=null && files.Length==1 && Directory.Exists(files[0]))game.Text=files[0];
        };
        all.Click+=delegate {
            bool clear=all.Text=="Clear";
            changing=true;
            foreach(ListViewItem item in ports.Items){var p=(Port)item.Tag;item.Checked=!clear && p.Ready && !p.Unconfirmed && item.SubItems[3].Text!="Conflict";}
            changing=false;RefreshState();
        };
        browse.Click+=delegate {
            string f=Folder("Choose the game folder containing data\\ttdb\\vehicles",game.Text);
            if(f!=null)game.Text=f;
        };
        add.Click+=delegate {
            string f=Folder("Choose a port folder or a library. For a shared texture install, use Browse to select the game folder.","");
            if(f==null)return;
            if(!extra.Contains(f,Port.CI))extra.Add(f);
            Scan();
        };
        scan.Click+=delegate{Scan();};
        install.Click+=delegate{StartTask("Install");};
        verify.Click+=delegate{StartTask("Verify");};
        restore.Click+=delegate{StartTask("Restore");};
        FormClosing+=delegate(object s,FormClosingEventArgs e){if(busy && bar.Style!=ProgressBarStyle.Marquee){e.Cancel=true;System.Media.SystemSounds.Beep.Play();}};
        Deactivate+=delegate{if(managerPending)leftForManager=true;};
        Activated+=delegate{
            if(managerPending && leftForManager && !busy && !Disposing && !IsDisposed)Scan();
            else if(online && monitor.Enabled)CheckLocal();
        };
        Shown+=delegate{if(online){interval.Start();monitor.Start();}Scan();};
        ResumeLayout(true);
        verify.Select();
    }
    static string SuspectSummary(IEnumerable<Port> found) {
        var engines=found.Where(p=>p.Modern).ToList();
        if(engines.Count==0)return "";
        return String.Join("  /  ",engines.Select(p=>
            p.Name+" - "+
            (p.Ready && !p.Unconfirmed?"VISE ready":p.Status)).Distinct().ToArray());
    }
    readonly bool online;
    readonly Label alerts;
    readonly Timer monitor=new Timer{Interval=45000};
    string observed="";
    bool probing,scanning;
    bool CanRefresh(){
        return online && !busy && !checking && !waitingForVise && !Disposing && !IsDisposed &&
            (dashboard==null?Enabled:dashboard.Enabled);
    }
    void CheckLocal(){
        if(!CanRefresh() || probing || !IsHandleCreated || managerPending)return;
        var portsNow=Detected();
        if(portsNow.Length==0)return;
        string previous=observed;
        probing=true;
        var worker=new BackgroundWorker();
        worker.DoWork+=delegate(object sender,DoWorkEventArgs e){e.Result=Port.Stamp(portsNow);};
        worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
            worker.Dispose();probing=false;
            if(IsDisposed || Disposing || e.Error!=null || !CanRefresh() || previous!=observed)return;
            if(previous!=(string)e.Result)Scan(false,true);
        };
        worker.RunWorkerAsync();
    }
    readonly Button updates;
    readonly Timer interval=new Timer{Interval=30*60*1000};
    readonly UpdateSettings preferences;
    UpdateService releases=new UpdateService();
    bool checking,waitingForVise;
    Form dashboard;
    ListView table;
    Button refresh,getManager,source,page;
    Label checkedAt;
    Port[] Detected(){return ports.Items.Cast<ListViewItem>().Select(row=>(Port)row.Tag).ToArray();}
    string[] Projects(){
        return new[]{UpdateService.Vise,UpdateService.Suspect}
            .Concat(Detected().Select(p=>UpdateService.Source(p,preferences))).Where(UpdateService.Valid).Distinct(Port.CI).ToArray();
    }
    void Poll(bool force){
        if(!online || checking || busy)return;
        string[] repos=Projects();
        if(!force && (preferences.Manual || ((DateTime.Now-releases.Last).TotalMinutes<25 && repos.All(x=>releases.Found.ContainsKey(x))))) {
            PaintUpdates();return;
        }
        checking=true;
        PaintUpdates();
        var worker=new BackgroundWorker();
        worker.DoWork+=delegate(object sender,DoWorkEventArgs e){
            var result=new UpdateService();
            result.Query(repos);
            e.Result=result;
        };
        worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
            worker.Dispose();
            if(IsDisposed || Disposing)return;
            releases=e.Error==null?(UpdateService)e.Result:new UpdateService();
            checking=false;
            PaintUpdates();
            if(waitingForVise){waitingForVise=false;OfferVise(true);}
            else if(e.Error==null && Projects().Any(x=>!repos.Contains(x,Port.CI)))Poll(false);
        };
        worker.RunWorkerAsync();
    }
    UpdateRow Pick(){
        return table.SelectedItems.Count==1?(UpdateRow)table.SelectedItems[0].Tag:null;
    }
    void RowFocus(){
        var choice=Pick();
        page.Enabled=choice!=null && UpdateService.Valid(choice.Repo);
        source.Enabled=!checking && !scanning && choice!=null && choice.Target!=null && !choice.Target.Modern;
        checkedAt.Text=choice==null?"Select a component to see its source.":(choice.Repo==""?"Choose a repository for this port.":"github.com/"+choice.Repo)+
            (choice.Hint==""?"":"\r\n"+choice.Hint);
    }
    void PaintUpdates(){
        var rows=releases.Rows(Detected(),preferences);
        int n=rows.Count(x=>x.New);
        bool failed=rows.Any(x=>x.Status=="Unavailable");
        bool running=checking || scanning;
        var runtime=rows.First(x=>x.IsVise);
        bool hasVise=rows.Any(x=>x.New && x.IsVise);
        int other=rows.Count(x=>x.New && !x.IsVise);
        string notice=hasVise?"VISE "+runtime.Remote+" update available":
            runtime.Remote!="" && runtime.Status=="No VISE core detected"?"Get VISE "+runtime.Remote:"";
        string engines=other==1?"1 port update available":other>1?other+" port updates available":"";
        if(other==1){
            var row=rows.First(x=>x.New && !x.IsVise);
            if(row.Repo==UpdateService.Suspect && row.Label.Length<20)engines=row.Label+" "+row.Remote+" available";
        }
        alerts.Text=running?(scanning?"Reading installed versions...":"Checking stable releases..."):
            String.Join("\r\n",new[]{notice,engines,failed && n==0?"Some checks unavailable":""}
                .Where(x=>x!="").Take(2).ToArray());
        if(!running && alerts.Text=="" && n==0 && !failed && runtime.Remote!="" &&
            rows.Where(x=>x.IsVise).All(x=>x.Status=="Up to date"))
            alerts.Text="VISE "+runtime.Remote+" up to date";
        updates.Text=running?"Checking...":n>0?"Updates ("+n+")":failed?"Updates  !":"Updates";
        updates.BackColor=n>0?Color.FromArgb(99,232,205):light;
        updates.Enabled=!busy && !waitingForVise;
        vise.Enabled=!busy && !waitingForVise;
        vise.Text=hasVise?"Update VISE...":"Install VISE...";
        if(dashboard==null || dashboard.IsDisposed)return;
        refresh.Enabled=getManager.Enabled=!running;
        refresh.Text=running?"Checking...":"Check now";
        dashboard.Text="Updates  /  Vice City Real Badges 2.6.0.5"+(releases.Last==DateTime.MinValue?"":"  /  Checked "+releases.Last.ToString("HH:mm"));
        int i=table.SelectedIndices.Count==0?0:table.SelectedIndices[0];
        table.BeginUpdate();
        table.Items.Clear();
        foreach(var row in rows){
            var item=new ListViewItem(new[]{row.Label,row.Local==""?"-":row.Local,row.Remote==""?"-":row.Remote,row.Status});
            item.Tag=row;item.ToolTipText=row.Hint;
            item.ForeColor=row.New?Color.FromArgb(0,109,91):row.Status=="Unavailable"?Color.FromArgb(157,65,21):ink;
            if(row.New)item.BackColor=Color.FromArgb(227,249,242);
            table.Items.Add(item);
        }
        table.EndUpdate();
        table.Items[Math.Min(i,rows.Count-1)].Selected=true;
        RowFocus();
    }
    void Track(){
        var choice=Pick();
        if(choice==null || choice.Target==null || choice.Target.Modern)return;
        var p=choice.Target;
        using(var form=new Form{Text="Track a GitHub release",StartPosition=FormStartPosition.CenterParent,Font=Font,BackColor=BackColor,
                FormBorderStyle=FormBorderStyle.FixedDialog,ClientSize=new Size(493,278),MaximizeBox=false,MinimizeBox=false,Icon=Icon}){
            Line(form,p.Name,19,10,455,28,12,ink,FontStyle.Bold);
            Line(form,"Public GitHub project (owner/repository)",19,47,455,25,10,muted,FontStyle.Regular);
            var project=new TextBox{Bounds=new Rectangle(22,75,448,27),Text=choice.Repo};
            var local=new TextBox{Bounds=new Rectangle(22,139,448,27),Text=choice.Local,ReadOnly=p.PortVersion!=""};
            form.Controls.AddRange(new Control[]{project,local});
            Line(form,"Installed version, if unknown (optional, e.g. 1.3.2)",19,110,455,26,10,muted,FontStyle.Regular);
            Line(form,"Clear the project to restore automatic detection. Manual versions need editing after every port update.",19,170,452,46,9.3f,muted,FontStyle.Regular);
            var ok=Make("Save",339,227,131,34,ink,Color.White);
            form.Controls.Add(ok);form.AcceptButton=ok;
            ok.Click+=delegate{
                string repo=project.Text.Trim(),version=UpdateService.Numeric(local.Text);
                if(repo.StartsWith("https://github.com/",StringComparison.OrdinalIgnoreCase))repo=repo.Substring(19).TrimEnd('/');
                if(repo!="" && (!UpdateService.Valid(repo) || (version=="" && local.Text.Trim()!=""))){
                    MessageBox.Show(form,"Use owner/repository and a numeric version, or leave the version empty.");return;
                }
                var previous=preferences.Watches;
                preferences.Watches=previous.Where(x=>!Port.CI.Equals(x.Folder,p.PortRoot)).ToList();
                if(repo!="")preferences.Watches.Add(new Watch{Folder=p.PortRoot,Project=repo,Version=p.PortVersion==""?version:""});
                try{preferences.Save();form.DialogResult=DialogResult.OK;}
                catch(Exception ex){preferences.Watches=previous;MessageBox.Show(form,ex.Message);}
            };
            if(form.ShowDialog(dashboard)==DialogResult.OK){PaintUpdates();Poll(false);}
        }
    }
    void ShowUpdates(){
        if(busy)return;
        using(dashboard=new Form{StartPosition=FormStartPosition.CenterParent,Font=Font,BackColor=BackColor,
            FormBorderStyle=FormBorderStyle.FixedDialog,ClientSize=new Size(754,476),MaximizeBox=false,MinimizeBox=false,Icon=Icon}){
            var title=new Panel{Bounds=new Rectangle(0,0,754,73),BackColor=ink};
            dashboard.Controls.Add(title);
            Line(title,"Port and VISE updates",17,6,634,34,16,Color.White,FontStyle.Bold);
            Line(title,"Check now refreshes installed versions and stable GitHub releases.",19,39,710,26,10,Color.FromArgb(153,229,212),FontStyle.Regular);
            table=new ListView{Bounds=new Rectangle(21,93,712,203),FullRowSelect=true,MultiSelect=false,View=View.Details,HideSelection=false,
                HeaderStyle=ColumnHeaderStyle.Nonclickable,ShowItemToolTips=true,AccessibleName="Release versions"};
            table.Columns.Add("Component",271);table.Columns.Add("Local",113);table.Columns.Add("Latest",113);table.Columns.Add("Status",190);
            dashboard.Controls.Add(table);
            checkedAt=Line(dashboard,"",20,300,715,48,9,muted,FontStyle.Regular);
            var automatic=new CheckBox{Bounds=new Rectangle(23,353,704,26),Text="Check GitHub at startup and every 30 minutes while open",Checked=!preferences.Manual,ForeColor=ink};
            dashboard.Controls.Add(automatic);
            Line(dashboard,"Unavailable? Check your connection or GitHub request limit. Version checks do not confirm compatibility.",20,379,717,26,9,muted,FontStyle.Regular);
            refresh=Make("Check now",21,419,137,37,ink,Color.White);
            source=Make("Track port...",170,419,152,37,light,ink);
            page=Make("Release page",334,419,157,37,light,ink);
            getManager=Make("Get VISE Manager...",503,419,230,37,Color.FromArgb(0,108,95),Color.White);
            dashboard.Controls.AddRange(new Control[]{refresh,source,page,getManager});
            table.SelectedIndexChanged+=delegate{RowFocus();};
            refresh.Click+=delegate{if(!busy && !checking)Scan(true,true);};
            source.Click+=delegate{Track();};
            page.Click+=delegate{
                var row=Pick();
                if(row!=null && UpdateService.Valid(row.Repo))try{
                    System.Diagnostics.Process.Start("https://github.com/"+row.Repo+"/releases/latest");
                }catch(Exception ex){MessageBox.Show(dashboard,ex.Message);}
            };
            automatic.CheckedChanged+=delegate{
                if(preferences.Manual==!automatic.Checked)return;
                preferences.Manual=!automatic.Checked;
                try{preferences.Save();}
                catch(Exception ex){preferences.Manual=!preferences.Manual;automatic.Checked=!preferences.Manual;MessageBox.Show(dashboard,ex.Message);return;}
                if(automatic.Checked && CanRefresh())Scan(true,true);
            };
            getManager.DialogResult=DialogResult.OK;
            dashboard.Activated+=delegate{if(online)CheckLocal();};
            PaintUpdates();
            dashboard.Shown+=delegate{PaintUpdates();};
            bool request=dashboard.ShowDialog(this)==DialogResult.OK;
            if(request)BeginInvoke(new MethodInvoker(delegate{OfferVise();}));
        }
        dashboard=null;
    }
    void OfferVise(bool justChecked=false) {
        if(busy || !online)return;
        if(!justChecked && (checking || releases.Latest(UpdateService.Vise)==null || (DateTime.Now-releases.Last).TotalMinutes>=5)){
            waitingForVise=true;Poll(true);PaintUpdates();return;
        }
        ViseManager manager;
        try{manager=new ViseManager(releases.Latest(UpdateService.Vise));}
        catch(Exception ex){
            MessageBox.Show(this,ex.Message+"\r\nUse Updates > Check now or visit "+ViseManager.ReleasePage,
                "VISE Manager unavailable",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
        }
        string engines=SuspectSummary(Detected());
        string message="VISE Manager "+manager.Number+"  /  Windows x64\r\n\r\n"+
            (engines==""?"":"Suspect\r\n"+engines+"\r\n\r\n")+
            "Download, verify and open the official Manager from github.com/letilav0/VISE?\r\n\r\n"+
            "Close the game and its launcher. In Manager, select a recognized port and install or update VISE with Luau. "+
            "Return here for an automatic rescan. Do not force a custom install.\r\n\r\n"+
            "Classic support is unconfirmed. Native detection alone does not confirm script support. Badge textures work without VISE.";
        if(MessageBox.Show(this,message,"Install or update VISE with the official Manager",
            MessageBoxButtons.YesNo,MessageBoxIcon.Information,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        busy=true;RefreshState();bar.Style=ProgressBarStyle.Marquee;
        status.Text="Verifying VISE Manager "+manager.Number+" against the GitHub release and SHA256SUMS.txt...";
        var worker=new BackgroundWorker();
        worker.DoWork+=delegate(object sender,DoWorkEventArgs e) {
            e.Result=manager.Prepare(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
        };
        worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e) {
            worker.Dispose();
            if(IsDisposed || Disposing || !IsHandleCreated)return;
            bar.Style=ProgressBarStyle.Blocks;busy=false;RefreshState();
            try {
                if(e.Error!=null)throw e.Error;
                status.Text="Install VISE with Luau only on a recognized port. Return here for an automatic check or click Rescan.";
                managerPending=true;leftForManager=Form.ActiveForm!=this;
                ((ViseManager.Verified)e.Result).Open();
            } catch(Exception ex) {
                managerPending=leftForManager=false;
                status.Text="VISE Manager could not open. "+ex.GetBaseException().Message+"\r\nManual download: "+ViseManager.ReleasePage;
                MessageBox.Show(this,status.Text+"\r\n\r\nBadge textures are still available offline.",
                    "VISE Manager unavailable",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        };
        worker.RunWorkerAsync();
    }
    void ShowPath() {
        var it=ports.SelectedItems.Count==0?null:ports.SelectedItems[0];
        detail.Text=it==null?"Select a row to see its folder. Double-click to use its game path.":((Port)it.Tag).Folder;
    }
    string Folder(string title,string initial) {
        using(var d=new FolderBrowserDialog()){
            d.Description=title; d.ShowNewFolderButton=false;
            if(Directory.Exists(initial))d.SelectedPath=initial;
            return d.ShowDialog(this)==DialogResult.OK?d.SelectedPath:null;
        }
    }
    IEnumerable<Port> Selected(){return ports.CheckedItems.Cast<ListViewItem>().Select(row=>(Port)row.Tag);}
    void RefreshState() {
        var picks=Selected().ToArray();
        count.Text=ports.Items.Count+" found   /   "+(names.Checked?picks.Length:0)+" selected";
        bool valid=(!names.Checked || picks.Length>0) && (!textures.Checked || !String.IsNullOrWhiteSpace(game.Text)) && (names.Checked||textures.Checked);
        hide.Enabled=names.Checked && !busy;
        names.Enabled=textures.Enabled=scan.Enabled=add.Enabled=!busy;
        ports.Enabled=!busy;
        bool selectable=ports.Items.Cast<ListViewItem>().Any(item=>((Port)item.Tag).Ready || File.Exists(((Port)item.Tag).Script));
        names.Enabled=!busy && selectable;
        all.Enabled=!busy && names.Checked && selectable;
        checkProject.Enabled=copy.Enabled=!busy;
        updates.Enabled=vise.Enabled=!busy && !waitingForVise;
        game.Enabled=browse.Enabled=!busy;
        studio.Enabled=!busy && !String.IsNullOrWhiteSpace(game.Text);
        verify.Enabled=restore.Enabled=!busy && valid;
        install.Enabled=verify.Enabled && (!names.Checked || picks.All(p=>p.Ready));
        all.Visible=selectable;
        all.Text=ports.Items.Cast<ListViewItem>().Any(item=>!item.Checked && ((Port)item.Tag).Ready && !((Port)item.Tag).Unconfirmed && item.SubItems[3].Text!="Conflict")?"Select ready":"Clear";
        if(!busy) {
            bar.Value=0;
            if(!names.Checked && !textures.Checked)status.Text="Choose a component to install or use the independent 3D project tools.";
            else if(names.Checked && picks.Length==0)status.Text="Check a compatible port above or uncheck English names for a texture-only install.";
            else if(names.Checked && picks.Any(p=>!p.Ready))status.Text="Review the Support column. Uncheck unavailable ports before installing.";
            else if(textures.Checked && String.IsNullOrWhiteSpace(game.Text))status.Text="Choose your game folder. Setup looks for data\\ttdb\\vehicles.";
            else status.Text="Verify files is read-only. Install / Update applies the selected items. Build project exports models separately and does not install them.";
        }
    }
    static string ViseResult(IEnumerable<Port> found) {
        var list=found.ToList();
        int ready=list.Count(p=>p.Ready && !p.Unconfirmed);
        string hint;
        if(ready>0)hint=ready+" ready. Check the desired port and English names, then select Install / Update.";
        else if(list.Any(p=>p.Ready))hint="Confirm the VISE version before selecting English names.";
        else if(list.Count==0)hint="No port found. Use Add folder to locate the port, then Rescan.";
        else if(list.Any(p=>p.Status=="VISE load unverified"))hint="The latest Suspect log does not confirm the build and Luau together. Use textures only.";
        else if(list.Any(p=>p.Status=="Luau plugin missing"))hint="Luau is missing. Check the plugin in Manager, then Rescan.";
        else if(list.Any(p=>p.Status=="VISE disabled"))hint="VISE is disabled. Check your port settings, then Rescan.";
        else if(list.All(p=>p.Direct || p.Status=="Textures only" || p.Status=="Missing VISE core"))
            hint="No VISE core detected. Use textures only if Manager does not recognize your port.";
        else hint="No ready port. Check the Support column and use Rescan after any changes.";
        string engines=SuspectSummary(list);
        return "VISE check: "+(engines==""?"":engines+"\r\n")+hint+" No files changed.";
    }
    void Scan(bool forceRemote=false,bool passive=false) {
        if(busy)return;
        var roots=extra.ToArray();
        var tracked=preferences.Watches.Select(x=>x.Folder).ToArray();
        string resultBefore=status.Text;
        int progressBefore=bar.Value;
        string highlighted=ports.SelectedItems.Count==0?"":((Port)ports.SelectedItems[0].Tag).Folder;
        var previous=new HashSet<string>(Selected().Select(p=>p.Folder),Port.CI);
        bool returning=managerPending;
        managerPending=leftForManager=false;
        bool first=!returning && !passive && ports.Items.Count==0;
        busy=scanning=true;RefreshState();PaintUpdates();
        if(!passive)status.Text="Searching local Suspect and VISE folders and launcher settings...";
        bar.Style=ProgressBarStyle.Marquee;
        var worker=new BackgroundWorker();
        string fresh="";
        worker.DoWork+=delegate(object sender,DoWorkEventArgs e){
            var found=Library.Search(roots,true,tracked);
            fresh=Port.Stamp(found.Ports.ToArray());
            e.Result=found;
        };
        worker.RunWorkerCompleted+=delegate(object sender,RunWorkerCompletedEventArgs e){
            worker.Dispose();if(IsDisposed || Disposing)return;
            bar.Style=ProgressBarStyle.Blocks;busy=scanning=false;
            if(e.Error!=null){RefreshState();PaintUpdates();status.Text=e.Error.Message;return;}
            observed=fresh;
            var lib=(Library)e.Result;
            changing=true;
            ports.BeginUpdate();ports.Items.Clear();
            var defaults=lib.Ports.Where(p=>p.Ready && !p.Unconfirmed).ToList();
            var preferred=defaults.Where(p=>p.Preferred).ToList();
            Port initial=preferred.Count==1?preferred[0]:defaults.Count==1?defaults[0]:null;
            var active=lib.Ports.FirstOrDefault(p=>p.Modern && p.Preferred)??lib.Ports.FirstOrDefault(p=>p.Modern);
            if(active!=null && (!lib.Ports.Any(p=>p.Preferred) || active.Preferred))
                initial=active.Ready && !active.Unconfirmed?active:null;
            if(first || defaults.Count==0)names.Checked=initial!=null;
            foreach(var p in lib.Ports) {
                string state=BadgeSetup.State(p);
                var item=new ListViewItem(new[]{p.Name,(p.Modern || p.Direct) && !p.Ready?"-":p.Unconfirmed?"Unknown":p.Version,p.Status,state});
                item.Tag=p;item.ToolTipText=p.Folder+(p.LogStatus==""?"":"\nLast reported labels: "+p.LogStatus);
                item.ForeColor=state=="Conflict"?Color.FromArgb(146,56,35):ink;
                if(p.Preferred){item.BackColor=Color.FromArgb(220,247,239);item.Font=new Font(ports.Font,FontStyle.Bold);}
                if(p.Modern && p.LauncherVersion!="")item.ToolTipText+="\nSuspect launcher "+p.LauncherVersion;
                ports.Items.Add(item);
                item.Checked=(previous.Contains(p.Folder) && (p.Ready || File.Exists(p.Script)) && state!="Conflict")
                    || (first && p==initial && state!="Conflict");
                if(passive && Port.CI.Equals(highlighted,p.Folder))item.Selected=true;
                if(item.Checked && ports.SelectedItems.Count==0)item.Selected=true;
            }
            ports.EndUpdate();
            string keep=game.Text;
            game.Items.Clear();foreach(var path in lib.Games)game.Items.Add(path);
            if(String.IsNullOrWhiteSpace(keep))keep=active!=null && active.Preferred && active.Game!=""?active.Game:initial!=null && initial.Game!=""?initial.Game:lib.Games.Count==1?lib.Games[0]:"";
            game.Text=keep;
            changing=false;ShowPath();RefreshState();
            if(!names.Enabled && active!=null && !active.Ready && game.Text!="") {
                var engines=lib.Ports.Where(p=>p.Modern).ToList();
                bool shared=engines.Any(p=>p.IsClassic) && engines.Any(p=>!p.IsClassic) &&
                    engines.All(p=>Port.CI.Equals(game.Text,p.Game));
                status.Text=shared?
                    "Suspect uses shared game textures. No compatible VISE script host was found. Install once for Classic and Native. The 3D project is a separate export.":
                    "Suspect: check your game folder. Install badge textures once per game folder. English names need a compatible VISE host for each engine.";
            }
            if(returning)status.Text=ViseResult(lib.Ports);
            if(passive){
                if(previous.Any(x=>!Selected().Any(p=>Port.CI.Equals(p.Folder,x)))){
                    names.Checked=Selected().Any() && names.Checked;
                    status.Text="A selected port changed or moved. Review the engine and VISE status before installing names.";
                } else {status.Text=resultBefore;bar.Value=progressBefore;}
            }
            PaintUpdates();Poll(forceRemote);
            if(lib.Limited && lib.Ports.Count==0)status.AppendText("\r\nSearch limit reached. Use Add folder to search a specific port or library.");
        };
        worker.RunWorkerAsync();
    }
    void ReviewProject() {
        if(busy)return;
        string folder=Folder("Select the VCRB26 folder containing vicerpf-mod.json.","");
        if(folder==null)return;
        busy=true;RefreshState();bar.Value=0;UseWaitCursor=true;status.Text="Checking the Studio project...";
        var worker=new BackgroundWorker{WorkerReportsProgress=true};
        worker.DoWork+=delegate(object s,DoWorkEventArgs e){
            e.Result=Studio.VerifyProject(data,folder,delegate(int n,string t){worker.ReportProgress(n,t);});
        };
        worker.ProgressChanged+=delegate(object s,ProgressChangedEventArgs e){bar.Value=e.ProgressPercentage;status.Text=(string)e.UserState;};
        worker.RunWorkerCompleted+=delegate(object s,RunWorkerCompletedEventArgs e){
            busy=false;UseWaitCursor=false;RefreshState();
            if(e.Error!=null)status.Text="Stopped. "+e.Error.GetBaseException().Message;
            else{bar.Value=100;status.Text=(string)e.Result;}
            status.SelectionStart=0;status.ScrollToCaret();worker.Dispose();
        };
        worker.RunWorkerAsync();
    }
    void BuildLocal() {
        if(busy)return;
        string root;
        try {root=TextureSetup.GameFolder(game.Text);}
        catch(Exception ex){status.Text=ex.Message;return;}
        string editor=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Programs\Vice City Studio\tools\vicerpf.exe");
        if(!Port.Regular(editor))using(var d=new OpenFileDialog()){
            d.Title="Choose tools\\vicerpf.exe in Vice City Studio 0.7.0";
            d.Filter="Studio tool (vicerpf.exe)|vicerpf.exe";
            if(d.ShowDialog(this)!=DialogResult.OK)return;
            editor=d.FileName;
        }
        string output;
        using(var d=new FolderBrowserDialog()){
            d.Description="Choose a local folder outside the game for VCRB26. Allow 5 GB of free space.";
            d.SelectedPath=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            d.ShowNewFolderButton=true;
            if(d.ShowDialog(this)!=DialogResult.OK)return;
            output=d.SelectedPath;
        }
        string prompt="Build a private Vice City Studio project from these game files?\n"+root+
            "\n\nDestination\n"+Path.Combine(output,"VCRB26")+
            "\n\nThis can take several minutes. It will not install the project, a loader or scripts. Keep the output private.";
        if(MessageBox.Show(this,prompt,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        busy=true;RefreshState();bar.Value=0;UseWaitCursor=true;
        status.Text="Checking the Studio tool and project data...";
        var worker=new BackgroundWorker{WorkerReportsProgress=true};
        worker.DoWork+=delegate(object s,DoWorkEventArgs e) {
            e.Result=Studio.Build(data,root,editor,output,delegate(int n,string t){worker.ReportProgress(n,t);});
        };
        worker.ProgressChanged+=delegate(object s,ProgressChangedEventArgs e){bar.Value=e.ProgressPercentage;status.Text=(string)e.UserState;};
        worker.RunWorkerCompleted+=delegate(object s,RunWorkerCompletedEventArgs e) {
            busy=false;UseWaitCursor=false;RefreshState();
            if(e.Error!=null)status.Text="Stopped. "+e.Error.GetBaseException().Message;
            else {bar.Value=100;status.Text=(string)e.Result;}
            status.SelectionStart=0;status.ScrollToCaret();worker.Dispose();
        };
        worker.RunWorkerAsync();
    }

    void StartTask(string action) {
        if(busy)return;
        bool files=textures.Checked;
        var chosen=names.Checked?Selected().ToArray():new Port[0];
        string root="";
        try {if(files)root=TextureSetup.GameFolder(game.Text);}
        catch(Exception ex){status.Text=ex.Message;return;}
        if(action!="Verify") {
            bool save=action=="Install";
            string prompt=save?"Install the selected components?":"Restore the selected components?";
            if(chosen.Length>0)prompt+=save?"\n\nInstall 2.6 names or update recognized scripts. Custom files are preserved.":"\n\nRemove recognized VCRB 2.1 through 2.6 names from the checked ports.";
            if(save && chosen.Length>0)prompt+=hide.Checked?"\nHide 14 shared make prefixes. This may leave make-only fields blank on 27 other vehicles.":"\nKeep original shared prefixes. Some menus may also show the fictional make.";
            foreach(var p in chosen.Take(6))prompt+="\n"+p.Folder;
            if(chosen.Length>6)prompt+="\nAnd "+(chosen.Length-6)+" other checked ports.";
            if(save && chosen.Any(p=>p.Unconfirmed))prompt+="\n\nVISE version unknown. Continue only if you have verified VISE 0.9.5+ with Game UI text overrides.";
            if(files) {
                prompt+=save?"\n\nInstall or update 3 shared textures. Existing original backups will be kept.":"\n\nRestore the original textures for every port using this folder.";
                prompt+="\n"+root;
                if(chosen.Any(p=>p.Game!="" && !Port.CI.Equals(p.Game,root)))
                    prompt+="\nSome ports use a different game folder. Only the path above will receive texture changes.";
            }
            prompt+="\n\nClose the game and launchers first.";
            if(MessageBox.Show(this,prompt,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        }
        bool suppress=hide.Checked;
        var watch=ports.Items.Cast<ListViewItem>().SelectMany(i=>((Port)i.Tag).Processes).Distinct(Port.CI).ToArray();
        busy=true;RefreshState();bar.Value=0;UseWaitCursor=true;status.Text="Checking files. Keep this window open.";
        var worker=new BackgroundWorker{WorkerReportsProgress=true};
        worker.DoWork+=delegate(object s,DoWorkEventArgs e) {
            e.Result=new BadgeSetup(data,root,chosen.Select(p=>p.Folder).ToArray(),files,watch,delegate(int n,string t){worker.ReportProgress(n,t);}){HideSharedPrefixes=suppress}.Run(action);
        };
        worker.ProgressChanged+=delegate(object s,ProgressChangedEventArgs e){bar.Value=e.ProgressPercentage;status.Text=(string)e.UserState;};
        worker.RunWorkerCompleted+=delegate(object s,RunWorkerCompletedEventArgs e) {
            busy=false;UseWaitCursor=false;
            foreach(ListViewItem row in ports.Items)row.SubItems[3].Text=BadgeSetup.State((Port)row.Tag);
            RefreshState();
            if(e.Error!=null)status.Text="Stopped. "+e.Error.Message.Replace("\r\n","\n").Replace("\n","\r\n");
            else {bar.Value=100;status.Text=(string)e.Result;}
            status.SelectionStart=0;status.ScrollToCaret();worker.Dispose();
        };
        worker.RunWorkerAsync();
    }
}
}
