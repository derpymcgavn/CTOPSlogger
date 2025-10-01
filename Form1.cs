using System;
using System.Collections.Generic;
using System.Data.SqlClient; // for DB test
using System.Drawing;
using System.Drawing.Printing; // for printing
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CTOPSlogger
{
    // Dialog classes (unchanged from previous working version)
    internal class OpsEditDialog : Form
    {
        private TextBox tStart,tComp,tName,tDisc,tSeq,tOper,tWeight,tNotes; public OpsValue Value { get; private set; }
        public class OpsValue { public string Start,Complete,Name,IdDisc,Seq,Oper,Weight,Notes; }
        public OpsEditDialog(Form1.OpsRow row){ Text="Edit Operation"; FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(420,340); MaximizeBox=false; MinimizeBox=false; int y=10; int lblW=90; int w=280; tStart=AddLine("Start",row.Start,ref y,lblW,w); tComp=AddLine("Complete",row.Complete,ref y,lblW,w); tName=AddLine("Name",row.Name,ref y,lblW,w); tDisc=AddLine("ID Disc",row.IdDisc,ref y,lblW,w); tSeq=AddLine("Seq",row.Seq,ref y,lblW,w); tOper=AddLine("Oper",row.Oper,ref y,lblW,w); tWeight=AddLine("Weight",row.Weight,ref y,lblW,w); var lblN=new Label{Text="Notes",Left=10,Top=y+4,Width=lblW}; Controls.Add(lblN); tNotes=new TextBox{Left=110,Top=y,Width=w,Height=80,Multiline=true,ScrollBars=ScrollBars.Vertical}; tNotes.Text=row.Notes; Controls.Add(tNotes); y+=90; var ok=new Button{Text="Save",Left=110,Top=y,Width=80,DialogResult=DialogResult.OK}; var cancel=new Button{Text="Cancel",Left=200,Top=y,Width=80,DialogResult=DialogResult.Cancel}; Controls.Add(ok); Controls.Add(cancel); AcceptButton=ok; CancelButton=cancel; FormClosing += (s,e)=>{ if(DialogResult==DialogResult.OK) Value=new OpsValue{Start=tStart.Text.Trim(),Complete=tComp.Text.Trim(),Name=tName.Text.Trim(),IdDisc=tDisc.Text.Trim(),Seq=tSeq.Text.Trim(),Oper=tOper.Text.Trim(),Weight=tWeight.Text.Trim(),Notes=tNotes.Text.Trim()}; }; }
        private TextBox AddLine(string caption,string value,ref int y,int lblW,int w){ var lbl=new Label{Text=caption,Left=10,Top=y+4,Width=lblW}; Controls.Add(lbl); var tb=new TextBox{Left=110,Top=y,Width=w}; tb.Text=value; Controls.Add(tb); y+=30; return tb; }
    }
    internal class TicketEditDialog : Form
    {
        private TextBox[] boxes; private TextBox notes; public TicketValue Value { get; private set; }
        public class TicketValue { public string DonorId,ValidAuthDate,AuthOnFile,PermitOnFile,DateCrem,DateDeath,DecedentName,ReturnAshes,Weight,MedallionId,CremStart,StartInitial,CremEnd,EndInitial,DOB,DateProcessed,ProcInitial,RetortSeq,Notes,TicketIssueDate,TicketInitials,LabeledBy; }
        public TicketEditDialog(Form1.TicketRow row){ Text="Edit Ticket"; FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(520,520); MaximizeBox=false; MinimizeBox=false; var labels=new[]{"Donor ID","Valid Auth Date","Auth On File","Permit On File","Date Cremation","Date Death","Decedent Name","Return Ashes","Weight","Medallion ID","Crem Start","Start Initial","Crem End","End Initial","DOB","Date Processed","Proc Initial","Retort & Seq","Ticket Issue Date","Ticket Initials","Labeled By"}; boxes=new TextBox[labels.Length]; int y=10; for(int i=0;i<labels.Length;i++){ var lbl=new Label{Text=labels[i],Left=10,Top=y+4,Width=120}; var tb=new TextBox{Left=140,Top=y,Width=350}; boxes[i]=tb; Controls.Add(lbl); Controls.Add(tb); y+=26; } boxes[0].Text=row.DonorId; boxes[1].Text=row.ValidAuthDate; boxes[2].Text=row.AuthOnFile; boxes[3].Text=row.PermitOnFile; boxes[4].Text=row.DateCrem; boxes[5].Text=row.DateDeath; boxes[6].Text=row.DecedentName; boxes[7].Text=row.ReturnAshes; boxes[8].Text=row.Weight; boxes[9].Text=row.MedallionId; boxes[10].Text=row.CremStart; boxes[11].Text=row.StartInitial; boxes[12].Text=row.CremEnd; boxes[13].Text=row.EndInitial; boxes[14].Text=row.DOB; boxes[15].Text=row.DateProcessed; boxes[16].Text=row.ProcInitial; boxes[17].Text=row.RetortSeq; boxes[18].Text=row.TicketIssueDate; boxes[19].Text=row.TicketInitials; boxes[20].Text=row.LabeledBy; var lblNotes=new Label{Text="Notes",Left=10,Top=y+4,Width=120}; Controls.Add(lblNotes); notes=new TextBox{Left=140,Top=y,Width=350,Height=80,Multiline=true,ScrollBars=ScrollBars.Vertical}; notes.Text=row.Notes; Controls.Add(notes); y+=90; var ok=new Button{Text="Save",Left=310,Top=y,Width=80,DialogResult=DialogResult.OK}; var cancel=new Button{Text="Cancel",Left=400,Top=y,Width=80,DialogResult=DialogResult.Cancel}; Controls.Add(ok); Controls.Add(cancel); AcceptButton=ok; CancelButton=cancel; FormClosing += (s,e)=>{ if(DialogResult==DialogResult.OK) Value=new TicketValue{DonorId=boxes[0].Text.Trim(),ValidAuthDate=boxes[1].Text.Trim(),AuthOnFile=boxes[2].Text.Trim(),PermitOnFile=boxes[3].Text.Trim(),DateCrem=boxes[4].Text.Trim(),DateDeath=boxes[5].Text.Trim(),DecedentName=boxes[6].Text.Trim(),ReturnAshes=boxes[7].Text.Trim(),Weight=boxes[8].Text.Trim(),MedallionId=boxes[9].Text.Trim(),CremStart=boxes[10].Text.Trim(),StartInitial=boxes[11].Text.Trim(),CremEnd=boxes[12].Text.Trim(),EndInitial=boxes[13].Text.Trim(),DOB=boxes[14].Text.Trim(),DateProcessed=boxes[15].Text.Trim(),ProcInitial=boxes[16].Text.Trim(),RetortSeq=boxes[17].Text.Trim(),TicketIssueDate=boxes[18].Text.Trim(),TicketInitials=boxes[19].Text.Trim(),LabeledBy=boxes[20].Text.Trim(),Notes=notes.Text.Trim()}; }; }
    }
    internal class LoginDialog : Form { TextBox _u,_p; public string UsernameText=>_u.Text; public string PasswordText=>_p.Text; public LoginDialog(){ Text="Sign In"; FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(320,150); Controls.Add(new Label{Text="Username",Left=12,Top=15,Width=80}); _u=new TextBox{Left=110,Top=12,Width=180}; Controls.Add(_u); Controls.Add(new Label{Text="Password",Left=12,Top=50,Width=80}); _p=new TextBox{Left=110,Top=47,Width=180,UseSystemPasswordChar=true}; Controls.Add(_p); var ok=new Button{Text="Sign In",Left=110,Top=90,Width=80,DialogResult=DialogResult.OK}; var cancel=new Button{Text="Cancel",Left=210,Top=90,Width=80,DialogResult=DialogResult.Cancel}; Controls.Add(ok); Controls.Add(cancel); AcceptButton=ok; CancelButton=cancel; } }
    internal class AdminCreateDialog : Form { TextBox _u,_p; public string Username=>_u.Text; public string Password=>_p.Text; public AdminCreateDialog(){ Text="Create Admin"; FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(320,140); Controls.Add(new Label{Text="Username",Left=12,Top=15,Width=80}); _u=new TextBox{Left=110,Top=12,Width=180}; Controls.Add(_u); Controls.Add(new Label{Text="Password",Left=12,Top=50,Width=80}); _p=new TextBox{Left=110,Top=47,Width=180,UseSystemPasswordChar=true}; Controls.Add(_p); var ok=new Button{Text="Create",Left=210,Top=90,Width=80,DialogResult=DialogResult.OK}; Controls.Add(ok); AcceptButton=ok; } }
    internal class PasswordResetDialog : Form { TextBox _n,_c; public string NewPassword=>_n.Text; public string ConfirmPassword=>_c.Text; public PasswordResetDialog(string user){ Text="Reset Password"; FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(360,170); Controls.Add(new Label{Text=$"User: {user}",Left=12,Top=12,Width=320}); Controls.Add(new Label{Text="New Password",Left=12,Top=50,Width=120}); _n=new TextBox{Left=140,Top=47,Width=200,UseSystemPasswordChar=true}; Controls.Add(_n); Controls.Add(new Label{Text="Confirm",Left=12,Top=85,Width=120}); _c=new TextBox{Left=140,Top=82,Width=200,UseSystemPasswordChar=true}; Controls.Add(_c); var ok=new Button{Text="Save",Left=190,Top=125,Width=70,DialogResult=DialogResult.OK}; var cancel=new Button{Text="Cancel",Left=270,Top=125,Width=70,DialogResult=DialogResult.Cancel}; Controls.Add(ok); Controls.Add(cancel); AcceptButton=ok; CancelButton=cancel; } }
    internal class SimplePromptDialog : Form { TextBox t1,t2; public string Value1=>t1.Text; public string Value2=>t2.Text; public SimplePromptDialog(string title,string l1,string l2,bool secondIsPassword=false){ Text=title; FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(360,150); Controls.Add(new Label{Text=l1,Left=12,Top=15,Width=120}); t1=new TextBox{Left=140,Top=12,Width=200}; Controls.Add(t1); Controls.Add(new Label{Text=l2,Left=12,Top=55,Width=120}); t2=new TextBox{Left=140,Top=52,Width=200}; if(secondIsPassword) t2.UseSystemPasswordChar=true; Controls.Add(t2); var ok=new Button{Text="OK",Left=180,Top=100,Width=70,DialogResult=DialogResult.OK}; var cancel=new Button{Text="Cancel",Left=260,Top=100,Width=70,DialogResult=DialogResult.Cancel}; Controls.Add(ok); Controls.Add(cancel); AcceptButton=ok; CancelButton=cancel; } }
    internal class PermsDialog : Form { private CheckedListBox clb; public string ResultPerms { get; private set; } private static readonly (string Key,string Desc)[] AllPerms=new (string,string)[]{ ("TICKET_BASIC","Create / basic ticket data"),("TICKET_CREMA","Enter cremation times / retort"),("TICKET_FINAL","Finalize ticket & labeling"),("OPS_EDIT","Edit operations log"),("PRINT","Print / export") }; public PermsDialog(string username,string existingCsv){ Text="Permissions - "+username; FormBorderStyle=FormBorderStyle.FixedDialog; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(420,380); clb=new CheckedListBox{Left=10,Top=10,Width=390,Height=280,CheckOnClick=true}; foreach(var p in AllPerms) clb.Items.Add(p.Key+" - "+p.Desc,false); var existing=new HashSet<string>((existingCsv??"").Split(new[]{','},StringSplitOptions.RemoveEmptyEntries).Select(s=>s.Trim()),StringComparer.OrdinalIgnoreCase); for(int i=0;i<clb.Items.Count;i++){ var key=AllPerms[i].Key; if(existing.Contains(key)) clb.SetItemChecked(i,true);} Controls.Add(clb); var all=new Button{Text="All",Left=10,Top=300,Width=60}; all.Click += (s,e)=>{ for(int i=0;i<clb.Items.Count;i++) clb.SetItemChecked(i,true); }; var none=new Button{Text="None",Left=80,Top=300,Width=60}; none.Click += (s,e)=>{ for(int i=0;i<clb.Items.Count;i++) clb.SetItemChecked(i,false); }; var ok=new Button{Text="Save",Left=250,Top=300,Width=70,DialogResult=DialogResult.OK}; var cancel=new Button{Text="Cancel",Left=330,Top=300,Width=70,DialogResult=DialogResult.Cancel}; Controls.AddRange(new Control[]{all,none,ok,cancel}); AcceptButton=ok; CancelButton=cancel; FormClosing += (s,e)=>{ if(DialogResult==DialogResult.OK){ var list=new List<string>(); for(int i=0;i<clb.Items.Count;i++) if(clb.GetItemChecked(i)) list.Add(AllPerms[i].Key); ResultPerms=string.Join(",",list); } }; } }

    public partial class Form1 : Form
    {
        private const string ExportDir = "exports";
        private UserRecord _currentUser;
        private Timer autosaveTimer; private bool _dirty; private string AutosaveDir => Path.Combine(ExportDir, "autosave");

        // App configuration fields
        private AppConfig _appConfig; private RadioButton rbDbInternal, rbDbExternal; private TextBox txtDbConn; private Button btnDbTest, btnDbSave; private Label lblDbCfgStatus;
        // Ticket DataGridView declaration (was missing)
        private DataGridView gridTickets;

        private static class Perm
        { public const string TicketBasic="TICKET_BASIC"; public const string TicketCremation="TICKET_CREMA"; public const string TicketFinalize="TICKET_FINAL"; public const string OpsEdit="OPS_EDIT"; public const string Print="PRINT"; }
        private string[] CurrentPerms => (_currentUser?.Perms ?? "").Split(new[]{','},StringSplitOptions.RemoveEmptyEntries);
        private bool HasPerm(string p)=> _currentUser!=null && (_currentUser.Role=="admin" || CurrentPerms.Any(x=>string.Equals(x.Trim(),p,StringComparison.OrdinalIgnoreCase)));

        public Form1(){ InitializeComponent(); }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(ExportDir);
                if(ModifierKeys==Keys.Control && MessageBox.Show("Reset user store?","Reset",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes) UserStore.Reset();
                BootstrapAdminIfNeeded();
                _appConfig = AppConfig.Load();
                if(!ShowLogin()){ Close(); return; }
                lblStatus.Text=$"Signed in as {_currentUser.Username} ({_currentUser.Role})";
                InitAccountMenu();
                BuildOpsTab();
                BuildTicketTab();
                BuildSearchTab();
                if(_currentUser.Role=="admin") { BuildUsersTab(); InitDbConfigUIState(); } else if(tabUsers!=null) tabMain.TabPages.Remove(tabUsers);
                LoadAutosave();
                ApplyPermissions();
                SetupAutosave();
            } catch(Exception ex){ MessageBox.Show("Startup failed: "+ex.Message); Close(); }
        }

        private void InitAccountMenu(){ accountDropDown.DropDownItems.Clear(); accountDropDown.DropDownItems.Add(new ToolStripMenuItem("Change Password",null,(s,e)=>SelfResetPassword())); accountDropDown.DropDownItems.Add(new ToolStripSeparator()); accountDropDown.DropDownItems.Add(new ToolStripMenuItem("Logout",null,(s,e)=>Logout())); }
        private void SelfResetPassword(){ using(var dlg=new PasswordResetDialog(_currentUser.Username)){ if(dlg.ShowDialog(this)==DialogResult.OK){ if(dlg.NewPassword!=dlg.ConfirmPassword){ MessageBox.Show("Mismatch"); return;} if(string.IsNullOrEmpty(dlg.NewPassword)){ MessageBox.Show("Password required"); return;} UserStore.SetPassword(_currentUser.Id,dlg.NewPassword); MessageBox.Show("Changed. Please login again."); Logout(); } } }
        private void Logout(){ _currentUser=null; if(!ShowLogin()){ Close(); return;} lblStatus.Text=$"Signed in as {_currentUser.Username} ({_currentUser.Role})"; if(_currentUser.Role=="admin" && !tabMain.TabPages.Contains(tabUsers)) BuildUsersTab(); else if(_currentUser.Role!="admin" && tabMain.TabPages.Contains(tabUsers)) tabMain.TabPages.Remove(tabUsers); ApplyPermissions(); }
        private void BootstrapAdminIfNeeded(){ if(UserStore.AnyUser()) return; MessageBox.Show("Create initial admin."); while(true){ using(var dlg=new AdminCreateDialog()){ if(dlg.ShowDialog(this)!=DialogResult.OK) continue; if(string.IsNullOrWhiteSpace(dlg.Username)||string.IsNullOrEmpty(dlg.Password)){ MessageBox.Show("Required"); continue;} try{ UserStore.CreateUser(dlg.Username.Trim(),dlg.Password,"admin"); break;} catch(Exception ex){ MessageBox.Show(ex.Message);} } } }
        private bool ShowLogin(){ while(true){ using(var dlg=new LoginDialog()){ if(dlg.ShowDialog(this)!=DialogResult.OK) return false; if(!UserStore.Verif
