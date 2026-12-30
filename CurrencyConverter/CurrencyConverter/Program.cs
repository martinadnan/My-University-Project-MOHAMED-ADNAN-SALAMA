using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public class RateFile
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
    }

    public interface IRateRepository
    {
        SortedList<DateTime, RateFile> LoadAll(string folder);
        void ImportFiles(string[] files, string folder);
    }

    public abstract class RateRepositoryBase : IRateRepository
    {
        protected readonly JavaScriptSerializer Serializer = new JavaScriptSerializer();
        public abstract SortedList<DateTime, RateFile> LoadAll(string folder);
        public abstract void ImportFiles(string[] files, string folder);
        protected RateFile ReadOne(string path)
        {
            var item = Serializer.Deserialize<RateFile>(File.ReadAllText(path));
            DateTime parsed;
            if (item == null || !DateTime.TryParseExact(item.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                throw new InvalidDataException("تاريخ الملف غير صحيح: " + Path.GetFileName(path));
            if (item.rates == null || !item.rates.ContainsKey("USD") || item.rates["USD"] != 1m)
                throw new InvalidDataException("يجب أن يحتوي الملف على USD بسعر 1.0");
            if (item.rates.Any(x => string.IsNullOrWhiteSpace(x.Key) || x.Value <= 0m))
                throw new InvalidDataException("توجد رموز أو أسعار عملات غير صالحة.");
            item.@base = string.IsNullOrWhiteSpace(item.@base) ? "USD" : item.@base;
            return item;
        }
    }

    public class JsonRateRepository : RateRepositoryBase
    {
        public override SortedList<DateTime, RateFile> LoadAll(string folder)
        {
            var result = new SortedList<DateTime, RateFile>();
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            foreach (string file in Directory.GetFiles(folder, "*.json"))
            {
                try { var item = ReadOne(file); var date = DateTime.ParseExact(item.date, "yyyy-MM-dd", CultureInfo.InvariantCulture); result[date] = item; }
                catch (Exception ex) { MessageBox.Show("تعذر قراءة " + Path.GetFileName(file) + "\n" + ex.Message, "ملف غير صالح", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            return result;
        }
        public override void ImportFiles(string[] files, string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string file in files)
            {
                var item = ReadOne(file);
                string destination = Path.Combine(folder, item.date + ".json");
                File.Copy(file, destination, true);
            }
        }
    }

    public class CurrencyConverterService
    {
        public decimal Convert(decimal amount, decimal sourceRate, decimal targetRate)
        {
            if (amount < 0 || sourceRate <= 0 || targetRate <= 0) throw new ArgumentException("تحقق من المبلغ وأسعار العملات.");
            return amount * (targetRate / sourceRate);
        }
    }

    public class FavoritesService
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();
        public IList<Tuple<string, string>> All { get { return pairs.AsReadOnly(); } }
        public bool Add(string from, string to)
        {
            if (pairs.Any(p => p.Item1 == from && p.Item2 == to)) return false;
            pairs.Add(Tuple.Create(from, to)); return true;
        }
        public void Remove(string from, string to) { pairs.RemoveAll(p => p.Item1 == from && p.Item2 == to); }
        public void Clear() { pairs.Clear(); }
    }

    public class HistoricalAnalysisService
    {
        public List<KeyValuePair<DateTime, decimal>> GetSeries(SortedList<DateTime, RateFile> archive, string currency, DateTime from, DateTime to)
        {
            return archive.Where(x => x.Key.Date >= from.Date && x.Key.Date <= to.Date && x.Value.rates.ContainsKey(currency))
                .Select(x => new KeyValuePair<DateTime, decimal>(x.Key, x.Value.rates[currency])).ToList();
        }
    }

    internal static class Program
    {
        [STAThread] static void Main()
        {
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }

    public class Ui
    {
        public static Color Navy = Color.FromArgb(24, 57, 88), Blue = Color.FromArgb(35, 112, 166), Light = Color.FromArgb(242, 246, 250);
        public static Label Label(string text, int x, int y, int w = 180, int h = 30, int size = 11)
        { return new Label { Text = text, Left = x, Top = y, Width = w, Height = h, Font = new Font("Tahoma", size), TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.Yes }; }
        public static Button Button(string text, int x, int y, int w = 150)
        { return new Button { Text = text, Left = x, Top = y, Width = w, Height = 36, BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Tahoma", 10), Cursor = Cursors.Hand }; }
        public static void Prepare(Form f, string title)
        { f.Text = title; f.Size = new Size(1050, 680); f.StartPosition = FormStartPosition.CenterScreen; f.BackColor = Light; f.Font = new Font("Tahoma", 10); f.RightToLeft = RightToLeft.Yes; f.RightToLeftLayout = true; }
        public static DataGridView Grid(int x, int y, int w, int h)
        { return new DataGridView { Left=x, Top=y, Width=w, Height=h, ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill, SelectionMode=DataGridViewSelectionMode.FullRowSelect, MultiSelect=false, RowHeadersVisible=false, BackgroundColor=Color.White, RightToLeft=RightToLeft.Yes }; }
    }

    public class LoginForm : Form
    {
        TextBox user = new TextBox(), pass = new TextBox();
        public LoginForm()
        {
            Ui.Prepare(this, "Currency Converter Application - تسجيل الدخول"); Width=650; Height=430;
            var card = new Panel { Left=90, Top=45, Width=455, Height=300, BackColor=Color.White, BorderStyle=BorderStyle.FixedSingle }; Controls.Add(card);
            card.Controls.Add(new Label { Text="نظام تحويل العملات", Left=30, Top=25, Width=390, Height=45, Font=new Font("Tahoma",20,FontStyle.Bold), TextAlign=ContentAlignment.MiddleCenter, ForeColor=Ui.Navy });
            card.Controls.Add(Ui.Label("اسم المستخدم", 275, 100, 130)); user.SetBounds(55,105,205,28); user.Text="Admin"; card.Controls.Add(user);
            card.Controls.Add(Ui.Label("كلمة المرور", 275, 150, 130)); pass.SetBounds(55,155,205,28); pass.PasswordChar='●'; card.Controls.Add(pass);
            var login=Ui.Button("تسجيل الدخول",55,210,350); login.Click += (s,e)=>{ if(user.Text.Trim()=="Admin" && pass.Text=="123"){ Hide(); using(var main=new MainForm()) main.ShowDialog(); Close(); } else { MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.","فشل الدخول",MessageBoxButtons.OK,MessageBoxIcon.Warning); pass.Clear(); pass.Focus(); } }; card.Controls.Add(login);
            AcceptButton=login;
        }
    }

    public class MainForm : Form
    {
        readonly string dataFolder;
        readonly JsonRateRepository repository = new JsonRateRepository(); readonly CurrencyConverterService converter = new CurrencyConverterService();
        readonly FavoritesService favorites = new FavoritesService(); readonly HistoricalAnalysisService analysis = new HistoricalAnalysisService();
        SortedList<DateTime,RateFile> archive; Panel content, sidebar; bool collapsed;
        public MainForm()
        {
            Ui.Prepare(this,"Currency Converter Application"); dataFolder = ResolveDataFolder(); archive=repository.LoadAll(dataFolder);
            sidebar=new Panel{Dock=DockStyle.Right,Width=205,BackColor=Ui.Navy}; Controls.Add(sidebar);
            content=new Panel{Dock=DockStyle.Fill,BackColor=Ui.Light}; Controls.Add(content);
            string[] names={"القائمة","الرئيسية","أسعار العملات","تحويل العملات","المفضلة","التحليل التاريخي","تسجيل الخروج"};
            for(int i=0;i<names.Length;i++){ string name=names[i]; var b=new Button{Text=name,Left=8,Top=12+i*58,Width=188,Height=45,FlatStyle=FlatStyle.Flat,BackColor=Ui.Navy,ForeColor=Color.White,Font=new Font("Tahoma",10)}; b.FlatAppearance.BorderSize=0; b.Click+=(s,e)=>Navigate(name); sidebar.Controls.Add(b); }
            ShowHome();
        }
        string ResolveDataFolder()
        {
            string outputData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            string projectData = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Data"));
            if (Directory.Exists(outputData) && Directory.GetFiles(outputData, "*.json").Length > 0) return outputData;
            if (Directory.Exists(projectData)) return projectData;
            Directory.CreateDirectory(outputData); return outputData;
        }
        void Navigate(string page){ if(page=="القائمة"){collapsed=!collapsed;sidebar.Width=collapsed?65:205;foreach(Control c in sidebar.Controls)c.Width=sidebar.Width-16;return;} if(page=="تسجيل الخروج"){favorites.Clear();Close();return;} if(page=="الرئيسية")ShowHome(); else if(page=="أسعار العملات")ShowRates(); else if(page=="تحويل العملات")ShowConverter(null); else if(page=="المفضلة")ShowFavorites(); else if(page=="التحليل التاريخي")ShowAnalysis(); }
        void Reset(string title){content.Controls.Clear();content.Controls.Add(Ui.Label(title,25,18,content.Width-55,42,18));}
        void ShowHome(){Reset("نظام تحويل العملات");content.Controls.Add(Ui.Label("مرحباً بك في نظام تحويل العملات",70,115,650,45,17));content.Controls.Add(Ui.Label("إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً",70,170,650,35,12));content.Controls.Add(Ui.Label("عدد ملفات الأسعار المحملة: "+archive.Count,70,225,500,30));content.Controls.Add(Ui.Label("اختر إحدى الوظائف من القائمة الجانبية",70,270,500,30));}
        void Reload(){archive=repository.LoadAll(dataFolder);}
        void ShowRates()
        {
            Reset("أسعار العملات"); var date=new ComboBox{Left=590,Top=75,Width=180,DropDownStyle=ComboBoxStyle.DropDownList}; foreach(var d in archive.Keys.Reverse())date.Items.Add(d.ToString("dd-MM-yyyy")); content.Controls.Add(Ui.Label("التاريخ",790,75,90));content.Controls.Add(date);
            var import=Ui.Button("استيراد JSON",45,72,150);import.Click+=(s,e)=>{using(var ofd=new OpenFileDialog{Filter="JSON files (*.json)|*.json",Multiselect=true})if(ofd.ShowDialog()==DialogResult.OK){try{repository.ImportFiles(ofd.FileNames,dataFolder);Reload();date.Items.Clear();foreach(var d in archive.Keys.Reverse())date.Items.Add(d.ToString("dd-MM-yyyy"));if(date.Items.Count>0)date.SelectedIndex=0;MessageBox.Show("تم استيراد الملفات بنجاح.");}catch(Exception ex){MessageBox.Show(ex.Message,"خطأ في الاستيراد");}}};content.Controls.Add(import);
            var grid=Ui.Grid(45,125,content.Width-90,390);grid.Columns.Add("Code","الرمز");grid.Columns.Add("Name","العملة");grid.Columns.Add("Rate","لكل دولار");content.Controls.Add(grid);
            date.SelectedIndexChanged+=(s,e)=>{grid.Rows.Clear();if(date.SelectedIndex<0)return;DateTime d=DateTime.ParseExact(date.SelectedItem.ToString(),"dd-MM-yyyy",CultureInfo.InvariantCulture);var item=archive[d];foreach(var r in item.rates.OrderBy(x=>x.Key))grid.Rows.Add(r.Key,CurrencyName(r.Key),r.Value.ToString("0.0000",CultureInfo.InvariantCulture));};
            if(date.Items.Count>0)date.SelectedIndex=0;else content.Controls.Add(Ui.Label("لا توجد ملفات أسعار. أضف ملفات JSON من زر الاستيراد.",200,180,600,40));
        }
        static string CurrencyName(string c){var n=new Dictionary<string,string>{{"USD","دولار أمريكي"},{"ILS","شيكل"},{"JOD","دينار أردني"},{"EGP","جنيه مصري"},{"SAR","ريال سعودي"},{"AED","درهم إماراتي"},{"KWD","دينار كويتي"},{"QAR","ريال قطري"},{"BHD","دينار بحريني"},{"OMR","ريال عماني"},{"TRY","ليرة تركية"}};return n.ContainsKey(c)?n[c]:c;}
        void ShowConverter(Tuple<string,string> preset)
        {
            Reset("تحويل العملات");if(archive.Count==0){content.Controls.Add(Ui.Label("لا توجد أسعار. يرجى استيراد ملفات JSON أولاً.",100,110,650,35));return;}
            var latest=archive.Last().Value;var codes=latest.rates.Keys.OrderBy(x=>x).ToArray();var from=new ComboBox{Left=330,Top=100,Width=230,DropDownStyle=ComboBoxStyle.DropDownList};var to=new ComboBox{Left=330,Top=235,Width=230,DropDownStyle=ComboBoxStyle.DropDownList};from.Items.AddRange(codes);to.Items.AddRange(codes);from.SelectedItem=preset==null?(codes.Contains("USD")?"USD":codes[0]):preset.Item1;to.SelectedItem=preset==null?(codes.Contains("ILS")?"ILS":codes[0]):preset.Item2;
            var amount=new TextBox{Left=330,Top=165,Width=230,Text="100"};var result=new TextBox{Left=330,Top=300,Width=230,ReadOnly=true};content.Controls.Add(Ui.Label("من عملة",590,100,120));content.Controls.Add(from);content.Controls.Add(Ui.Label("المبلغ",590,165,120));content.Controls.Add(amount);var swap=Ui.Button("تبديل العملات",330,200,230);content.Controls.Add(swap);content.Controls.Add(Ui.Label("إلى عملة",590,235,120));content.Controls.Add(to);content.Controls.Add(Ui.Label("المبلغ بعد التحويل",590,300,150));content.Controls.Add(result);
            var rateLabel=Ui.Label("",220,355,500,30,11);content.Controls.Add(rateLabel);
            Action calculate=()=>{decimal a;if(from.SelectedItem==null||to.SelectedItem==null||!decimal.TryParse(amount.Text,NumberStyles.Number,CultureInfo.CurrentCulture,out a)||a<0){result.Text="";return;}decimal value=converter.Convert(a,latest.rates[from.SelectedItem.ToString()],latest.rates[to.SelectedItem.ToString()]);result.Text=value.ToString("0.0000",CultureInfo.InvariantCulture)+" "+to.SelectedItem;rateLabel.Text="أحدث تاريخ للأسعار: "+latest.date+" | 1 "+from.SelectedItem+" = "+(latest.rates[to.SelectedItem.ToString()]/latest.rates[from.SelectedItem.ToString()]).ToString("0.000000",CultureInfo.InvariantCulture)+" "+to.SelectedItem;};
            from.SelectedIndexChanged+=(s,e)=>calculate();to.SelectedIndexChanged+=(s,e)=>calculate();amount.TextChanged+=(s,e)=>calculate();swap.Click+=(s,e)=>{var v=from.SelectedItem;from.SelectedItem=to.SelectedItem;to.SelectedItem=v;calculate();};var convert=Ui.Button("تحويل",330,400,110);convert.Click+=(s,e)=>calculate();content.Controls.Add(convert);var fav=Ui.Button("إضافة للمفضلة",450,400,160);fav.Click+=(s,e)=>{if(from.SelectedItem!=null&&to.SelectedItem!=null){bool added=favorites.Add(from.SelectedItem.ToString(),to.SelectedItem.ToString());MessageBox.Show(added?"تمت إضافة الزوج للمفضلة.":"هذا الزوج موجود مسبقاً.");}};content.Controls.Add(fav);calculate();
        }
        void ShowFavorites()
        {
            Reset("التحويلات المفضلة");var grid=Ui.Grid(45,95,content.Width-90,370);grid.Columns.Add("From","من عملة");grid.Columns.Add("To","إلى عملة");foreach(var p in favorites.All)grid.Rows.Add(p.Item1,p.Item2);content.Controls.Add(grid);
            var use=Ui.Button("استخدام الزوج",570,485,160);use.Click+=(s,e)=>{if(grid.CurrentRow!=null)ShowConverter(Tuple.Create(grid.CurrentRow.Cells[0].Value.ToString(),grid.CurrentRow.Cells[1].Value.ToString()));};content.Controls.Add(use);
            var del=Ui.Button("حذف المحدد",390,485,160);del.Click+=(s,e)=>{if(grid.CurrentRow!=null){favorites.Remove(grid.CurrentRow.Cells[0].Value.ToString(),grid.CurrentRow.Cells[1].Value.ToString());ShowFavorites();}};content.Controls.Add(del);grid.CellDoubleClick+=(s,e)=>{if(e.RowIndex>=0)ShowConverter(Tuple.Create(grid.Rows[e.RowIndex].Cells[0].Value.ToString(),grid.Rows[e.RowIndex].Cells[1].Value.ToString()));};
        }
        void ShowAnalysis()
        {
            Reset("التحليل التاريخي مقابل الدولار");if(archive.Count==0){content.Controls.Add(Ui.Label("لا توجد بيانات للتحليل. استورد ملفات JSON أولاً.",100,110,650,35));return;}
            var currency=new ComboBox{Left=610,Top=80,Width=150,DropDownStyle=ComboBoxStyle.DropDownList};currency.Items.AddRange(archive.Last().Value.rates.Keys.Where(x=>x!="USD").OrderBy(x=>x).ToArray());if(currency.Items.Count>0)currency.SelectedIndex=0;
            var from=new DateTimePicker{Left=610,Top=125,Width=150,Format=DateTimePickerFormat.Short};var to=new DateTimePicker{Left=610,Top=170,Width=150,Format=DateTimePickerFormat.Short};from.Value=archive.First().Key;to.Value=archive.Last().Key;
            content.Controls.Add(Ui.Label("العملة",790,80,100));content.Controls.Add(currency);content.Controls.Add(Ui.Label("من تاريخ",790,125,100));content.Controls.Add(from);content.Controls.Add(Ui.Label("إلى تاريخ",790,170,100));content.Controls.Add(to);
            var chart=new Chart{Left=45,Top=225,Width=content.Width-90,Height=310,BackColor=Color.White};var area=new ChartArea("Rates");area.AxisX.Title="التاريخ";area.AxisY.Title="وحدات العملة لكل دولار";area.AxisX.LabelStyle.Format="dd-MM";chart.ChartAreas.Add(area);var series=new Series("سعر الصرف"){ChartType=SeriesChartType.Line,BorderWidth=3,MarkerStyle=MarkerStyle.Circle,MarkerSize=8};chart.Series.Add(series);content.Controls.Add(chart);
            var stats=Ui.Label("",60,545,content.Width-120,30);content.Controls.Add(stats);var draw=Ui.Button("عرض الرسم",430,165,150);content.Controls.Add(draw);
            Action render=()=>{if(currency.SelectedItem==null)return;if(from.Value.Date>to.Value.Date){MessageBox.Show("تاريخ البداية يجب ألا يتجاوز تاريخ النهاية.");return;}var points=analysis.GetSeries(archive,currency.SelectedItem.ToString(),from.Value,to.Value);series.Points.Clear();foreach(var p in points)series.Points.AddXY(p.Key,p.Value);if(points.Count==0)stats.Text="لا توجد بيانات للعملة خلال الفترة المحددة.";else stats.Text=string.Format(CultureInfo.InvariantCulture,"عدد الأيام: {0} | أدنى سعر: {1:0.0000} | أعلى سعر: {2:0.0000} | المتوسط: {3:0.0000}",points.Count,points.Min(x=>x.Value),points.Max(x=>x.Value),points.Average(x=>x.Value));};draw.Click+=(s,e)=>render();render();
        }
    }
}
