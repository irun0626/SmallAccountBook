using WinFormsButton = System.Windows.Forms.Button;
using SmallAccountBook.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SmallAccountBook
{
    public partial class Form1 : Form
    {
        private HomeControl homeControl;
        private TransactionControl transactionControl;
        private StatisticsControl statisticsControl;
        private CategoryControl categoryControl;
        private SettingsControl settingsControl;
        public Form1()
        {
            InitializeComponent();

            homeControl = new HomeControl();
            transactionControl = new TransactionControl();
            statisticsControl = new StatisticsControl();
            categoryControl = new CategoryControl();
            settingsControl = new SettingsControl();

            ShowPage(homeControl, "首页概览", btnHome);
        }

        /// <summary>
        /// 切换侧导航条的页面
        /// </summary>
        private void ShowPage(UserControl page, string title, WinFormsButton currentButton)
        {
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            // 如果当前显示的是首页，就刷新统计数据
            if (page is HomeControl homeControl)
            {
                homeControl.RefreshData();
            }
            // 更新顶部标题
            lblPageTitle.Text = title;

            // 所有菜单按钮
            WinFormsButton[] buttons =
            {
                btnHome,
                btnTransactions,
                btnStatistics,
                btnCategories,
                btnSettings
            };

            // 重置按钮颜色
            foreach (WinFormsButton button in buttons)
            {
                button.BackColor = Color.FromArgb(37, 52, 73);
            }

            // 设置当前按钮颜色
            currentButton.BackColor = Color.FromArgb(55, 75, 100);
        }
        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowPage(homeControl, "首页概览", btnHome);
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            ShowPage(transactionControl, "记账管理", btnTransactions);
            transactionControl.LoadTransactions();
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            ShowPage(statisticsControl, "收支统计", btnStatistics);
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            ShowPage(categoryControl, "分类管理", btnCategories);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            ShowPage(settingsControl, "系统配置", btnSettings);
        }
    }
}