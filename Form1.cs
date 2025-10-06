using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CTOPSlogger
{
    #region Dialogs
    internal class OpsEditDialog : Form
    {
        private TextBox tStart, tComp, tName, tDisc, tSeq, tOper, tWeight, tNotes; public OpsValue Value { get; private set; }
        public class OpsValue { public string Start, Complete, Name, IdDisc, Seq, Oper, Weight, Notes; }
        public OpsEditDialog(Form1.OpsRow row)
        {
            Text = "Edit Operation"; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 340); MaximizeBox = false; MinimizeBox = false;
            int y = 10; int lblW = 90; int w = 280;
            tStart = AddLine("Start", row?.Start, ref y, lblW, w); AddDateMenu(tStart, includeDurationPresets:true);
            tComp = AddLine("Complete", row?.Complete, ref y, lblW, w); AddDateMenu(tComp);
            tName = AddLine("Name", row?.Name, ref y, lblW, w); tDisc = AddLine("ID Disc", row?.IdDisc, ref y, lblW, w);
            tSeq = AddLine("Seq", row?.Seq, ref y, lblW, w); tOper = AddLine("Oper", row?.Oper, ref y, lblW, w);
            tWeight = AddLine("Weight", row?.Weight, ref y, lblW, w);
            var lblN = new Label { Text = "Notes", Left = 10, Top = y + 4, Width = lblW }; Controls.Add(lblN);
            tNotes = new TextBox { Left = 110, Top = y, Width = w, Height = 80, Multiline = true, ScrollBars = ScrollBars.Vertical, Text = row?.Notes };
            Controls.Add(tNotes); y += 90;
            var ok = new Button { Text = "Save", Left = 110, Top = y, Width = 80, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 200, Top = y, Width = 80, DialogResult = DialogResult.Cancel };
            Controls.Add(ok); Controls.Add(cancel); AcceptButton = ok; CancelButton = cancel;
            FormClosing += (s, e) => { if (DialogResult == DialogResult.OK) Value = new OpsValue { Start = tStart.Text.Trim(), Complete = tComp.Text.Trim(), Name = tName.Text.Trim(), IdDisc = tDisc.Text.Trim(), Seq = tSeq.Text.Trim(), Oper = tOper.Text.Trim(), Weight = tWeight.Text.Trim(), Notes = tNotes.Text.Trim() }; };
        }
        private TextBox AddLine(string caption, string value, ref int y, int lblW, int w)
        { var lbl = new Label { Text = caption, Left = 10, Top = y + 4, Width = lblW }; var tb = new TextBox { Left = 110, Top = y, Width = w, Text = value ?? string.Empty }; Controls.Add(lbl); Controls.Add(tb); y += 30; return tb; }
        private void AddDateMenu(TextBox tb, bool includeDurationPresets = false)
        {
            var cms = new ContextMenuStrip();
            void add(string text, Action act) { var mi = new ToolStripMenuItem(text); mi.Click += (s, e) => { act(); }; cms.Items.Add(mi); }
            add("Now (local)", () => tb.Text = DateTime.Now.ToString("MM/dd/yyyy HH:mm"));
            add("Now (UTC)", () => tb.Text = DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm"));
            add("Today 08:00", () => tb.Text = DateTime.Today.AddHours(8).ToString("MM/dd/yyyy HH:mm"));
            add("Today 17:00", () => tb.Text = DateTime.Today.AddHours(17).ToString("MM/dd/yyyy HH:mm"));
            if (includeDurationPresets)
            {
                add("+1h", () => { if (DateTime.TryParse(tb.Text, out var dt)) tb.Text = dt.AddHours(1).ToString("MM/dd/yyyy HH:mm"); });
                add("+2h", () => { if (DateTime.TryParse(tb.Text, out var dt)) tb.Text = dt.AddHours(2).ToString("MM/dd/yyyy HH:mm"); });
                add("+30m", () => { if (DateTime.TryParse(tb.Text, out var dt)) tb.Text = dt.AddMinutes(30).ToString("MM/dd/yyyy HH:mm"); });
            }
            add("Clear", () => tb.Text = string.Empty);
            tb.ContextMenuStrip = cms;
            tb.KeyDown += (s, e) => { if (e.KeyCode == Keys.Space && e.Control) { tb.ContextMenuStrip?.Show(tb, new Point(0, tb.Height)); e.SuppressKeyPress = true; } };
        }
    }
    internal class TicketEditDialog : Form
    {
        private TextBox[] boxes; private TextBox notes; public TicketValue Value { get; private set; }
        public class TicketValue { public string DonorId, ValidAuthDate, AuthOnFile, PermitOnFile, DateCrem, DateDeath, DecedentName, ReturnAshes, Weight, MedallionId, CremStart, StartInitial, CremEnd, EndInitial, DOB, DateProcessed, ProcInitial, RetortSeq, Notes, TicketIssueDate, TicketInitials, LabeledBy; }
        public TicketEditDialog(Form1.TicketRow row)
        {
            Text = "Edit Ticket"; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(520, 520);
            MaximizeBox = false; MinimizeBox = false;
            var labels = new[] {"Donor ID","Valid Auth Date","Auth On File","Permit On File","Date Cremation","Date Death","Decedent Name","Return Ashes","Weight","Medallion ID","Crem Start","Start Initial","Crem End","End Initial","DOB","Date Processed","Proc Initial","Retort & Seq","Ticket Issue Date","Ticket Initials","Labeled By"};
            boxes = new TextBox[labels.Length]; int y = 10;
            for (int i = 0; i < labels.Length; i++) { var lbl = new Label { Text = labels[i], Left = 10, Top = y + 4, Width = 120 }; var tb = new TextBox { Left = 140, Top = y, Width = 350 }; boxes[i] = tb; Controls.Add(lbl); Controls.Add(tb); y += 26; }
            if (row != null)
            {
                boxes[0].Text = row.DonorId; boxes[1].Text = row.ValidAuthDate; boxes[2].Text = row.AuthOnFile; boxes[3].Text = row.PermitOnFile; boxes[4].Text = row.DateCrem; boxes[5].Text = row.DateDeath; boxes[6].Text = row.DecedentName; boxes[7].Text = row.ReturnAshes; boxes[8].Text = row.Weight; boxes[9].Text = row.MedallionId; boxes[10].Text = row.CremStart; boxes[11].Text = row.StartInitial; boxes[12].Text = row.CremEnd; boxes[13].Text = row.EndInitial; boxes[14].Text = row.DOB; boxes[15].Text = row.DateProcessed; boxes[16].Text = row.ProcInitial; boxes[17].Text = row.RetortSeq; boxes[18].Text = row.TicketIssueDate; boxes[19].Text = row.TicketInitials; boxes[20].Text = row.LabeledBy;
            }
            // Attach date/time suggestion menus to relevant date fields
            AddDateMenu(boxes[4]); // Date Cremation
            AddDateMenu(boxes[5]); // Date Death
            AddDateMenu(boxes[10], includeDurationPresets:true); // Crem Start
            AddDateMenu(boxes[12]); // Crem End
            AddDateMenu(boxes[18]); // Ticket Issue Date
            AddDateMenu(boxes[15]); // Date Processed
            var lblNotes = new Label { Text = "Notes", Left = 10, Top = y + 4, Width = 120 }; Controls.Add(lblNotes);
            notes = new TextBox { Left = 140, Top = y, Width = 350, Height = 80, Multiline = true, ScrollBars = ScrollBars.Vertical, Text = row?.Notes }; Controls.Add(notes); y += 90;
            var ok = new Button { Text = "Save", Left = 310, Top = y, Width = 80, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 400, Top = y, Width = 80, DialogResult = DialogResult.Cancel };
            Controls.Add(ok); Controls.Add(cancel); AcceptButton = ok; CancelButton = cancel;
            FormClosing += (s, e) => { if (DialogResult == DialogResult.OK) Value = new TicketValue { DonorId = boxes[0].Text.Trim(), ValidAuthDate = boxes[1].Text.Trim(), AuthOnFile = boxes[2].Text.Trim(), PermitOnFile = boxes[3].Text.Trim(), DateCrem = boxes[4].Text.Trim(), DateDeath = boxes[5].Text.Trim(), DecedentName = boxes[6].Text.Trim(), ReturnAshes = boxes[7].Text.Trim(), Weight = boxes[8].Text.Trim(), MedallionId = boxes[9].Text.Trim(), CremStart = boxes[10].Text.Trim(), StartInitial = boxes[11].Text.Trim(), CremEnd = boxes[12].Text.Trim(), EndInitial = boxes[13].Text.Trim(), DOB = boxes[14].Text.Trim(), DateProcessed = boxes[15].Text.Trim(), ProcInitial = boxes[16].Text.Trim(), RetortSeq = boxes[17].Text.Trim(), Notes = notes.Text.Trim(), TicketIssueDate = boxes[18].Text.Trim(), TicketInitials = boxes[19].Text.Trim(), LabeledBy = boxes[20].Text.Trim() }; };
        }
        private void AddDateMenu(TextBox tb, bool includeDurationPresets = false)
        {
            var cms = new ContextMenuStrip();
            void add(string text, Action act) { var mi = new ToolStripMenuItem(text); mi.Click += (s, e) => act(); cms.Items.Add(mi); }
            add("Today", () => tb.Text = DateTime.Today.ToString("MM/dd/yyyy"));
            add("Now (local)", () => tb.Text = DateTime.Now.ToString("MM/dd/yyyy HH:mm"));
            add("Now (UTC)", () => tb.Text = DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm"));
            add("+1h", () => { if (DateTime.TryParse(tb.Text, out var dt)) tb.Text = dt.AddHours(1).ToString("MM/dd/yyyy HH:mm"); });
            if (includeDurationPresets)
            {
                add("+2h", () => { if (DateTime.TryParse(tb.Text, out var dt)) tb.Text = dt.AddHours(2).ToString("MM/dd/yyyy HH:mm"); });
                add("+30m", () => { if (DateTime.TryParse(tb.Text, out var dt)) tb.Text = dt.AddMinutes(30).ToString("MM/dd/yyyy HH:mm"); });
            }
            add("Clear", () => tb.Text = string.Empty);
            tb.ContextMenuStrip = cms;
            tb.KeyDown += (s, e) => { if (e.KeyCode == Keys.Space && e.Control) { tb.ContextMenuStrip?.Show(tb, new Point(0, tb.Height)); e.SuppressKeyPress = true; } };
        }
    }
    internal class LoginDialog : Form
    {
        private TextBox _u, _p; private CheckBox _remember; private LinkLabel _forgot;
        public string UsernameText => _u.Text; public string PasswordText => _p.Text; public bool Remember => _remember.Checked; public bool TriggerReset { get; private set; }
        public LoginDialog() : this(null, false) { }
        public LoginDialog(string presetUser, bool presetRemember)
        {
            Text = "Sign In"; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(360, 190);
            Controls.Add(new Label { Text = "Username", Left = 12, Top = 15, Width = 80 }); _u = new TextBox { Left = 110, Top = 12, Width = 220, Text = presetUser ?? string.Empty }; Controls.Add(_u);
            Controls.Add(new Label { Text = "Password", Left = 12, Top = 50, Width = 80 }); _p = new TextBox { Left = 110, Top = 47, Width = 220, UseSystemPasswordChar = true }; Controls.Add(_p);
            _remember = new CheckBox { Text = "Remember username", Left = 110, Top = 78, Width = 180, Checked = presetRemember }; Controls.Add(_remember);
            _forgot = new LinkLabel { Text = "Forgot password?", Left = 110, Top = 105, Width = 140 }; Controls.Add(_forgot);
            _forgot.Click += (s, e) => { TriggerReset = true; DialogResult = DialogResult.Retry; Close(); };
            var ok = new Button { Text = "Sign In", Left = 110, Top = 135, Width = 90, DialogResult = DialogResult.OK }; var cancel = new Button { Text = "Cancel", Left = 210, Top = 135, Width = 90, DialogResult = DialogResult.Cancel }; Controls.Add(ok); Controls.Add(cancel); AcceptButton = ok; CancelButton = cancel;
        }
    }
    internal class ResetPhraseDialog : Form
    {
        TextBox _user,_phrase,_new,_conf; public string Username=>_user.Text; public string Phrase=>_phrase.Text; public string NewPassword=>_new.Text; public string Confirm=>_conf.Text;
        public ResetPhraseDialog(string presetUser)
        {
            Text = "Password Reset"; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(420, 240);
            int y=12; Controls.Add(new Label{Text="Username",Left=12,Top=y+4,Width=120}); _user=new TextBox{Left=140,Top=y,Width=250,Text=presetUser}; Controls.Add(_user); y+=30;
            Controls.Add(new Label{Text="Reset Phrase",Left=12,Top=y+4,Width=120}); _phrase=new TextBox{Left=140,Top=y,Width=250}; Controls.Add(_phrase); y+=30;
            Controls.Add(new Label{Text="New Password",Left=12,Top=y+4,Width=120}); _new=new TextBox{Left=140,Top=y,Width=250,UseSystemPasswordChar=true}; Controls.Add(_new); y+=30;
            Controls.Add(new Label{Text="Confirm",Left=12,Top=y+4,Width=120}); _conf=new TextBox{Left=140,Top=y,Width=250,UseSystemPasswordChar=true}; Controls.Add(_conf); y+=40;
            var ok=new Button{Text="Reset",Left=230,Top=y,Width=80,DialogResult=DialogResult.OK}; var cancel=new Button{Text="Cancel",Left=320,Top=y,Width=80,DialogResult=DialogResult.Cancel}; Controls.Add(ok); Controls.Add(cancel); AcceptButton=ok; CancelButton=cancel;
            var info=new Label{Text="If phrase matches, password will be updated.",Left=12,Top= y-30,Width=380,ForeColor=Color.DimGray}; Controls.Add(info);
        }
    }
    internal class AdminCreateDialog : Form
    { TextBox _u, _p; public string Username => _u.Text; public string Password => _p.Text; public AdminCreateDialog() { Text = "Create Admin"; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(320, 140);
            Controls.Add(new Label { Text = "Username", Left = 12, Top = 15, Width = 80 }); _u = new TextBox { Left = 110, Top = 12, Width = 180 }; Controls.Add(_u);
            Controls.Add(new Label { Text = "Password", Left = 12, Top = 50, Width = 80 }); _p = new TextBox { Left = 110, Top = 47, Width = 180, UseSystemPasswordChar = true }; Controls.Add(_p);
            var ok = new Button { Text = "Create", Left = 210, Top = 90, Width = 80, DialogResult = DialogResult.OK }; Controls.Add(ok); AcceptButton = ok; } }
    internal class PasswordResetDialog : Form
    { TextBox _n, _c; public string NewPassword => _n.Text; public string ConfirmPassword => _c.Text; public PasswordResetDialog(string user) { Text = "Reset Password"; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(360, 170);
            Controls.Add(new Label { Text = "User: " + user, Left = 12, Top = 12, Width = 320 });
            Controls.Add(new Label { Text = "New Password", Left = 12, Top = 50, Width = 120 }); _n = new TextBox { Left = 140, Top = 47, Width = 200, UseSystemPasswordChar = true }; Controls.Add(_n);
            Controls.Add(new Label { Text = "Confirm", Left = 12, Top = 85, Width = 120 }); _c = new TextBox { Left = 140, Top = 82, Width = 200, UseSystemPasswordChar = true }; Controls.Add(_c);
            var ok = new Button { Text = "Save", Left = 190, Top = 125, Width = 70, DialogResult = DialogResult.OK }; var cancel = new Button { Text = "Cancel", Left = 270, Top = 125, Width = 70, DialogResult = DialogResult.Cancel }; Controls.Add(ok); Controls.Add(cancel); AcceptButton = ok; CancelButton = cancel; } }
    internal class SimplePromptDialog : Form
    { TextBox t1, t2; public string Value1 => t1.Text; public string Value2 => t2.Text; public SimplePromptDialog(string title, string l1, string l2, bool secondIsPassword = false) { Text = title; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(360, 150);
            Controls.Add(new Label { Text = l1, Left = 12, Top = 15, Width = 120 }); t1 = new TextBox { Left = 140, Top = 12, Width = 200 }; Controls.Add(t1);
            Controls.Add(new Label { Text = l2, Left = 12, Top = 55, Width = 120 }); t2 = new TextBox { Left = 140, Top = 52, Width = 200 }; if (secondIsPassword) t2.UseSystemPasswordChar = true; Controls.Add(t2);
            var ok = new Button { Text = "OK", Left = 180, Top = 100, Width = 70, DialogResult = DialogResult.OK }; var cancel = new Button { Text = "Cancel", Left = 260, Top = 100, Width = 70, DialogResult = DialogResult.Cancel }; Controls.Add(ok); Controls.Add(cancel); AcceptButton = ok; CancelButton = cancel; } }
    internal class PermsDialog : Form
    {
        private CheckedListBox clb; public string ResultPerms { get; private set; }
        private static readonly (string Key, string Desc)[] AllPerms = new (string, string)[] {
            ("TICKET_BASIC","Create / basic ticket data"),("TICKET_CREMA","Enter cremation times / retort"),("TICKET_FINAL","Finalize ticket & labeling"),("OPS_EDIT","Edit operations log"),("PRINT","Print / export") };
        public PermsDialog(string username, string existingCsv)
        {
            Text = "Permissions - " + username; FormBorderStyle = FormBorderStyle.FixedDialog; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(420, 380);
            clb = new CheckedListBox { Left = 10, Top = 10, Width = 390, Height = 280, CheckOnClick = true };
            foreach (var p in AllPerms) clb.Items.Add(p.Key + " - " + p.Desc, false);
            var existing = new HashSet<string>((existingCsv ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()), StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < clb.Items.Count; i++) { var key = AllPerms[i].Key; if (existing.Contains(key)) clb.SetItemChecked(i, true); }
            Controls.Add(clb);
            var all = new Button { Text = "All", Left = 10, Top = 300, Width = 60 }; all.Click += (s, e) => { for (int i = 0; i < clb.Items.Count; i++) clb.SetItemChecked(i, true); };
            var none = new Button { Text = "None", Left = 80, Top = 300, Width = 60 }; none.Click += (s, e) => { for (int i = 0; i < clb.Items.Count; i++) clb.SetItemChecked(i, false); };
            var ok = new Button { Text = "Save", Left = 250, Top = 300, Width = 70, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 330, Top = 300, Width = 70, DialogResult = DialogResult.Cancel };
            Controls.AddRange(new Control[] { all, none, ok, cancel }); AcceptButton = ok; CancelButton = cancel;
            FormClosing += (s, e) => { if (DialogResult == DialogResult.OK) { var list = new List<string>(); for (int i = 0; i < clb.Items.Count; i++) if (clb.GetItemChecked(i)) list.Add(AllPerms[i].Key); ResultPerms = string.Join(",", list); } };
        }
    }
    #endregion

    public partial class Form1 : Form
    {
        // Simple JSON helpers (only handles flat string property ExampleProperty for current FormData)
        private string Serialize<T>(T obj)
        {
            if (obj is FormData fd)
            {
                var val = fd.ExampleProperty ?? string.Empty;
                var safe = val.Replace("\\", "\\\\").Replace("\"", "\\\"");
                return "{\"ExampleProperty\":\"" + safe + "\"}";
            }
            throw new InvalidOperationException("Unsupported type for serialization");
        }
        private T Deserialize<T>(string json) where T : new()
        {
            if (typeof(T) == typeof(FormData))
            {
                var fd = new FormData();
                var idx = json.IndexOf("ExampleProperty", StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    var colon = json.IndexOf(':', idx);
                    if (colon > 0)
                    {
                        var startQuote = json.IndexOf('"', colon + 1);
                        if (startQuote > 0)
                        {
                            var endQuote = json.IndexOf('"', startQuote + 1);
                            if (endQuote > startQuote)
                            {
                                fd.ExampleProperty = json.Substring(startQuote + 1, endQuote - startQuote - 1).Replace("\\\"", "\"").Replace("\\\\", "\\");
                            }
                        }
                    }
                }
                return (T)(object)fd;
            }
            throw new InvalidOperationException("Unsupported type for deserialization");
        }

        private const string ExportDir = "exports";
        private UserRecord _currentUser; private Timer autosaveTimer; private bool _dirty; private string AutosaveDir => Path.Combine(ExportDir, "autosave");
        private AppConfig _appConfig; private RadioButton rbDbInternal, rbDbExternal; private TextBox txtDbConn; private Button btnDbTest, btnDbSave; private Label lblDbCfgStatus;
        private DataGridView gridTickets;

        private static class Perm { public const string TicketBasic = "TICKET_BASIC"; public const string TicketCremation = "TICKET_CREMA"; public const string TicketFinalize = "TICKET_FINAL"; public const string OpsEdit = "OPS_EDIT"; public const string Print = "PRINT"; }
        private string[] CurrentPerms => (_currentUser?.Perms ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        private HashSet<string> _currentPermSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool HasPerm(string p) => _currentUser != null && (_currentUser.Role == "admin" || _currentPermSet.Contains(p));

        // Ops
        private TextBox txtOpsStart, txtOpsComplete, txtOpsName, txtOpsDisc, txtOpsSeq, txtOpsOper, txtOpsWeight, txtOpsNotes;
        private Button btnOpsAdd, btnOpsEdit, btnOpsRemove, btnOpsClear, btnOpsImport, btnOpsExport, btnOpsPrint, btnOpsPrintDay; private DateTimePicker dtOpsDay;
        private DataGridView gridOps; private BindingSource opsBinding = new BindingSource(); private readonly BindingList<OpsRow> opsRows = new BindingList<OpsRow>();
        public class OpsRow { public string Start { get; set; } public string Complete { get; set; } public string Name { get; set; } public string IdDisc { get; set; } public string Seq { get; set; } public string Oper { get; set; } public string Weight { get; set; } public string Notes { get; set; } }

        // Tickets
        public class TicketRow { public string DonorId { get; set; } public string ValidAuthDate { get; set; } public string AuthOnFile { get; set; } public string PermitOnFile { get; set; } public string DateCrem { get; set; } public string DateDeath { get; set; } public string DecedentName { get; set; } public string ReturnAshes { get; set; } public string Weight { get; set; } public string MedallionId { get; set; } public string CremStart { get; set; } public string StartInitial { get; set; } public string CremEnd { get; set; } public string EndInitial { get; set; } public string DOB { get; set; } public string DateProcessed { get; set; } public string ProcInitial { get; set; } public string RetortSeq { get; set; } public string Notes { get; set; } public string TicketIssueDate { get; set; } public string TicketInitials { get; set; } public string LabeledBy { get; set; }
            public bool IsNew { get; set; } = true; public bool IsCompleted { get; set; } = false; public string CreatedBy { get; set; } public DateTime CreatedAt { get; set; } = DateTime.UtcNow; public string Status => IsCompleted ? "Completed" : (IsNew ? "New" : ""); }
        private readonly BindingList<TicketRow> ticketRows = new BindingList<TicketRow>(); private BindingSource ticketBinding = new BindingSource();
        // Ticket UI controls / buttons
        private Button btnTicketAdd, btnTicketEdit, btnTicketRemove, btnTicketClear, btnTicketMarkCompleted, btnTicketPrintNew;

        // Search
        private TextBox txtSearchName, txtSearchFrom, txtSearchTo, txtSearchDonor, txtSearchMedallion; private CheckBox chkSearchTickets, chkSearchOps; private Button btnSearchRun, btnSearchClear, btnSearchExport; private DataGridView gridSearch; private BindingSource searchBinding = new BindingSource(); private readonly BindingList<SearchRow> searchRows = new BindingList<SearchRow>(); private bool searchBuilt = false;
        private class SearchRow { public string Type { get; set; } public string DonorId { get; set; } public string Name { get; set; } public string MedallionId { get; set; } public string Date { get; set; } public string Seq { get; set; } public string Weight { get; set; } public string Operator { get; set; } public string Notes { get; set; } public object Source { get; set; } }

        // Users
        private DataGridView gridUsers; private BindingSource usersBinding = new BindingSource(); private List<UserView> userView = new List<UserView>(); private class UserView { public int Id { get; set; } public string Username { get; set; } public string Role { get; set; } public bool Active { get; set; } public DateTime Created { get; set; } public string Perms { get; set; } }
        
        // Printing fields reinstated
        private static readonly Tuple<string,int>[] _opsCols = new Tuple<string,int>[] {
            Tuple.Create("Date/Time Cremation Start",140),
            Tuple.Create("Date/Time Cremation Complete",140),
            Tuple.Create("Name of Deceased",200),
            Tuple.Create("ID Disc Number",90),
            Tuple.Create("Sequence #",90),
            Tuple.Create("Operator",80),
            Tuple.Create("Weight (lbs)",80)
        };
        private Font _opsTitleFont = new Font("Segoe UI",14,FontStyle.Bold);
        private Font _opsSubFont = new Font("Segoe UI",9,FontStyle.Regular);
        private Font _opsHeaderFont = new Font("Segoe UI",8,FontStyle.Bold);
        private Font _opsRowFont = new Font("Segoe UI",8,FontStyle.Regular);
        private int _opsRowHeight = 18;
        
        // Printing
        private PrintDocument ticketPrintDoc, opsPrintDoc, opsDayPrintDoc; private TicketRow _printTicketTemp; private int _opsPrintIndex; private List<OpsRow> _opsDayList; private int _opsDayIndex; private bool _lastHasMorePages;
        // Ticket print helper state (watermark + flags). _ticketsToPrint and _ticketPrintIndex declared earlier in Tickets region.
        private Image _ticketWatermark; private bool _ticketWatermarkTried; // watermark caching
        private void EnsureTicketWatermark()
        {
            if (_ticketWatermark != null || _ticketWatermarkTried) return;
            _ticketWatermarkTried = true;
            try
            {
                // Look for watermark.png in application folder first, then exports
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] candidates = new[] { Path.Combine(appDir, "watermark.png"), Path.Combine(ExportDir, "watermark.png") };
                foreach (var p in candidates)
                {
                    if (File.Exists(p)) { _ticketWatermark = Image.FromFile(p); break; }
                }
            }
            catch { /* ignore */ }
        }

        public Form1() { InitializeComponent(); }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(ExportDir);
                if (ModifierKeys == Keys.Control && MessageBox.Show("Reset user store?", "Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) UserStore.Reset();
                BootstrapAdminIfNeeded();
                _appConfig = AppConfig.Load();
                if (!ShowLogin()) { Close(); return; }
                lblStatus.Text = $"Signed in as {_currentUser.Username} ({_currentUser.Role})";
                InitAccountMenu();
                BuildOpsTab(); BuildTicketTab(); BuildSearchTab();
                if (_currentUser.Role == "admin") { BuildUsersTab(); InitDbConfigUIState(); } else if (tabUsers != null) tabMain.TabPages.Remove(tabUsers);
                LoadAutosave(); ApplyPermissions(); SetupAutosave(); EnsurePrintDocs();
            }
            catch (Exception ex) { MessageBox.Show("Startup failed: " + ex.Message); Close(); }
        }

        #region Account / Auth
        private void InitAccountMenu()
        {
            accountDropDown.DropDownItems.Clear();
            accountDropDown.DropDownItems.Add(new ToolStripMenuItem("Change Password", null, (s, e) => SelfResetPassword()));
            accountDropDown.DropDownItems.Add(new ToolStripMenuItem("Set/Change Reset Phrase", null, (s, e) => SetResetPhrase()));
            accountDropDown.DropDownItems.Add(new ToolStripSeparator());
            accountDropDown.DropDownItems.Add(new ToolStripMenuItem("Logout", null, (s, e) => Logout()));
        }
        private void SelfResetPassword() { using (var dlg = new PasswordResetDialog(_currentUser.Username)) { if (dlg.ShowDialog(this) == DialogResult.OK) { if (dlg.NewPassword != dlg.ConfirmPassword) { MessageBox.Show("Mismatch"); return; } if (string.IsNullOrEmpty(dlg.NewPassword)) { MessageBox.Show("Password required"); return; } UserStore.SetPassword(_currentUser.Id, dlg.NewPassword); MessageBox.Show("Changed. Please login again."); Logout(); } } }
        private void Logout() { _currentUser = null; if (!ShowLogin()) { Close(); return; } lblStatus.Text = $"Signed in as {_currentUser.Username} ({_currentUser.Role})"; if (_currentUser.Role == "admin" && !tabMain.TabPages.Contains(tabUsers)) BuildUsersTab(); else if (_currentUser.Role != "admin" && tabMain.TabPages.Contains(tabUsers)) tabMain.TabPages.Remove(tabUsers); ApplyPermissions(); }
        private void BootstrapAdminIfNeeded() { if (UserStore.AnyUser()) return; MessageBox.Show("Create initial admin."); while (true) { using (var dlg = new AdminCreateDialog()) { if (dlg.ShowDialog(this) != DialogResult.OK) continue; if (string.IsNullOrWhiteSpace(dlg.Username) || string.IsNullOrEmpty(dlg.Password)) { MessageBox.Show("Required"); continue; } try { UserStore.CreateUser(dlg.Username.Trim(), dlg.Password, "admin"); break; } catch (Exception ex) { MessageBox.Show(ex.Message); } } } }
        private bool ShowLogin()
        {
            while (true)
            {
                var (presetUser,presetRemember)=LoadRememberedUser();
                using (var dlg = new LoginDialog(presetUser, presetRemember))
                {
                    var result = dlg.ShowDialog(this);
                    if (result == DialogResult.Cancel) return false;
                    if (result == DialogResult.Retry && dlg.TriggerReset)
                    {
                        using (var r = new ResetPhraseDialog(dlg.UsernameText))
                        {
                            if (r.ShowDialog(this)==DialogResult.OK)
                            {
                                if (r.NewPassword!=r.Confirm) { MessageBox.Show("Mismatch"); continue; }
                                if (string.IsNullOrWhiteSpace(r.NewPassword)) { MessageBox.Show("Password required"); continue; }
                                if (UserStore.ResetPasswordWithPhrase(r.Username,r.Phrase,r.NewPassword))
                                { MessageBox.Show("Password reset. Sign in."); }
                                else MessageBox.Show("Reset failed.");
                            }
                        }
                        continue; // loop back to login
                    }
                    UserRecord rec;
                    if (!UserStore.Verify(dlg.UsernameText.Trim(), dlg.PasswordText, out rec)) { MessageBox.Show("Invalid login"); continue; }
                    _currentUser = rec; RefreshCachedPerms(); lblStatus.Text = $"Signed in as {_currentUser.Username} ({_currentUser.Role})"; ApplyPermissions(); SaveRememberedUser(dlg.UsernameText.Trim(), dlg.Remember); return true;
                }
            }
        }
        private void SetResetPhrase()
        {
            if (_currentUser==null) return;
            using (var dlg = new SimplePromptDialog("Reset Phrase", "Phrase (blank to clear)", "Confirm", false))
            {
                if (dlg.ShowDialog(this)==DialogResult.OK)
                {
                    if (dlg.Value1!=dlg.Value2) { MessageBox.Show("Mismatch"); return; }
                    UserStore.SetResetPhrase(_currentUser.Id, dlg.Value1);
                    MessageBox.Show(string.IsNullOrWhiteSpace(dlg.Value1)?"Phrase cleared":"Phrase saved");
                }
            }
        }
        #endregion

        #region DB Config
        private void InitDbConfigUIState()
        {
            rbDbInternal.CheckedChanged += (s, e) => { if (rbDbInternal.Checked) txtDbConn.Enabled = false; };
            rbDbExternal.CheckedChanged += (s, e) => { if (rbDbExternal.Checked) txtDbConn.Enabled = true; };
            txtDbConn.Enabled = rbDbExternal.Checked;
        }

        private void EnsureDbConfigControls()
        {
            if (rbDbInternal != null) return;

            rbDbInternal = new RadioButton { Text = "Internal", Location = new Point(8, 48), AutoSize = true };
            rbDbExternal = new RadioButton { Text = "External", Location = new Point(100, 48), AutoSize = true };
            txtDbConn = new TextBox { Location = new Point(8, 80), Width = 400 };
            btnDbTest = new Button { Text = "Test", Location = new Point(420, 78), Width = 60 };
            btnDbSave = new Button { Text = "Save", Location = new Point(490, 78), Width = 60 };
            lblDbCfgStatus = new Label { Text = "", Location = new Point(560, 82), AutoSize = true };

            if (tabUsers != null)
            {
                tabUsers.Controls.AddRange(new Control[] { rbDbInternal, rbDbExternal, txtDbConn, btnDbTest, btnDbSave, lblDbCfgStatus });
            }

            btnDbTest.Click += btnDbTest_Click;
            btnDbSave.Click += btnDbSave_Click;

            rbDbInternal.CheckedChanged += (s, e) => { if (rbDbInternal.Checked) txtDbConn.Enabled = false; };
            rbDbExternal.CheckedChanged += (s, e) => { if (rbDbExternal.Checked) txtDbConn.Enabled = true; };
            txtDbConn.Enabled = rbDbExternal.Checked;
        }

        private void btnDbTest_Click(object sender, EventArgs e) { }
        private void btnDbSave_Click(object sender, EventArgs e) { }
        #endregion

        #region Ops
        private void BuildOpsTab()
        {
            tabOps.Controls.Clear();
            var topPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };
            btnOpsAdd = new Button { Text = "Add" }; btnOpsAdd.Click += (s, e) => OpsAdd();
            btnOpsEdit = new Button { Text = "Edit" }; btnOpsEdit.Click += (s, e) => OpsEdit();
            btnOpsRemove = new Button { Text = "Remove" }; btnOpsRemove.Click += (s, e) => OpsRemove();
            btnOpsClear = new Button { Text = "Clear" }; btnOpsClear.Click += (s, e) => { if (MessageBox.Show("Clear all operations?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { opsRows.Clear(); _dirty = true; } };
            topPanel.Controls.AddRange(new Control[] { btnOpsAdd, btnOpsEdit, btnOpsRemove, btnOpsClear });
            gridOps = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            opsBinding.DataSource = opsRows; gridOps.DataSource = opsBinding;
            gridOps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OpsRow.Start), HeaderText = "Start", Width = 120 });
            gridOps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OpsRow.Complete), HeaderText = "Complete", Width = 120 });
            gridOps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OpsRow.Name), HeaderText = "Name", Width = 160 });
            gridOps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OpsRow.IdDisc), HeaderText = "ID Disc", Width = 80 });
            gridOps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OpsRow.Seq), HeaderText = "Seq", Width = 60 });
            gridOps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OpsRow.Oper), HeaderText = "Oper", Width = 60 });
            gridOps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OpsRow.Weight), HeaderText = "Wt", Width = 60 });
            gridOps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(OpsRow.Notes), HeaderText = "Notes", Width = 200 });
            tabOps.Controls.Add(gridOps);
            tabOps.Controls.Add(topPanel);
            EnsureDbConfigControls();
        }
        private void OpsAdd() { using (var dlg = new OpsEditDialog(null)) { if (dlg.ShowDialog(this) == DialogResult.OK) { var v = dlg.Value; opsRows.Add(new OpsRow { Start = v.Start, Complete = v.Complete, Name = v.Name, IdDisc = v.IdDisc, Seq = v.Seq, Oper = v.Oper, Weight = v.Weight, Notes = v.Notes }); _dirty = true; } } }
        private void OpsEdit() { if (gridOps?.CurrentRow == null) return; var row = gridOps.CurrentRow.DataBoundItem as OpsRow; if (row == null) return; using (var dlg = new OpsEditDialog(row)) { if (dlg.ShowDialog(this) == DialogResult.OK) { var v = dlg.Value; row.Start = v.Start; row.Complete = v.Complete; row.Name = v.Name; row.IdDisc = v.IdDisc; row.Seq = v.Seq; row.Oper = v.Oper; row.Weight = v.Weight; row.Notes = v.Notes; opsBinding.ResetCurrentItem(); _dirty = true; } } }
        private void OpsRemove() { if (gridOps?.CurrentRow == null) return; var row = gridOps.CurrentRow.DataBoundItem as OpsRow; if (row == null) return; if (MessageBox.Show("Remove selected operation?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { opsRows.Remove(row); _dirty = true; } }
        #endregion

        #region Tickets
        private void BuildTicketTab()
        {
            tabTicket.Controls.Clear();
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(5) };
            btnTicketAdd = new Button { Text = "Add" }; btnTicketAdd.Click += (s, e) => TicketAdd();
            btnTicketEdit = new Button { Text = "Edit" }; btnTicketEdit.Click += (s, e) => TicketEdit();
            btnTicketRemove = new Button { Text = "Remove" }; btnTicketRemove.Click += (s, e) => TicketRemove();
            btnTicketMarkCompleted = new Button { Text = "Mark Completed" }; btnTicketMarkCompleted.Click += (s, e) => TicketMarkCompleted();
            btnTicketPrintNew = new Button { Text = "Print New" }; btnTicketPrintNew.Click += (s, e) => TicketPrintNew();
            btnTicketClear = new Button { Text = "Clear" }; btnTicketClear.Click += (s, e) => { if (MessageBox.Show("Clear all tickets?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { ticketRows.Clear(); _dirty = true; } };
            top.Controls.AddRange(new Control[] { btnTicketAdd, btnTicketEdit, btnTicketRemove, btnTicketMarkCompleted, btnTicketPrintNew, btnTicketClear });
            gridTickets = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            ticketBinding.DataSource = ticketRows; gridTickets.DataSource = ticketBinding;
            if (gridTickets.Columns.Count == 0)
            {
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.Status), HeaderText = "Status", Width = 70 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.DonorId), HeaderText = "Donor", Width = 80 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.DecedentName), HeaderText = "Name", Width = 160 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.DateCrem), HeaderText = "Date Crem", Width = 90 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.MedallionId), HeaderText = "Medallion", Width = 90 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.Weight), HeaderText = "Wt", Width = 50 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.CremStart), HeaderText = "Crem Start", Width = 90 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.CremEnd), HeaderText = "Crem End", Width = 90 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.CreatedBy), HeaderText = "Created By", Width = 90 });
                gridTickets.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(TicketRow.Notes), HeaderText = "Notes", Width = 200 });
            }
            tabTicket.Controls.Add(gridTickets);
            tabTicket.Controls.Add(top);
            EnsureDbConfigControls();
        }
        private void TicketAdd() { using (var dlg = new TicketEditDialog(null)) { if (dlg.ShowDialog(this) == DialogResult.OK) { var v = dlg.Value; ticketRows.Add(new TicketRow { DonorId = v.DonorId, ValidAuthDate = v.ValidAuthDate, AuthOnFile = v.AuthOnFile, PermitOnFile = v.PermitOnFile, DateCrem = v.DateCrem, DateDeath = v.DateDeath, DecedentName = v.DecedentName, ReturnAshes = v.ReturnAshes, Weight = v.Weight, MedallionId = v.MedallionId, CremStart = v.CremStart, StartInitial = v.StartInitial, CremEnd = v.CremEnd, EndInitial = v.EndInitial, DOB = v.DOB, DateProcessed = v.DateProcessed, ProcInitial = v.ProcInitial, RetortSeq = v.RetortSeq, Notes = v.Notes, TicketIssueDate = v.TicketIssueDate, TicketInitials = v.TicketInitials, LabeledBy = v.LabeledBy, CreatedBy = _currentUser?.Username, CreatedAt = DateTime.UtcNow, IsNew = true, IsCompleted = false }); _dirty = true; ticketBinding.ResetBindings(false); } } }
        private void TicketEdit() { if (gridTickets?.CurrentRow == null) return; var row = gridTickets.CurrentRow.DataBoundItem as TicketRow; if (row == null) return; using (var dlg = new TicketEditDialog(row)) { if (dlg.ShowDialog(this) == DialogResult.OK) { var v = dlg.Value; row.DonorId = v.DonorId; row.ValidAuthDate = v.ValidAuthDate; row.AuthOnFile = v.AuthOnFile; row.PermitOnFile = v.PermitOnFile; row.DateCrem = v.DateCrem; row.DateDeath = v.DateDeath; row.DecedentName = v.DecedentName; row.ReturnAshes = v.ReturnAshes; row.Weight = v.Weight; row.MedallionId = v.MedallionId; row.CremStart = v.CremStart; row.StartInitial = v.StartInitial; row.CremEnd = v.CremEnd; row.EndInitial = v.EndInitial; row.DOB = v.DOB; row.DateProcessed = v.DateProcessed; row.ProcInitial = v.ProcInitial; row.RetortSeq = v.RetortSeq; row.Notes = v.Notes; row.TicketIssueDate = v.TicketIssueDate; row.TicketInitials = v.TicketInitials; row.LabeledBy = v.LabeledBy; _dirty = true; ticketBinding.ResetCurrentItem(); } } }
        private void TicketRemove() { if (gridTickets?.CurrentRow == null) return; var row = gridTickets.CurrentRow.DataBoundItem as TicketRow; if (row == null) return; if (MessageBox.Show("Remove selected ticket?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { ticketRows.Remove(row); _dirty = true; } }
        private void TicketMarkCompleted() { if (gridTickets?.CurrentRow == null) return; var row = gridTickets.CurrentRow.DataBoundItem as TicketRow; if (row == null) return; if (!row.IsCompleted) { row.IsCompleted = true; row.IsNew = false; _dirty = true; ticketBinding.ResetCurrentItem(); } }
        private List<TicketRow> _ticketsToPrint; private int _ticketPrintIndex; private bool _printTicketForms;
        private void TicketPrintNew()
        {
            string userFilter = null;
            using (var dlg = new SimplePromptDialog("Print New Tickets", "Created By (blank=all)", "(leave blank)", false))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) userFilter = dlg.Value1.Trim(); else return;
            }
            var list = ticketRows.Where(t => t.IsNew && (string.IsNullOrEmpty(userFilter) || string.Equals(t.CreatedBy, userFilter, StringComparison.OrdinalIgnoreCase))).ToList();
            if (list.Count == 0) { MessageBox.Show("No matching new tickets."); return; }
            EnsurePrintDocs();
            if (!ShowPrintDialog(ticketPrintDoc)) return; // user cancelled
            _ticketsToPrint = list; _ticketPrintIndex = 0; _printTicketForms = true; ticketPrintDoc.DocumentName = "Ticket Forms"; ticketPrintDoc.Print();
        }
        #endregion

        #region Search
        private void BuildSearchTab()
        {
            tabSearch.Controls.Clear();
            var criteria = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(4), AutoScroll = true };
            var toolTip = new ToolTip();
            txtSearchName = new TextBox { Width = 120 }; toolTip.SetToolTip(txtSearchName, "Name contains");
            txtSearchDonor = new TextBox { Width = 80 }; toolTip.SetToolTip(txtSearchDonor, "Donor ID contains");
            txtSearchMedallion = new TextBox { Width = 90 }; toolTip.SetToolTip(txtSearchMedallion, "Medallion ID contains");
            txtSearchFrom = new TextBox { Width = 80 }; toolTip.SetToolTip(txtSearchFrom, "From date (optional)");
            txtSearchTo = new TextBox { Width = 80 }; toolTip.SetToolTip(txtSearchTo, "To date (optional)");
            chkSearchTickets = new CheckBox { Text = "Tickets", Checked = true };
            chkSearchOps = new CheckBox { Text = "Ops", Checked = true };
            btnSearchRun = new Button { Text = "Search" }; btnSearchRun.Click += (s, e) => RunSearch();
            btnSearchClear = new Button { Text = "Clear" }; btnSearchClear.Click += (s, e) => { searchRows.Clear(); };
            criteria.Controls.AddRange(new Control[] { txtSearchName, txtSearchDonor, txtSearchMedallion, txtSearchFrom, txtSearchTo, chkSearchTickets, chkSearchOps, btnSearchRun, btnSearchClear });
            gridSearch = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false };
            searchBinding.DataSource = searchRows; gridSearch.DataSource = searchBinding;
            if (gridSearch.Columns.Count == 0)
            {
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.Type), HeaderText = "Type", Width = 60 });
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.DonorId), HeaderText = "Donor", Width = 70 });
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.Name), HeaderText = "Name", Width = 160 });
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.MedallionId), HeaderText = "Medallion", Width = 90 });
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.Date), HeaderText = "Date", Width = 90 });
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.Seq), HeaderText = "Seq", Width = 60 });
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.Weight), HeaderText = "Wt", Width = 50 });
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.Operator), HeaderText = "Oper", Width = 60 });
                gridSearch.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(SearchRow.Notes), HeaderText = "Notes", Width = 200 });
            }
            tabSearch.Controls.Add(gridSearch);
            tabSearch.Controls.Add(criteria);
            EnsureDbConfigControls();
        }
        private void RunSearch()
        {
            searchRows.Clear();
            DateTime fromDt, toDt; bool hasFrom = DateTime.TryParse(txtSearchFrom.Text, out fromDt); bool hasTo = DateTime.TryParse(txtSearchTo.Text, out toDt);
            if (chkSearchTickets.Checked)
            {
                foreach (var t in ticketRows)
                {
                    if (!string.IsNullOrWhiteSpace(txtSearchName.Text) && (t.DecedentName ?? "").IndexOf(txtSearchName.Text, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (!string.IsNullOrWhiteSpace(txtSearchDonor.Text) && (t.DonorId ?? "").IndexOf(txtSearchDonor.Text, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (!string.IsNullOrWhiteSpace(txtSearchMedallion.Text) && (t.MedallionId ?? "").IndexOf(txtSearchMedallion.Text, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    DateTime dt;
                    if (hasFrom || hasTo)
                    {
                        if (!DateTime.TryParse(t.DateCrem, out dt)) continue;
                        if (hasFrom && dt < fromDt) continue;
                        if (hasTo && dt > toDt) continue;
                    }
                    searchRows.Add(new SearchRow { Type = "Ticket", DonorId = t.DonorId, Name = t.DecedentName, MedallionId = t.MedallionId, Date = t.DateCrem, Seq = t.RetortSeq, Weight = t.Weight, Operator = t.StartInitial, Notes = t.Notes, Source = t });
                }
            }
            if (chkSearchOps.Checked)
            {
                foreach (var o in opsRows)
                {
                    if (!string.IsNullOrWhiteSpace(txtSearchName.Text) && (o.Name ?? "").IndexOf(txtSearchName.Text, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (!string.IsNullOrWhiteSpace(txtSearchMedallion.Text)) continue; // ops have no medallion
                    DateTime dt;
                    if (hasFrom || hasTo)
                    {
                        if (!DateTime.TryParse(o.Start, out dt)) continue;
                        if (hasFrom && dt < fromDt) continue;
                        if (hasTo && dt > toDt) continue;
                    }
                    searchRows.Add(new SearchRow { Type = "Ops", Name = o.Name, Date = o.Start, Seq = o.Seq, Weight = o.Weight, Operator = o.Oper, Notes = o.Notes, Source = o });
                }
            }
            searchBinding.ResetBindings(false);
        }
        #endregion

        #region Users
        private void BuildUsersTab()
        {
            tabUsers.Controls.Clear();
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };
            var btnReload = new Button { Text = "Reload" }; btnReload.Click += (s, e) => LoadUsers();
            var btnPerms = new Button { Text = "Permissions" }; btnPerms.Click += (s, e) => EditUserPerms();
            top.Controls.AddRange(new Control[] { btnReload, btnPerms });
            gridUsers = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            usersBinding.DataSource = userView; gridUsers.DataSource = usersBinding;
            gridUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserView.Username), HeaderText = "Username", Width = 120 });
            gridUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserView.Role), HeaderText = "Role", Width = 60 });
            gridUsers.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(UserView.Active), HeaderText = "Active", Width = 50 });
            gridUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserView.Created), HeaderText = "Created", Width = 120 });
            gridUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserView.Perms), HeaderText = "Perms", Width = 200 });
            tabUsers.Controls.Add(gridUsers); tabUsers.Controls.Add(top);
            EnsureDbConfigControls();
            LoadUsers();
        }
        private void LoadUsers()
        {
            userView.Clear();
            foreach (var u in UserStore.List())
            {
                userView.Add(new UserView { Id = u.Id, Username = u.Username, Role = u.Role, Active = u.Active, Created = u.CreatedAt, Perms = u.Perms });
            }
            usersBinding.ResetBindings(false);
        }
        private void EditUserPerms()
        {
            if (gridUsers?.CurrentRow == null) return; var uv = gridUsers.CurrentRow.DataBoundItem as UserView; if (uv == null) return;
            using (var dlg = new PermsDialog(uv.Username, uv.Perms))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    UserStore.SetPermissions(uv.Id, dlg.ResultPerms);
                    uv.Perms = dlg.ResultPerms; usersBinding.ResetCurrentItem();
                }
            }
        }
        #endregion

        #region Excel Export / Import
        private void btnOpsExport_Click(object sender, EventArgs e) { }
        private void btnOpsImport_Click(object sender, EventArgs e) { }
        private void btnTicketExport_Click(object sender, EventArgs e) { }
        private void btnTicketImport_Click(object sender, EventArgs e) { }
        #endregion

        #region Print
        private void EnsurePrintDocs()
        {
            if (ticketPrintDoc == null) { ticketPrintDoc = new PrintDocument(); ticketPrintDoc.BeginPrint += TicketPrintDoc_BeginPrint; ticketPrintDoc.PrintPage += TicketPrintDoc_PrintPage; }
            if (opsPrintDoc == null) { opsPrintDoc = new PrintDocument(); opsPrintDoc.BeginPrint += OpsPrintDoc_BeginPrint; opsPrintDoc.PrintPage += OpsPrintDoc_PrintPage; }
            if (opsDayPrintDoc == null) { opsDayPrintDoc = new PrintDocument(); opsDayPrintDoc.BeginPrint += OpsDayPrintDoc_BeginPrint; opsDayPrintDoc.PrintPage += OpsDayPrintDoc_PrintPage; }
        }
        private void OpsPrintDoc_BeginPrint(object sender, PrintEventArgs e) { _opsPrintIndex = 0; }
        private void OpsPrintDoc_PrintPage(object sender, PrintPageEventArgs e) { e.HasMorePages = false; }
        private void OpsDayPrintDoc_BeginPrint(object sender, PrintEventArgs e) { _opsDayIndex = 0; }
        private void OpsDayPrintDoc_PrintPage(object sender, PrintPageEventArgs e) { e.HasMorePages = false; }
        private bool ShowPrintDialog(PrintDocument doc)
        {
            using (var dlg = new PrintDialog { Document = doc, UseEXDialog = true })
            {
                return dlg.ShowDialog(this) == DialogResult.OK;
            }
        }
        private void btnOpsPrint_Click(object sender, EventArgs e)
        {
            EnsurePrintDocs(); if (!ShowPrintDialog(opsPrintDoc)) return; opsPrintDoc.Print();
        }
        private void btnOpsPrintDay_Click(object sender, EventArgs e)
        {
            EnsurePrintDocs(); if (!ShowPrintDialog(opsDayPrintDoc)) return; opsDayPrintDoc.Print();
        }
        private void btnTicketPrint_Click(object sender, EventArgs e)
        {
            if (gridTickets?.CurrentRow == null) { MessageBox.Show("Select a ticket first."); return; }
            var row = gridTickets.CurrentRow.DataBoundItem as TicketRow; if (row == null) return;
            _ticketsToPrint = new List<TicketRow> { row }; _ticketPrintIndex = 0; _printTicketForms = true; EnsurePrintDocs();
            if (!ShowPrintDialog(ticketPrintDoc)) return; ticketPrintDoc.DocumentName = "Ticket"; ticketPrintDoc.Print();
        }
        #endregion

        #region Data Save / Autosave
        private void SetupAutosave()
        {
            autosaveTimer = new Timer { Interval = 30000 }; autosaveTimer.Tick += AutosaveTimer_Tick; autosaveTimer.Start();
        }
        private void LoadAutosave()
        {
            var dir = new DirectoryInfo(AutosaveDir);
            if (!dir.Exists) return;
            var files = dir.GetFiles("*.json").OrderByDescending(f => f.LastWriteTimeUtc).ToArray();
            if (files.Length == 0) return;
            var latest = files[0];
            if (MessageBox.Show("Restore from autosave: " + latest.Name + "?", "Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var json = File.ReadAllText(latest.FullName);
                    var data = Deserialize<FormData>(json);
                    if (data == null) throw new Exception("Invalid data");
                    RestoreData(data);
                    MessageBox.Show("Restored from autosave.");
                }
                catch (Exception ex) { MessageBox.Show("Restore failed: " + ex.Message); }
            }
        }
        private void AutosaveTimer_Tick(object sender, EventArgs e)
        {
            if (!_dirty) return;
            try
            {
                var data = CollectFormData();
                var json = Serialize(data);
                Directory.CreateDirectory(AutosaveDir);
                var fileName = "autosave_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss") + ".json";
                var target = Path.Combine(AutosaveDir, fileName);
                var temp = Path.Combine(AutosaveDir, Guid.NewGuid().ToString() + ".tmp");
                File.WriteAllText(temp, json);
                if (File.Exists(target)) File.Delete(target);
                File.Move(temp, target);
                _dirty = false;
                lblStatus.Text = "Data autosaved at " + DateTime.UtcNow.ToString("g");
            }
            catch (Exception ex) { MessageBox.Show("Autosave failed: " + ex.Message); }
        }
        private void btnSave_Click(object sender, EventArgs e) { }
        #endregion

        #region Ops Print
        private void TicketPrintDoc_BeginPrint(object sender, PrintEventArgs e)
        {
            _ticketPrintIndex = 0;
            // Force Legal size (8.5 x 14 inches) portrait
            try
            {
                var legal = new PaperSize("Legal", 850, 1400); // hundredths of an inch
                ticketPrintDoc.DefaultPageSettings.PaperSize = legal;
                ticketPrintDoc.DefaultPageSettings.Margins = new Margins(50, 50, 60, 60); // 0.5" left/right, ~0.6" top/bottom
                ticketPrintDoc.DefaultPageSettings.Landscape = false;
            }
            catch { }
            EnsureTicketWatermark();
        }
        private void TicketPrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (!_printTicketForms || _ticketsToPrint == null || _ticketPrintIndex >= _ticketsToPrint.Count) { e.HasMorePages = false; return; }
            var t = _ticketsToPrint[_ticketPrintIndex];
            var g = e.Graphics; var bounds = e.MarginBounds;
            // Draw watermark first (centered, scaled, translucent)
            if (_ticketWatermark != null)
            {
                try
                {
                    float scale = Math.Min((float)bounds.Width / _ticketWatermark.Width, (float)bounds.Height / _ticketWatermark.Height) * 0.9f;
                    int w = (int)(_ticketWatermark.Width * scale);
                    int h = (int)(_ticketWatermark.Height * scale);
                    int x = bounds.Left + (bounds.Width - w) / 2;
                    int yWM = bounds.Top + (bounds.Height - h) / 2;
                    using (var ia = new System.Drawing.Imaging.ImageAttributes())
                    {
                        var cm = new System.Drawing.Imaging.ColorMatrix();
                        cm.Matrix33 = 0.12f; // opacity
                        ia.SetColorMatrix(cm, System.Drawing.Imaging.ColorMatrixFlag.Default, System.Drawing.Imaging.ColorAdjustType.Bitmap);
                        g.DrawImage(_ticketWatermark, new Rectangle(x, yWM, w, h), 0, 0, _ticketWatermark.Width, _ticketWatermark.Height, GraphicsUnit.Pixel, ia);
                    }
                }
                catch { }
            }
            var labelFont = new Font("Segoe UI", 9, FontStyle.Regular);
            var valueFont = new Font("Segoe UI", 9, FontStyle.Bold);
            int xLeft = bounds.Left; int xRight = bounds.Left + bounds.Width / 2 + 10; int y = bounds.Top;
            int colWidth = bounds.Width / 2 - 30; int vSpacing = 28;
            void FieldBlock(ref int yRef, int x, string label, string value, int totalWidth)
            {
                int labelW = TextRenderer.MeasureText(g, label, labelFont).Width;
                int minUnderline = 90;
                int underlineStart = x + labelW + 6;
                int underlineWidth = Math.Max(minUnderline, totalWidth - (labelW + 6));
                int baselineY = yRef + labelFont.Height - 2;
                g.DrawString(label, labelFont, Brushes.Gray, x, yRef);
                g.DrawLine(Pens.Gray, underlineStart, baselineY, underlineStart + underlineWidth, baselineY);
                if (!string.IsNullOrWhiteSpace(value)) g.DrawString(value, valueFont, Brushes.Black, underlineStart, baselineY - valueFont.Height - 2);
                yRef += vSpacing;
            }
            // Left column
            FieldBlock(ref y, xLeft, "Donor ID", t.DonorId, colWidth);
            FieldBlock(ref y, xLeft, "Date of Valid Cremation Auth:", t.ValidAuthDate, colWidth);
            FieldBlock(ref y, xLeft, "Cremation authorization on file:", t.AuthOnFile, colWidth);
            FieldBlock(ref y, xLeft, "Burial Transit Permit and/or Death Certificate on file:", t.PermitOnFile, colWidth);
            int yRight = bounds.Top + vSpacing * 4; // sync point for right column
            FieldBlock(ref y, xLeft, "Date of Cremation", t.DateCrem, colWidth);
            void FieldRight(string label, string value) { FieldBlock(ref yRight, xRight, label, value, colWidth); }
            FieldRight("Date of Death", t.DateDeath);
            FieldBlock(ref y, xLeft, "Decedent Name", t.DecedentName, colWidth);
            FieldBlock(ref y, xLeft, "Weight (lbs)", t.Weight, colWidth);
            FieldBlock(ref y, xLeft, "Medallion ID", t.MedallionId, colWidth);
            FieldBlock(ref y, xLeft, "Date of Birth", t.DOB, colWidth);
            FieldBlock(ref y, xLeft, "Date Processed", t.DateProcessed, colWidth);
            FieldRight("Return Ashes:", t.ReturnAshes);
            FieldRight("Cremation Start", t.CremStart);
            FieldRight("Initial", t.StartInitial);
            FieldRight("Cremation End", t.CremEnd);
            FieldRight("Initial", t.EndInitial);
            FieldRight("Retort & Sequence", t.RetortSeq);
            // Notes
            int usedY = Math.Max(y, yRight);
            int notesTop = usedY + 6; g.DrawString("Special Instructions or Notes:", labelFont, Brushes.Gray, xLeft, notesTop); notesTop += labelFont.Height + 2; int notesHeight = 90;
            g.DrawRectangle(Pens.Gray, xLeft, notesTop, bounds.Width - 20, notesHeight);
            if (!string.IsNullOrWhiteSpace(t.Notes)) g.DrawString(t.Notes, valueFont, Brushes.Black, new RectangleF(xLeft + 4, notesTop + 4, bounds.Width - 28, notesHeight - 8));
            // Footer
            int footerY = notesTop + notesHeight + 25; int footerColWidth = (bounds.Width - 40) / 3;
            void FooterField(int colIndex, string label, string value)
            {
                int fx = xLeft + colIndex * (footerColWidth + 20); int localY = footerY; FieldBlock(ref localY, fx, label, value, footerColWidth);
            }
            FooterField(0, "Ticket Issue Date", t.TicketIssueDate); FooterField(1, "Initials", t.TicketInitials); FooterField(2, "Labeled By", t.LabeledBy);
            _ticketPrintIndex++; e.HasMorePages = _ticketPrintIndex < _ticketsToPrint.Count; if (!e.HasMorePages) { _ticketsToPrint = null; _printTicketForms = false; }
        }
        #endregion

        private void ApplyPermissions()
        {
            bool canOps = HasPerm(Perm.OpsEdit);
            if (btnOpsAdd != null) { btnOpsAdd.Enabled = canOps; if (btnOpsEdit!=null) btnOpsEdit.Enabled = canOps; if (btnOpsRemove!=null) btnOpsRemove.Enabled = canOps; if (btnOpsClear!=null) btnOpsClear.Enabled = canOps; }
            bool canTicketBasic = HasPerm(Perm.TicketBasic) || _currentUser.Role == "admin";
            bool canTicketFinalize = HasPerm(Perm.TicketFinalize) || _currentUser.Role == "admin";
            if (btnTicketAdd != null)
            {
                btnTicketAdd.Enabled = canTicketBasic;
                if (btnTicketEdit != null) btnTicketEdit.Enabled = canTicketBasic;
                if (btnTicketRemove != null) btnTicketRemove.Enabled = canTicketBasic;
                if (btnTicketClear != null) btnTicketClear.Enabled = canTicketFinalize;
                if (btnTicketMarkCompleted != null) btnTicketMarkCompleted.Enabled = canTicketFinalize;
                if (btnTicketPrintNew != null) btnTicketPrintNew.Enabled = HasPerm(Perm.Print) || _currentUser.Role == "admin";
            }
        }
        private void RestoreData(FormData data) { /* placeholder for future */ }
        private FormData CollectFormData() { return new FormData(); }
        public class FormData { public string ExampleProperty { get; set; } }
        private void RefreshCachedPerms()
        {
            _currentPermSet.Clear();
            if (_currentUser == null) return;
            var perms = (_currentUser.Perms ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim());
            foreach (var p in perms) _currentPermSet.Add(p);
        }

        private string RememberFile => Path.Combine(ExportDir, "remember_user.txt");
        private (string user,bool remember) LoadRememberedUser()
        {
            try
            {
                if (File.Exists(RememberFile))
                {
                    var line = File.ReadAllText(RememberFile).Trim();
                    if (line.StartsWith("remember:")) { var parts=line.Substring(9).Split('|'); if (parts.Length==2) return (parts[0], parts[1]=="1"); }
                }
            } catch { }
            return (null,false);
        }
        private void SaveRememberedUser(string username,bool remember)
        {
            try
            {
                if (!remember) { if (File.Exists(RememberFile)) File.Delete(RememberFile); return; }
                Directory.CreateDirectory(ExportDir);
                File.WriteAllText(RememberFile, "remember:"+username+"|1");
            } catch { }
        }
    }
}
