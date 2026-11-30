using SmallAccountBook.Models;
using SmallAccountBook.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmallAccountBook.Forms
{
    //负责记账管理页面，调用 LoadTransactions()
    public partial class TransactionControl : UserControl
    {
        //为了调用TransactionService类里面的GetAllTransactionsNew()方法
        //创建一个 TransactionService 对象，把这个对象的引用交给变量 transactionService
        private TransactionService transactionService = new TransactionService();
        public TransactionControl()
        {
            InitializeComponent();
            ConfigureGrid();
            // 绑定查询按钮
            btnSearch.Click += btnSearch_Click;

            // 初始化筛选条件
            LoadFilterOptions();
            // 绑定新增按钮点击事件
            btnAdd.Click += btnAdd_Click;
            //绑定修改按钮的点击事件
            btnEdit.Click += btnEdit_Click;
            //绑定删除按钮的点击事件
            btnDelete.Click += btnDelete_Click;
        }

        //查询按钮点击事件
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 1. 获取收支类型
            string type = null;

            if (cmbType.SelectedItem.ToString() == "支出")
            {
                type = "Expense";
            }
            else if (cmbType.SelectedItem.ToString() == "收入")
            {
                type = "Income";
            }

            // 2. 获取分类 ID
            int? categoryId = null;

            int selectedCategoryId =
                Convert.ToInt32(cmbCategory.SelectedValue);

            if (selectedCategoryId != 0)
            {
                categoryId = selectedCategoryId;
            }

            // 3. 获取开始日期
            DateTime? startDate = dtpStartDate.Value.Date;

            // 4. 获取结束日期
            DateTime? endDate = dtpEndDate.Value.Date;

            // 5. 检查日期范围
            if (startDate > endDate)
            {
                MessageBox.Show("开始日期不能大于结束日期！");
                return;
            }

            // 6. 调用 Service 查询
            var transactions = transactionService.GetTransactionsByFilter(
                type,
                categoryId,
                startDate,
                endDate
            );

            // 7. 刷新表格
            dgvTransactions.DataSource = null;
            dgvTransactions.DataSource = transactions;
        }

        //分类下拉框
        private void LoadFilterOptions()
        {
            // 初始化收支类型
            cmbType.Items.Clear();
            cmbType.Items.Add("全部");
            cmbType.Items.Add("支出");
            cmbType.Items.Add("收入");
            cmbType.SelectedIndex = 0;

            // 加载全部有效分类
            CategoryService categoryService = new CategoryService();

            var categories = categoryService.GetAllActiveCategories();

            // 添加一个代表全部分类的选项
            categories.Insert(0, new Category
            {
                Id = 0,
                Name = "全部",
                IsActive = true
            });

            cmbCategory.DataSource = null;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DataSource = categories;

            cmbCategory.SelectedIndex = 0;
        }

        //删除按钮的点击事件
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 1. 获取当前选中的账目
            var transaction = GetSelectedTransaction();

            if (transaction == null)
            {
                return;
            }

            // 2. 询问用户是否确认删除
            DialogResult result = MessageBox.Show(
                "确定要删除这条账目吗？\n\n"
                + "金额：" + transaction.Amount
                + "\n备注：" + transaction.Remark,
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            // 3. 用户选择否，就结束方法
            if (result == DialogResult.No)
            {
                return;
            }

            // 4. 调用 Service 删除数据库记录
            bool isSuccess = transactionService.DeleteTransaction(transaction.Id);

            // 5. 根据删除结果处理
            if (isSuccess)
            {
                MessageBox.Show("删除成功！");

                // 重新加载账目列表
                LoadTransactions();
            }
            else
            {
                MessageBox.Show("删除失败！");
            }
        }

        //修改按钮的点击事件
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // 获取当前选中的账目
            var transaction = GetSelectedTransaction();

            // 如果没有选中账目，就结束
            if (transaction == null)
            {
                return;
            }

            // 创建编辑窗口，并把账目对象传进去
            AddTransactionForm form = new AddTransactionForm(transaction);

            // 打开编辑窗口
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadTransactions();
            }
        }

        //定义一个得到搜索账目方法
        private SmallAccountBook.Models.Transaction GetSelectedTransaction()
        {
            // 判断用户是否选中了行
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("请先选择一条账目！");
                return null;
            }

            // 获取选中行对应的 Transaction 对象
            return dgvTransactions.SelectedRows[0].DataBoundItem
                as SmallAccountBook.Models.Transaction;
        }
        //新增按钮的点击事件
        private void btnAdd_Click(object sender, EventArgs e)
        {//创建一个新的新增账目窗口。
            AddTransactionForm form = new AddTransactionForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadTransactions();
            }
        }
        private void ConfigureGrid()
        {
            dgvTransactions.AutoGenerateColumns = false;
            //告诉每个表格列从 Transaction 对象读取哪个属性
            colId.DataPropertyName = "Id";
            colDate.DataPropertyName = "RecordDate";
            colType.DataPropertyName = "Type";
            colCategory.DataPropertyName = "CategoryName";
            colAmount.DataPropertyName = "Amount";
            colRemark.DataPropertyName = "Remark";

            // 日期格式
            colDate.DefaultCellStyle.Format = "yyyy-MM-dd";

            // 金额保留两位小数
            colAmount.DefaultCellStyle.Format = "N2";
        }
        public void LoadTransactions()
        {
            try
            {
                // 从数据库获取账目集合0
                var transactions = transactionService.GetAllTransactionsNew();

                // 将抓过来的数据集合绑定到名为dgvTransactions的 DataGridView控件的DataSource属性上去
                dgvTransactions.DataSource = null; //先解除当前表格与数据集合之间的绑定，类似于清空当前表格内数据
                dgvTransactions.DataSource = transactions;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "加载账目失败：" + ex.Message,
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
