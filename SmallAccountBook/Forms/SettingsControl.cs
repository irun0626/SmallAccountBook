using SmallAccountBook.Models;
using SmallAccountBook.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmallAccountBook.Forms
{

    public partial class SettingsControl : UserControl
    {
        // 保存用户选择的备份目录
        private string backupDirectory;
        private SettingsService settingsService = new SettingsService();
        private CategoryService categoryService = new CategoryService();
        public SettingsControl()
        {
            InitializeComponent();

            InitializeDefaultType();
            InitializeDefaultCategory();
            InitializeDefaultMonth();

            LoadSettings();
            btnSaveSettings.Click += btnSaveSettings_Click;

            LoadDatabasePath();
            btnBrowse.Click += btnBrowse_Click;
            btnBackup.Click += btnBackup_Click;
            btnRestore.Click += btnRestore_Click;
            btnResetSettings.Click += btnResetSettings_Click;
        }

        //绑定重置按钮
        private void btnResetSettings_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "确定要将系统设置恢复为默认值吗？\n不会删除任何账目数据。",
                "重置确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                ResetSettings();
            }
        }

        //重置方法
        private void ResetSettings()
        {
            // 1. 获取所有启用的收入分类
            List<Category> categories =
                categoryService.GetCategoriesByType("Income")
                .Where(c => c.IsActive)
                .ToList();

            // 2. 检查是否存在可用的收入分类
            if (categories.Count == 0)
            {
                MessageBox.Show("没有可用的收入分类，无法重置设置！");
                return;
            }

            // 3. 设置默认收支类型
            cmbDefaultType.SelectedItem = "收入";

            // 4. 设置默认分类
            LoadDefaultCategories();

            cmbDefaultCategory.SelectedValue = categories[0].Id;

            // 5. 设置默认统计月份
            cmbDefaultMonth.SelectedIndex = DateTime.Now.Month - 1;

            // 6. 将默认设置保存到数据库
            settingsService.SaveSetting("DefaultType", "Income");

            settingsService.SaveSetting(
                "DefaultCategoryId",
                categories[0].Id.ToString()
            );

            settingsService.SaveSetting(
                "DefaultMonth",
                DateTime.Now.Month.ToString()
            );

            MessageBox.Show("系统设置已恢复默认值！");
        }
        //绑定恢复按钮
        private void btnRestore_Click(object sender, EventArgs e)
        {
            RestoreDatabase();
        }
        //添加数据库恢复方法
        private void RestoreDatabase()
        {
            // 1. 选择备份文件
            string backupPath = SelectBackupFile();

            if (string.IsNullOrEmpty(backupPath))
            {
                return;
            }

            // 2. 检查文件是否存在
            if (!File.Exists(backupPath))
            {
                MessageBox.Show("备份文件不存在！");
                return;
            }

            // 3. 获取当前数据库路径
            string databasePath = txtDatabasePath.Text;

            // 4. 二次确认
            DialogResult result = MessageBox.Show(
                "恢复数据库将覆盖当前数据！\n是否确定继续？",
                "恢复确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // 5. 打开备份数据库
                using (SQLiteConnection backupConnection =
                    new SQLiteConnection(
                        "Data Source=" + backupPath + ";Version=3;"))
                {
                    backupConnection.Open();

                    // 6. 打开当前数据库
                    using (SQLiteConnection targetConnection =
                        new SQLiteConnection(
                            "Data Source=" + databasePath + ";Version=3;"))
                    {
                        targetConnection.Open();

                        // 7. 将备份数据库恢复到当前数据库
                        backupConnection.BackupDatabase(
                            targetConnection,
                            "main",
                            "main",
                            -1,
                            null,
                            0
                        );
                    }
                }

                MessageBox.Show(
                    "数据库恢复成功！建议重新启动程序。",
                    "恢复完成",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "数据库恢复失败！\n" + ex.Message,
                    "恢复错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        //添加选择备份文件的方法
        private string SelectBackupFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "选择数据库备份文件";
                dialog.Filter = "SQLite数据库文件 (*.db)|*.db";
                dialog.Multiselect = false;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    return dialog.FileName;
                }
            }

            return null;
        }
        //绑定备份按钮
        private void btnBackup_Click(object sender, EventArgs e)
        {
            BackupDatabase();
        }

        //备份数据库
        private void BackupDatabase()
        {
            // 1. 检查是否选择了备份目录
            if (string.IsNullOrEmpty(backupDirectory))
            {
                MessageBox.Show("请先选择备份保存目录！");
                return;
            }

            // 2. 获取当前数据库路径
            string sourcePath = txtDatabasePath.Text;

            // 3. 检查数据库文件是否存在
            if (!File.Exists(sourcePath))
            {
                MessageBox.Show("数据库文件不存在！");
                return;
            }

            try
            {
                // 4. 生成备份文件名称
                string fileName = "SmallAccountBook_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss") +
                    ".db";

                // 5. 拼接完整备份路径
                string backupPath = Path.Combine(
                    backupDirectory,
                    fileName
                );

                // 6. 创建源数据库连接
                using (SQLiteConnection sourceConnection =
                    new SQLiteConnection(
                        "Data Source=" + sourcePath + ";Version=3;"))
                {
                    sourceConnection.Open();

                    // 7. 创建目标数据库连接
                    using (SQLiteConnection destinationConnection =
                        new SQLiteConnection(
                            "Data Source=" + backupPath + ";Version=3;"))
                    {
                        destinationConnection.Open();

                        // 8. 执行 SQLite 数据库备份
                        sourceConnection.BackupDatabase(
                            destinationConnection,
                            "main",
                            "main",
                            -1,
                            null,
                            0
                        );
                    }
                }

                MessageBox.Show(
                    "数据库备份成功！\n备份文件位置：\n" + backupPath,
                    "备份完成",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "数据库备份失败！\n" + ex.Message,
                    "备份错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        //浏览按钮
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            BrowseBackupDirectory();
        }

        //实现备份目录选择
        private void BrowseBackupDirectory()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "请选择数据库备份保存目录";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    backupDirectory = dialog.SelectedPath;

                    MessageBox.Show(
                        "备份目录选择成功！\n" + backupDirectory
                    );
                }
            }
        }

        //加载数据库地址方法
        private void LoadDatabasePath()
        {
            string databasePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Database",
                "SmallAccountBook.db"
            );

            txtDatabasePath.Text = databasePath;

            // 数据库路径只允许查看，不允许手动修改
            txtDatabasePath.ReadOnly = true;
        }

        //处理用户切换收支类型
        private void cmbDefaultType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDefaultCategories();
        }

        //根据收支类型加载分类
        private void LoadDefaultCategories()
        {
            string type = cmbDefaultType.SelectedItem.ToString();

            if (type == "收入")
            {
                type = "Income";
            }
            else
            {
                type = "Expense";
            }

            List<Category> categories =
                categoryService.GetCategoriesByType(type);

            // 只显示启用的分类
            categories = categories
                .Where(c => c.IsActive)
                .ToList();

            cmbDefaultCategory.DataSource = null;

            cmbDefaultCategory.DisplayMember = "Name";
            cmbDefaultCategory.ValueMember = "Id";
            cmbDefaultCategory.DataSource = categories;
        }

        //绑定保存按钮
        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            SaveSettings();
        }
        //实现读取设置的方法
        private void LoadSettings()
        {
            // 读取默认收支类型
            string type = settingsService.GetSetting("DefaultType");

            if (type == "Expense")
            {
                cmbDefaultType.SelectedItem = "支出";
            }
            else
            {
                cmbDefaultType.SelectedItem = "收入";
            }

            // 根据默认类型加载对应的分类
            LoadDefaultCategories();

            // 读取默认分类ID
            string categoryId = settingsService.GetSetting("DefaultCategoryId");

            if (!string.IsNullOrEmpty(categoryId))
            {
                int id = Convert.ToInt32(categoryId);

                bool exists = false;

                foreach (Category category in
                    cmbDefaultCategory.Items)
                {
                    if (category.Id == id)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    cmbDefaultCategory.SelectedValue = id;
                }
                else if (cmbDefaultCategory.Items.Count > 0)
                {
                    cmbDefaultCategory.SelectedIndex = 0;
                }
            }

            // 读取默认统计月份
            string month = settingsService.GetSetting("DefaultMonth");

            if (!string.IsNullOrEmpty(month))
            {
                cmbDefaultMonth.SelectedItem = month + "月";
            }
        }
        //实现保存设置的方法
        private void SaveSettings()
        {
            // 保存默认收支类型
            string type = cmbDefaultType.SelectedItem.ToString();

            if (type == "收入")
            {
                type = "Income";
            }
            else
            {
                type = "Expense";
            }

            settingsService.SaveSetting("DefaultType", type);

            // 保存默认分类ID
            int categoryId = Convert.ToInt32(cmbDefaultCategory.SelectedValue);

            settingsService.SaveSetting("DefaultCategoryId", categoryId.ToString());

            // 保存默认统计月份
            string month = cmbDefaultMonth.SelectedItem.ToString().Replace("月", "");

            settingsService.SaveSetting("DefaultMonth", month);

            MessageBox.Show("设置保存成功！");
        }
        //初始化默认统计月份
        private void InitializeDefaultMonth()
        {
            cmbDefaultMonth.Items.Clear();

            for (int month = 1; month <= 12; month++)
            {
                cmbDefaultMonth.Items.Add(month + "月");
            }

            cmbDefaultMonth.SelectedIndex = DateTime.Now.Month - 1;
        }

        //初始化默认分类
        private void InitializeDefaultCategory()
        {
            List<Category> categories =categoryService.GetAllActiveCategories();

            cmbDefaultCategory.DisplayMember = "Name";
            cmbDefaultCategory.ValueMember = "Id";
            cmbDefaultCategory.DataSource = categories;
        }

        //初始化默认收支类型
        private void InitializeDefaultType()
        {
            cmbDefaultType.Items.Clear();

            cmbDefaultType.Items.Add("收入");
            cmbDefaultType.Items.Add("支出");

            cmbDefaultType.SelectedIndex = 0;
        }
    }
}
