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

    public partial class CategoryControl : UserControl
    {
        private CategoryService categoryService = new CategoryService();
        public CategoryControl()
        {
            InitializeComponent();
            InitializeTypeFilter();

            LoadCategories();

            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            btnRefresh.Click += btnRefresh_Click;
            // 将状态列的布尔值转换成中文
            dgvCategories.CellFormatting += dgvCategories_CellFormatting;
            btnEdit.Click += btnEdit_Click;
            btnDisable.Click += btnDisable_Click;
        }

        //停用按钮事件
        private void btnDisable_Click(object sender, EventArgs e)
        {
            // 获取当前选中的分类
            Category category = GetSelectedCategory();

            // 检查是否选中了分类
            if (category == null)
            {
                MessageBox.Show("请先选择需要停用的分类！");
                return;
            }

            // 检查分类是否已经停用
            if (!category.IsActive)
            {
                MessageBox.Show("该分类已经停用！");
                return;
            }

            // 让用户确认
            DialogResult result = MessageBox.Show(
                "确定要停用分类【" + category.Name + "】吗？",
                "停用确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            // 调用 Service 执行停用
            bool success = categoryService.DisableCategory(category.Id);

            if (success)
            {
                MessageBox.Show("分类停用成功！");
                LoadCategories();
            }
            else
            {
                MessageBox.Show("分类停用失败！");
            }
        }

        //实现编辑按钮事件
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // 获取当前选中的分类
            Category category = GetSelectedCategory();

            // 检查是否选中了分类
            if (category == null)
            {
                MessageBox.Show("请先选择需要编辑的分类！");
                return;
            }

            // 创建编辑窗口，并传递分类对象
            EditCategoryForm form = new EditCategoryForm(category);

            // 打开编辑窗口
            DialogResult result = form.ShowDialog(this);

            // 如果修改成功，刷新分类列表
            if (result == DialogResult.OK)
            {
                LoadCategories();
            }
        }

        //获取当前选中的分类
        private Category GetSelectedCategory()
        {
            // 判断是否选中了数据行
            if (dgvCategories.CurrentRow == null)
            {
                return null;
            }

            // 获取当前行绑定的 Category 对象
            Category category =
                dgvCategories.CurrentRow.DataBoundItem as Category;

            return category;
        }
        //初始化分类筛选框
        private void InitializeTypeFilter()
        {
            cmbType.Items.Clear();

            cmbType.Items.Add("全部分类");
            cmbType.Items.Add("收入");
            cmbType.Items.Add("支出");

            cmbType.SelectedIndex = 0;
        }
        //加载分类列表
        private void LoadCategories()
        {
            // 1. 从数据库获取所有分类
            List<Category> categories = categoryService.GetAllCategories();

            // 2. 根据分类类型筛选
            string selectedType = cmbType.Text;

            if (selectedType == "收入")
            {
                categories = categories
                    .Where(c => c.Type == "Income")
                    .ToList();
            }
            else if (selectedType == "支出")
            {
                categories = categories
                    .Where(c => c.Type == "Expense")
                    .ToList();
            }

            // 3. 绑定数据
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.DataSource = null;
            dgvCategories.DataSource = categories;
            // 将英文类型转换成中文
            dgvCategories.Columns[2].DefaultCellStyle.Format = "";


            // 4. 设置列与 Category 属性的对应关系
            dgvCategories.Columns[0].DataPropertyName = "Id";
            dgvCategories.Columns[1].DataPropertyName = "Name";
            dgvCategories.Columns[2].DataPropertyName = "Type";
            dgvCategories.Columns[3].DataPropertyName = "IsActive";

            // 5. 设置列标题
            dgvCategories.Columns[0].HeaderText = "编号";
            dgvCategories.Columns[1].HeaderText = "分类名称";
            dgvCategories.Columns[2].HeaderText = "分类类型";
            dgvCategories.Columns[3].HeaderText = "状态";

            // 6. 设置表格属性
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.MultiSelect = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        //单元格格式化事件
        private void dgvCategories_CellFormatting(object sender,DataGridViewCellFormattingEventArgs e)
        {
            // 第三列：分类类型
            if (dgvCategories.Columns[e.ColumnIndex].DataPropertyName == "Type")
            {
                if (e.Value != null)
                {
                    string type = e.Value.ToString();

                    if (type == "Income")
                    {
                        e.Value = "收入";
                        e.FormattingApplied = true;
                    }
                    else if (type == "Expense")
                    {
                        e.Value = "支出";
                        e.FormattingApplied = true;
                    }
                }
            }

            // 第四列：分类状态
            if (dgvCategories.Columns[e.ColumnIndex].DataPropertyName == "IsActive")
            {
                if (e.Value != null)
                {
                    bool isActive = Convert.ToBoolean(e.Value);

                    e.Value = isActive ? "启用" : "停用";
                    e.FormattingApplied = true;
                }
            }
        }

        //绑定筛选和刷新事件
        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }
        //新增按钮事件
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 创建新增分类窗口
            AddCategoryForm form = new AddCategoryForm();

            // 以模态窗口方式打开
            DialogResult result = form.ShowDialog(this);

            // 如果新增成功，刷新分类列表
            if (result == DialogResult.OK)
            {
                LoadCategories();
            }
        }
    }
}
