using SmallAccountBook.Models;
using SmallAccountBook.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SmallAccountBook.Forms
{
    public partial class HomeControl : UserControl
    {
        //读取默认统计月份
        private SettingsService settingsService = new SettingsService();
        private void LoadMonthlyChart(StatisticsSummary summary)
        {
            // 清除之前的数据系列
            chartMonthlySummary.Series.Clear();

            // 创建一个数据系列
            Series series = new Series("本月收支");

            // 设置图表类型为柱状图
            series.ChartType = SeriesChartType.Column;

            // 显示柱子上方的数值
            series.IsValueShownAsLabel = true;

            // 柱子上方的金额保留两位小数
            series.LabelFormat = "N2";

            // 收入数据
            DataPoint incomePoint = new DataPoint();

            incomePoint.AxisLabel = "收入";

            incomePoint.YValues = new double[]
            {
        (double)summary.TotalIncome
            };

            incomePoint.Color = Color.SeaGreen;

            // 支出数据
            DataPoint expensePoint = new DataPoint();

            expensePoint.AxisLabel = "支出";

            expensePoint.YValues = new double[]
            {
        (double)summary.TotalExpense
            };

            expensePoint.Color = Color.IndianRed;

            // 将收入和支出添加到数据系列
            series.Points.Add(incomePoint);
            series.Points.Add(expensePoint);

            // 将数据系列添加到Chart控件
            chartMonthlySummary.Series.Add(series);
        }
        private void InitializeMonthlyChart()
        {
            // 清除图表原有内容
            chartMonthlySummary.Series.Clear();
            chartMonthlySummary.ChartAreas.Clear();
            chartMonthlySummary.Titles.Clear();

            // 创建图表区域
            ChartArea chartArea = new ChartArea("MainArea");

            // 设置横坐标标题
            chartArea.AxisX.Title = "收支类型";

            // 设置纵坐标标题
            chartArea.AxisY.Title = "金额（元）";
            // 横坐标每个数据点显示一个标签
            chartArea.AxisX.Interval = 1;

            // 纵坐标金额保留整数显示
            chartArea.AxisY.LabelStyle.Format = "N0";

            // 设置纵坐标网格线颜色
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;

            // 隐藏横坐标网格线
            chartArea.AxisX.MajorGrid.Enabled = false;

            // 纵坐标从0开始
            chartArea.AxisY.Minimum = 0;

            // 设置网格线颜色
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray;

            // 将图表区域添加到Chart控件
            chartMonthlySummary.ChartAreas.Add(chartArea);

            // 添加图表标题
            chartMonthlySummary.Titles.Add("本月收支对比");
        }
        //创建一个统计服务对象。
        private StatisticsService statisticsService =new StatisticsService();
        private TransactionService transactionService =new TransactionService();
        public HomeControl()
        {
            InitializeComponent();

            // 先读取设置中的默认统计月份
            LoadDefaultMonth();

            // 初始化图表
            InitializeMonthlyChart();
            //当 DataGridView 准备显示单元格内容时，执行指定的方法
            dgvRecentTransactions.CellFormatting +=dgvRecentTransactions_CellFormatting;
            dgvRecentTransactions.AutoGenerateColumns = false;
            // 金额保留两位小数
            colAmount.DefaultCellStyle.Format = "N2";
            // 日期只显示年月日
            colDate.DefaultCellStyle.Format = "yyyy-MM-dd";
            //当用户点击 btnRefresh 按钮时，执行 btnRefresh_Click 方法
            btnRefresh.Click += btnRefresh_Click;
            dtpStatisticsMonth.ValueChanged += dtpStatisticsMonth_ValueChanged;
        }

        // 读取设置中保存的默认统计月份
        private void LoadDefaultMonth()
        {
            // 从 Settings 表读取 DefaultMonth
            string monthText =
                settingsService.GetSetting("DefaultMonth");

            int month;

            // 判断读取到的月份是否有效
            if (int.TryParse(monthText, out month)
                && month >= 1
                && month <= 12)
            {
                // 设置为当前年份的指定月份
                dtpStatisticsMonth.Value =
                    new DateTime(DateTime.Now.Year, month, 1);
            }
            else
            {
                // 如果没有保存有效月份，就使用当前月份
                dtpStatisticsMonth.Value =
                    new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            }
        }
        //列名称格式转换方法
        private void dgvRecentTransactions_CellFormatting(object sender,DataGridViewCellFormattingEventArgs e)
        {
            // 获取当前列的名称
            string columnName =
                dgvRecentTransactions.Columns[e.ColumnIndex].Name;

            // 只处理类型这一列
            if (columnName == "colType")
            {
                if (e.Value != null)
                {
                    string type = e.Value.ToString();

                    if (type == "Income")
                    {
                        e.Value = "收入";
                        e.CellStyle.ForeColor = Color.SeaGreen;
                        e.FormattingApplied = true;
                    }
                    else if (type == "Expense")
                    {
                        e.Value = "支出";
                        e.CellStyle.ForeColor = Color.IndianRed;
                        e.FormattingApplied = true;
                    }
                }
            }
        }
        //近期账目加载方法
        private void LoadRecentTransactions()
        {
            DateTime selectedDate = dtpStatisticsMonth.Value;

            List<SmallAccountBook.Models.Transaction> transactions =
                transactionService.GetRecentTransactionsByMonth(
                    selectedDate.Year,
                    selectedDate.Month
                );

            dgvRecentTransactions.DataSource = transactions;
        }
        //加载统计数据的方法
        private void LoadMonthlySummary()
        {
            // 获取用户选择的日期
            DateTime selectedDate = dtpStatisticsMonth.Value;

            // 根据选择的年份和月份查询统计数据
            StatisticsSummary summary =statisticsService.GetMonthlySummary(selectedDate.Year,selectedDate.Month);

            // 显示本月收入
            lblTotalIncome.Text =summary.TotalIncome.ToString("N2") + " 元";

            // 显示本月支出
            lblTotalExpense.Text =summary.TotalExpense.ToString("N2") + " 元";

            // 显示本月结余
            lblBalance.Text =summary.Balance.ToString("N2") + " 元";
            // 更新本月收支图表
            LoadMonthlyChart(summary);

        }
        //筛选时间的事件
        private void dtpStatisticsMonth_ValueChanged(object sender, EventArgs e)
        {
            // 重新加载统计数据
            LoadMonthlySummary();
            LoadRecentTransactions();
        }

        private void tlpHome_Paint(object sender, PaintEventArgs e)
        {

        }
        //点击刷新事件
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }
        //定义一个刷新数据方法
        public void RefreshData()
        {
            LoadMonthlySummary();
            LoadRecentTransactions();
        }

    }
}
