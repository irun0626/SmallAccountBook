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
    public partial class AddCategoryForm : Form
    {
        private CategoryService categoryService = new CategoryService();
        public AddCategoryForm()
        {
            InitializeComponent();
            InitializeTypeComboBox();

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        //初始化新增类型弹窗里面的数据方法
        private void InitializeTypeComboBox()
        {
            cmbType.Items.Clear();

            cmbType.Items.Add("收入");
            cmbType.Items.Add("支出");

            cmbType.SelectedIndex = 0;
        }

        //实现确定按钮
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 获取用户输入的分类名称
            string name = txtName.Text.Trim();

            // 获取用户选择的分类类型
            string type = cmbType.Text == "收入" ? "Income" : "Expense";

            // 检查分类名称是否为空
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("请输入分类名称！");
                txtName.Focus();
                return;
            }

            // 调用 Service 新增分类
            bool result = categoryService.AddCategory(name, type);

            if (result)
            {
                MessageBox.Show("新增分类成功！");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("该分类已经存在，请勿重复添加！");
            }
        }
        //实现取消按钮
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
