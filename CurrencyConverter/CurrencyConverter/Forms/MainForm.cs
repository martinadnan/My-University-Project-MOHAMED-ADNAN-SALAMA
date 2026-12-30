
using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public class MainForm : Form
    {
        private Panel sidebar;
        private Panel content;
        private Label pageTitle;

        private bool isCollapsed = false;

        private Button btnCollapse;
        private Button btnHome;
        private Button btnRates;
        private Button btnConverter;
        private Button btnFavorites;
        private Button btnAnalysis;
        private Button btnLogout;

        // مستودع أسعار العملات المشترك
        private RateRepository rateRepository;

        public MainForm()
        {
            rateRepository = new RateRepository();
            InitializeMainForm();
        }

        private void InitializeMainForm()
        {
            this.Text = "Currency Converter Application";
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 246, 250);
            this.Font = new Font("Tahoma", 10);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = Color.FromArgb(242, 246, 250);

            sidebar = new Panel();
            sidebar.Dock = DockStyle.Right;
            sidebar.Width = 220;
            sidebar.BackColor = Color.FromArgb(24, 57, 88);

            this.Controls.Add(content);
            this.Controls.Add(sidebar);

            CreateSidebar();
            ShowHome();
        }

        private void CreateSidebar()
        {
            btnCollapse = CreateMenuButton("طي / توسيع القائمة", 20);
            btnHome = CreateMenuButton("الرئيسية", 85);
            btnRates = CreateMenuButton("أسعار العملات", 145);
            btnConverter = CreateMenuButton("تحويل العملات", 205);
            btnFavorites = CreateMenuButton("المفضلة", 265);
            btnAnalysis = CreateMenuButton("التحليل التاريخي", 325);
            btnLogout = CreateMenuButton("تسجيل الخروج", 405);

            btnCollapse.Click += (s, e) => ToggleSidebar();

            btnHome.Click += (s, e) => ShowHome();

            btnRates.Click += (s, e) => OpenRatesForm();

            btnConverter.Click += (s, e) =>
                ShowMessage("تحويل العملات - سيتم تنفيذها في المرحلة التالية");

            btnFavorites.Click += (s, e) =>
                ShowMessage("المفضلة - سيتم تنفيذها في المرحلة التالية");

            btnAnalysis.Click += (s, e) =>
                ShowMessage("التحليل التاريخي - سيتم تنفيذها في المرحلة التالية");

            btnLogout.Click += (s, e) =>
            {
                DialogResult answer = MessageBox.Show(
                    "هل تريد تسجيل الخروج؟",
                    "تأكيد الخروج",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    this.Close();
                }
            };

            sidebar.Controls.Add(btnCollapse);
            sidebar.Controls.Add(btnHome);
            sidebar.Controls.Add(btnRates);
            sidebar.Controls.Add(btnConverter);
            sidebar.Controls.Add(btnFavorites);
            sidebar.Controls.Add(btnAnalysis);
            sidebar.Controls.Add(btnLogout);
        }

        private Button CreateMenuButton(string text, int top)
        {
            Button button = new Button();

            button.Text = text;
            button.Tag = text;

            button.Left = 10;
            button.Top = top;
            button.Width = 200;
            button.Height = 45;

            button.BackColor = Color.FromArgb(24, 57, 88);
            button.ForeColor = Color.White;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.Font = new Font("Tahoma", 10);
            button.Cursor = Cursors.Hand;

            button.TextAlign = ContentAlignment.MiddleCenter;

            button.MouseEnter += (s, e) =>
            {
                button.BackColor = Color.FromArgb(35, 112, 166);
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackColor = Color.FromArgb(24, 57, 88);
            };

            return button;
        }

        private void ToggleSidebar()
        {
            isCollapsed = !isCollapsed;

            sidebar.Width = isCollapsed ? 65 : 220;

            foreach (Control control in sidebar.Controls)
            {
                if (control is Button)
                {
                    Button button = (Button)control;

                    button.Width = sidebar.Width - 20;

                    button.Text = isCollapsed
                        ? ""
                        : button.Tag.ToString();
                }
            }
        }

        // فتح شاشة أسعار العملات
        private void OpenRatesForm()
        {
            using (RatesForm form = new RatesForm(rateRepository))
            {
                form.ShowDialog();
            }
        }

        private void ShowHome()
        {
            content.Controls.Clear();

            pageTitle = new Label();

            pageTitle.Text = "نظام تحويل العملات";
            pageTitle.Dock = DockStyle.Top;
            pageTitle.Height = 70;

            pageTitle.Font = new Font(
                "Tahoma", 22, FontStyle.Bold);

            pageTitle.ForeColor = Color.FromArgb(24, 57, 88);
            pageTitle.TextAlign = ContentAlignment.MiddleCenter;

            content.Controls.Add(pageTitle);

            Label welcome = new Label();

            welcome.Text = "مرحباً بك في نظام تحويل العملات";
            welcome.Left = 0;
            welcome.Top = 160;
            welcome.Width = content.ClientSize.Width;
            welcome.Height = 50;

            welcome.Font = new Font(
                "Tahoma", 18, FontStyle.Bold);

            welcome.ForeColor = Color.FromArgb(35, 112, 166);
            welcome.TextAlign = ContentAlignment.MiddleCenter;

            content.Controls.Add(welcome);

            Label description = new Label();

            description.Text =
                "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";

            description.Left = 0;
            description.Top = 220;
            description.Width = content.ClientSize.Width;
            description.Height = 40;

            description.Font = new Font("Tahoma", 12);
            description.ForeColor = Color.FromArgb(90, 100, 115);
            description.TextAlign = ContentAlignment.MiddleCenter;

            content.Controls.Add(description);

            Label instruction = new Label();

            instruction.Text =
                "اختر إحدى الوظائف من القائمة الجانبية للبدء";

            instruction.Left = 0;
            instruction.Top = 290;
            instruction.Width = content.ClientSize.Width;
            instruction.Height = 40;

            instruction.Font = new Font("Tahoma", 11);
            instruction.ForeColor = Color.FromArgb(24, 57, 88);
            instruction.TextAlign = ContentAlignment.MiddleCenter;

            content.Controls.Add(instruction);
        }

        private void ShowMessage(string title)
        {
            content.Controls.Clear();

            Label label = new Label();

            label.Text = title;
            label.Dock = DockStyle.Fill;

            label.Font = new Font(
                "Tahoma", 20, FontStyle.Bold);

            label.ForeColor = Color.FromArgb(24, 57, 88);
            label.TextAlign = ContentAlignment.MiddleCenter;

            content.Controls.Add(label);
        }
    }
}
