using System;
using System.Windows.Forms;
using SmallAccountBook.Models;
using SmallAccountBook.Services;

namespace SmallAccountBook.Forms
{
    public partial class EditCategoryForm : Form
    {
        // 分类业务服务
        private CategoryService categoryService = new CategoryService();

        // 保存当前正在编辑的分类对象
        private Category editCategory;

        // 无参构造函数，供设计器使用
        public EditCategoryForm()
        {
            InitializeComponent();
        }

        // 带参数的构造函数
        public EditCategoryForm(Category category) : this()
        {
            editCategory = category;

            txtName.Text = editCategory.Name;
        }

        // 保存按钮
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("分类名称不能为空！");
                txtName.Focus();
                return;
            }

            bool result = categoryService.UpdateCategory(
                editCategory.Id,
                name
            );

            if (result)
            {
                MessageBox.Show("分类修改成功！");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("该分类名称已经存在，不能重复使用！");
            }
        }

        // 取消按钮
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}