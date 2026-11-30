namespace SmallAccountBook.Forms
{
    partial class SettingsControl
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpSettings = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpDefault = new System.Windows.Forms.GroupBox();
            this.cmbDefaultCategory = new System.Windows.Forms.ComboBox();
            this.cmbDefaultMonth = new System.Windows.Forms.ComboBox();
            this.lblDefaultCategory = new System.Windows.Forms.Label();
            this.lblDefaultMonth = new System.Windows.Forms.Label();
            this.cmbDefaultType = new System.Windows.Forms.ComboBox();
            this.lblDefaultType = new System.Windows.Forms.Label();
            this.grpDatabase = new System.Windows.Forms.GroupBox();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtDatabasePath = new System.Windows.Forms.TextBox();
            this.lblDatabasePath = new System.Windows.Forms.Label();
            this.grpOther = new System.Windows.Forms.GroupBox();
            this.chkAutoBackup = new System.Windows.Forms.CheckBox();
            this.btnResetSettings = new System.Windows.Forms.Button();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.chkConfirmDelete = new System.Windows.Forms.CheckBox();
            this.btnRestore = new System.Windows.Forms.Button();
            this.tlpSettings.SuspendLayout();
            this.grpDefault.SuspendLayout();
            this.grpDatabase.SuspendLayout();
            this.grpOther.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpSettings
            // 
            this.tlpSettings.ColumnCount = 1;
            this.tlpSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSettings.Controls.Add(this.lblTitle, 0, 0);
            this.tlpSettings.Controls.Add(this.grpDefault, 0, 1);
            this.tlpSettings.Controls.Add(this.grpDatabase, 0, 2);
            this.tlpSettings.Controls.Add(this.grpOther, 0, 3);
            this.tlpSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSettings.Location = new System.Drawing.Point(0, 0);
            this.tlpSettings.Name = "tlpSettings";
            this.tlpSettings.Padding = new System.Windows.Forms.Padding(20);
            this.tlpSettings.RowCount = 4;
            this.tlpSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSettings.Size = new System.Drawing.Size(1001, 700);
            this.tlpSettings.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTitle.Location = new System.Drawing.Point(23, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(955, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "系统配置";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpDefault
            // 
            this.grpDefault.Controls.Add(this.cmbDefaultCategory);
            this.grpDefault.Controls.Add(this.cmbDefaultMonth);
            this.grpDefault.Controls.Add(this.lblDefaultCategory);
            this.grpDefault.Controls.Add(this.lblDefaultMonth);
            this.grpDefault.Controls.Add(this.cmbDefaultType);
            this.grpDefault.Controls.Add(this.lblDefaultType);
            this.grpDefault.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDefault.Location = new System.Drawing.Point(23, 73);
            this.grpDefault.Name = "grpDefault";
            this.grpDefault.Size = new System.Drawing.Size(955, 174);
            this.grpDefault.TabIndex = 1;
            this.grpDefault.TabStop = false;
            this.grpDefault.Text = "默认记账设置";
            // 
            // cmbDefaultCategory
            // 
            this.cmbDefaultCategory.FormattingEnabled = true;
            this.cmbDefaultCategory.Items.AddRange(new object[] {
            "支出",
            "收入"});
            this.cmbDefaultCategory.Location = new System.Drawing.Point(417, 77);
            this.cmbDefaultCategory.Name = "cmbDefaultCategory";
            this.cmbDefaultCategory.Size = new System.Drawing.Size(152, 26);
            this.cmbDefaultCategory.TabIndex = 1;
            // 
            // cmbDefaultMonth
            // 
            this.cmbDefaultMonth.FormattingEnabled = true;
            this.cmbDefaultMonth.Items.AddRange(new object[] {
            "本月",
            "上月",
            "最近三个月"});
            this.cmbDefaultMonth.Location = new System.Drawing.Point(734, 80);
            this.cmbDefaultMonth.Name = "cmbDefaultMonth";
            this.cmbDefaultMonth.Size = new System.Drawing.Size(141, 26);
            this.cmbDefaultMonth.TabIndex = 1;
            // 
            // lblDefaultCategory
            // 
            this.lblDefaultCategory.AutoSize = true;
            this.lblDefaultCategory.Location = new System.Drawing.Point(331, 80);
            this.lblDefaultCategory.Name = "lblDefaultCategory";
            this.lblDefaultCategory.Size = new System.Drawing.Size(80, 18);
            this.lblDefaultCategory.TabIndex = 0;
            this.lblDefaultCategory.Text = "默认分类";
            // 
            // lblDefaultMonth
            // 
            this.lblDefaultMonth.AutoSize = true;
            this.lblDefaultMonth.Location = new System.Drawing.Point(609, 83);
            this.lblDefaultMonth.Name = "lblDefaultMonth";
            this.lblDefaultMonth.Size = new System.Drawing.Size(116, 18);
            this.lblDefaultMonth.TabIndex = 0;
            this.lblDefaultMonth.Text = "默认查询月份";
            // 
            // cmbDefaultType
            // 
            this.cmbDefaultType.FormattingEnabled = true;
            this.cmbDefaultType.Items.AddRange(new object[] {
            "支出",
            "收入"});
            this.cmbDefaultType.Location = new System.Drawing.Point(146, 76);
            this.cmbDefaultType.Name = "cmbDefaultType";
            this.cmbDefaultType.Size = new System.Drawing.Size(131, 26);
            this.cmbDefaultType.TabIndex = 1;
            this.cmbDefaultType.SelectedIndexChanged += new System.EventHandler(this.cmbDefaultType_SelectedIndexChanged);
            // 
            // lblDefaultType
            // 
            this.lblDefaultType.AutoSize = true;
            this.lblDefaultType.Location = new System.Drawing.Point(24, 79);
            this.lblDefaultType.Name = "lblDefaultType";
            this.lblDefaultType.Size = new System.Drawing.Size(116, 18);
            this.lblDefaultType.TabIndex = 0;
            this.lblDefaultType.Text = "默认收支类型";
            // 
            // grpDatabase
            // 
            this.grpDatabase.Controls.Add(this.btnRestore);
            this.grpDatabase.Controls.Add(this.btnBackup);
            this.grpDatabase.Controls.Add(this.btnBrowse);
            this.grpDatabase.Controls.Add(this.txtDatabasePath);
            this.grpDatabase.Controls.Add(this.lblDatabasePath);
            this.grpDatabase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDatabase.Location = new System.Drawing.Point(23, 253);
            this.grpDatabase.Name = "grpDatabase";
            this.grpDatabase.Size = new System.Drawing.Size(955, 144);
            this.grpDatabase.TabIndex = 2;
            this.grpDatabase.TabStop = false;
            this.grpDatabase.Text = "数据库设置";
            // 
            // btnBackup
            // 
            this.btnBackup.Location = new System.Drawing.Point(576, 68);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(102, 36);
            this.btnBackup.TabIndex = 3;
            this.btnBackup.Text = "备份数据库";
            this.btnBackup.UseVisualStyleBackColor = true;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(460, 68);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 36);
            this.btnBrowse.TabIndex = 3;
            this.btnBrowse.Text = "浏览";
            this.btnBrowse.UseVisualStyleBackColor = true;
            // 
            // txtDatabasePath
            // 
            this.txtDatabasePath.Location = new System.Drawing.Point(160, 68);
            this.txtDatabasePath.Name = "txtDatabasePath";
            this.txtDatabasePath.ReadOnly = true;
            this.txtDatabasePath.Size = new System.Drawing.Size(263, 28);
            this.txtDatabasePath.TabIndex = 2;
            // 
            // lblDatabasePath
            // 
            this.lblDatabasePath.AutoSize = true;
            this.lblDatabasePath.Location = new System.Drawing.Point(47, 71);
            this.lblDatabasePath.Name = "lblDatabasePath";
            this.lblDatabasePath.Size = new System.Drawing.Size(98, 18);
            this.lblDatabasePath.TabIndex = 1;
            this.lblDatabasePath.Text = "数据库路径";
            // 
            // grpOther
            // 
            this.grpOther.Controls.Add(this.chkAutoBackup);
            this.grpOther.Controls.Add(this.btnResetSettings);
            this.grpOther.Controls.Add(this.btnSaveSettings);
            this.grpOther.Controls.Add(this.chkConfirmDelete);
            this.grpOther.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOther.Location = new System.Drawing.Point(23, 403);
            this.grpOther.Name = "grpOther";
            this.grpOther.Size = new System.Drawing.Size(955, 274);
            this.grpOther.TabIndex = 3;
            this.grpOther.TabStop = false;
            this.grpOther.Text = "其他设置";
            // 
            // chkAutoBackup
            // 
            this.chkAutoBackup.AutoSize = true;
            this.chkAutoBackup.Location = new System.Drawing.Point(91, 127);
            this.chkAutoBackup.Name = "chkAutoBackup";
            this.chkAutoBackup.Size = new System.Drawing.Size(196, 22);
            this.chkAutoBackup.TabIndex = 0;
            this.chkAutoBackup.Text = "退出程序时自动备份";
            this.chkAutoBackup.UseVisualStyleBackColor = true;
            // 
            // btnResetSettings
            // 
            this.btnResetSettings.Location = new System.Drawing.Point(262, 201);
            this.btnResetSettings.Name = "btnResetSettings";
            this.btnResetSettings.Size = new System.Drawing.Size(152, 36);
            this.btnResetSettings.TabIndex = 3;
            this.btnResetSettings.Text = "恢复默认设置";
            this.btnResetSettings.UseVisualStyleBackColor = true;
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.Location = new System.Drawing.Point(91, 201);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(98, 36);
            this.btnSaveSettings.TabIndex = 3;
            this.btnSaveSettings.Text = "保存设置";
            this.btnSaveSettings.UseVisualStyleBackColor = true;
            // 
            // chkConfirmDelete
            // 
            this.chkConfirmDelete.AutoSize = true;
            this.chkConfirmDelete.Location = new System.Drawing.Point(91, 65);
            this.chkConfirmDelete.Name = "chkConfirmDelete";
            this.chkConfirmDelete.Size = new System.Drawing.Size(232, 22);
            this.chkConfirmDelete.TabIndex = 0;
            this.chkConfirmDelete.Text = "删除账目时进行二次确认";
            this.chkConfirmDelete.UseVisualStyleBackColor = true;
            // 
            // btnRestore
            // 
            this.btnRestore.Location = new System.Drawing.Point(718, 68);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(122, 36);
            this.btnRestore.TabIndex = 4;
            this.btnRestore.Text = "恢复数据库";
            this.btnRestore.UseVisualStyleBackColor = true;
            // 
            // SettingsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.tlpSettings);
            this.Name = "SettingsControl";
            this.Size = new System.Drawing.Size(1001, 700);
            this.tlpSettings.ResumeLayout(false);
            this.tlpSettings.PerformLayout();
            this.grpDefault.ResumeLayout(false);
            this.grpDefault.PerformLayout();
            this.grpDatabase.ResumeLayout(false);
            this.grpDatabase.PerformLayout();
            this.grpOther.ResumeLayout(false);
            this.grpOther.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpSettings;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpDefault;
        private System.Windows.Forms.ComboBox cmbDefaultMonth;
        private System.Windows.Forms.Label lblDefaultMonth;
        private System.Windows.Forms.ComboBox cmbDefaultType;
        private System.Windows.Forms.Label lblDefaultType;
        private System.Windows.Forms.ComboBox cmbDefaultCategory;
        private System.Windows.Forms.Label lblDefaultCategory;
        private System.Windows.Forms.GroupBox grpDatabase;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtDatabasePath;
        private System.Windows.Forms.Label lblDatabasePath;
        private System.Windows.Forms.GroupBox grpOther;
        private System.Windows.Forms.CheckBox chkAutoBackup;
        private System.Windows.Forms.Button btnResetSettings;
        private System.Windows.Forms.Button btnSaveSettings;
        private System.Windows.Forms.CheckBox chkConfirmDelete;
        private System.Windows.Forms.Button btnRestore;
    }
}
