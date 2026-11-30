using SmallAccountBook.Models;
using SmallAccountBook.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms.DataVisualization.Charting;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmallAccountBook.Forms
{
   
    public partial class StatisticsControl : UserControl
    {
        private StatisticsService statisticsService = new StatisticsService();
        private SettingsService settingsService = new SettingsService();
        public StatisticsControl()
        {
            InitializeComponent();
            InitializeCategoryCharts();
            btnQuery.Click += btnQuery_Click;
            // 初始化年份
            cmbYear.Items.Clear();

            int currentYear = DateTime.Now.Year;

            for (int year = currentYear - 5; year <= currentYear + 1; year++)
            {
                cmbYear.Items.Add(year);
            }

            // 默认选择当前年份
            cmbYear.SelectedItem = currentYear;

            // 初始化月份
            cmbMonth.Items.Clear();

            for (int month = 1; month <= 12; month++)
            {
                cmbMonth.Items.Add(month);
            }

            // 读取设置中的默认统计月份
            LoadDefaultMonth();

            LoadStatistics();
            LoadCategoryCharts();
        }

        //添加 LoadDefaultMonth 方法
        // 读取默认统计月份
        private void LoadDefaultMonth()
        {
            // 从 Settings 表读取默认月份
            string monthText =
                settingsService.GetSetting("DefaultMonth");

            int month;

            // 判断读取到的月份是否有效
            if (int.TryParse(monthText, out month)
                && month >= 1
                && month <= 12)
            {
                cmbMonth.SelectedItem = month;
            }
            else
            {
                // 没有有效设置时，默认选择当前月份
                cmbMonth.SelectedItem = DateTime.Now.Month;
            }
        }

        private void InitializeCategoryCharts()
        {
            // 初始化收入图表
            InitializePieChart(chartIncome);

            // 初始化支出图表
            InitializePieChart(chartExpense);
            
        }
        //通用饼图绑定方法
        private void BindPieChart(
            Chart chart,
            List<CategoryStatistics> data,
            string title)
        {
            // 清空旧数据
            chart.Series.Clear();
            chart.Titles.Clear();

            // 设置标题
            chart.Titles.Add(title);

            // 创建数据系列
            Series series = new Series("分类金额");

            // 设置为饼图
            series.ChartType = SeriesChartType.Pie;

            // 显示数据标签
            series.IsValueShownAsLabel = true;

            

            // 遍历查询结果
            foreach (CategoryStatistics item in data)
            {
                DataPoint point = new DataPoint();

                // 设置分类名称
                point.LegendText = item.CategoryName;

                // 直接设置饼图上的文字
                point.Label = item.CategoryName + ": " + item.TotalAmount.ToString("N2");
                // 设置金额
                point.SetValueY((double)item.TotalAmount);

                // 添加到数据系列
                series.Points.Add(point);
            }

            // 将数据系列添加到图表
            chart.Series.Add(series);
        }
        //数据加载方法
        private void LoadCategoryCharts()
        {
            // 获取当前选择的年份和月份
            int year = Convert.ToInt32(cmbYear.SelectedItem);
            int month = Convert.ToInt32(cmbMonth.SelectedItem);

            // 查询收入分类
            List<CategoryStatistics> incomeList =
                statisticsService.GetCategoryStatistics(
                    year, month, "Income");

            // 查询支出分类
            List<CategoryStatistics> expenseList =
                statisticsService.GetCategoryStatistics(
                    year, month, "Expense");

            // 绑定到图表
            BindPieChart(chartIncome, incomeList, "收入分类统计");
            BindPieChart(chartExpense, expenseList, "支出分类统计");
        }
        //图表初始化方法
        private void InitializePieChart(Chart chart)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Legends.Clear();
            chart.Titles.Clear();

            // 创建图表区域
            ChartArea area = new ChartArea("MainArea");
            chart.ChartAreas.Add(area);

            // 创建图例
            Legend legend = new Legend("MainLegend");
            chart.Legends.Add(legend);
        }
        //查询方法
        private void LoadStatistics()
        {
            int year;
            int month;

            // 从 ComboBox 当前显示内容获取年份和月份
            if (!int.TryParse(cmbYear.Text, out year) ||
                !int.TryParse(cmbMonth.Text, out month))
            {
                MessageBox.Show("请选择正确的年份和月份！");
                return;
            }

            // 检查数值范围
            if (year < 1 || year > 9999 || month < 1 || month > 12)
            {
                MessageBox.Show(
                    $"年份：{year}\n月份：{month}\n年份或月份超出有效范围！"
                );
                return;
            }

            StatisticsSummary summary =
                statisticsService.GetMonthlySummary(year, month);

            lblIncomeAmount.Text = summary.TotalIncome.ToString("N2");
            lblExpenseAmount.Text = summary.TotalExpense.ToString("N2");
            lblBalanceAmount.Text = summary.Balance.ToString("N2");
        }
        //查询点击事件
        private void btnQuery_Click(object sender, EventArgs e)
        {
            LoadStatistics();
            LoadCategoryCharts();
        }

    }
}
