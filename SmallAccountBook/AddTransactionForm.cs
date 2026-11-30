using SmallAccountBook.Models;
using SmallAccountBook.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SmallAccountBook
{
    public partial class AddTransactionForm : Form
    {
        private SettingsService settingsService = new SettingsService();
        private SmallAccountBook.Models.Transaction editTransaction;
        private CategoryService categoryService = new CategoryService();
        private TransactionService transactionService =new TransactionService();

        // 新增模式
        public AddTransactionForm()
        {
            InitializeComponent();

            // 初始化收支类型
            cmbType.Items.Clear();
            cmbType.Items.Add("支出");
            cmbType.Items.Add("收入");

            // 绑定收支类型变化事件
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;

            // 设置默认类型
            cmbType.SelectedIndex = 0;

            // 读取之前保存的默认设置
            LoadDefaultSettings();

            // 绑定保存按钮
            btnSave.Click += btnSave_Click;
        }

        // 修改模式
        public AddTransactionForm(SmallAccountBook.Models.Transaction transaction)
        {
            InitializeComponent();

            editTransaction = transaction;

            cmbType.Items.Clear();
            cmbType.Items.Add("支出");
            cmbType.Items.Add("收入");

            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;

            // 恢复原账目的收支类型
            cmbType.SelectedItem =
                transaction.Type == "Expense" ? "支出" : "收入";

            // 加载对应分类
            LoadCategoriesByType();

            // 恢复原账目的其他数据
            txtAmount.Text = transaction.Amount.ToString("0.00");

            cmbCategory.SelectedValue = transaction.CategoryId;

            dtpRecordDate.Value = transaction.RecordDate;

            txtRemark.Text = transaction.Remark;

            btnSave.Click += btnSave_Click;
        }

        //读取保存的默认设置

        private void LoadDefaultSettings()
        {
            // 读取默认收支类型
            string type = settingsService.GetSetting("DefaultType");

            if (type == "Expense")
            {
                cmbType.SelectedItem = "支出";
            }
            else
            {
                cmbType.SelectedItem = "收入";
            }

            // 根据默认类型加载对应分类
            LoadCategoriesByType();

            // 读取默认分类ID
            string categoryId =
                settingsService.GetSetting("DefaultCategoryId");

            int id;

            if (int.TryParse(categoryId, out id))
            {
                // 只有当前类型下存在这个启用分类，才选中它
                if (cmbCategory.DataSource != null)
                {
                    cmbCategory.SelectedValue = id;
                }
            }
        }

        //让收支类型变化时自动刷新分类
        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCategoriesByType();
        }

        //根据当前收支类型，只加载对应的启用分类。
        private void LoadCategoriesByType()
        {
            // 防止收支类型尚未选择时发生异常
            if (cmbType.SelectedItem == null)
            {
                return;
            }

            // 获取当前收支类型
            string type = cmbType.SelectedItem.ToString() == "收入"
                ? "Income"
                : "Expense";

            // 查询对应分类
            List<Category> categories =
                categoryService.GetCategoriesByType(type);

            // 只显示启用分类，但保留当前历史账目正在使用的分类
            categories = categories
                .Where(c => c.IsActive ||
                            (editTransaction != null &&
                             c.Id == editTransaction.CategoryId))
                .ToList();

            // 绑定分类下拉框
            cmbCategory.DataSource = null;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DataSource = categories;

            if (categories.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        //定义新增按钮的保存事件
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1.读取用户输入的金额
            string amountText = txtAmount.Text.Trim();

            // 尝试将字符串转换为 decimal
            decimal amount;
            //尝试把amountText里面的内容转化成decimal类型的数据，如果成功就放进amount变量。
            if (!decimal.TryParse(amountText, out amount))
            {
                MessageBox.Show("请输入正确的金额！");
                txtAmount.Focus();//光标放在txtAmount文本框
                return;
            }

            // 检查金额是否大于 0
            if (amount <= 0)
            {
                MessageBox.Show("金额必须大于 0！");
                txtAmount.Focus();
                return;
            }

            // 2.获取收支类型
            string type = cmbType.SelectedItem.ToString() == "支出"
                ? "Expense"
                : "Income";

            // 3.检查是否选择了分类
            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("请先选择一个分类！");
                return;
            }

            // 获取分类 ID
            int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);

            //4. 获取记账日期
            DateTime recordDate = dtpRecordDate.Value;

            // 5.获取备注
            string remark = txtRemark.Text.Trim();

            // 6.创建一条账目对象
            SmallAccountBook.Models.Transaction transaction =new SmallAccountBook.Models.Transaction
                {
                    Type = type,
                    Amount = amount,
                    CategoryId = categoryId,
                    RecordDate = recordDate,
                    Remark = remark
                };
            // 7.调用服务层，将账目保存到数据库
            bool result;

            if (editTransaction == null)
            {
                // 新增模式
                result = transactionService.AddTransaction(transaction);
            }
            else
            {
                // 修改模式
                transaction.Id = editTransaction.Id;

                result = transactionService.UpdateTransaction(transaction);
            }

            // 根据保存结果进行处理
            if (result)
            {
                MessageBox.Show("保存成功！");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("保存失败！");
            }
        }

    }
}
