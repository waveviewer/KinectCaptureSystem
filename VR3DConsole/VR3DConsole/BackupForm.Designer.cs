
namespace VR3DConsole
{
    partial class BackupForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BackupForm));
            this.listViewProjects = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxRows = new System.Windows.Forms.ComboBox();
            this.buttonBackup = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonCancle = new System.Windows.Forms.Button();
            this.checkBoxRawCopyMode = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonChooseAll = new System.Windows.Forms.Button();
            this.buttonChooseNone = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listViewProjects
            // 
            this.listViewProjects.CheckBoxes = true;
            this.listViewProjects.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listViewProjects.Dock = System.Windows.Forms.DockStyle.Top;
            this.listViewProjects.GridLines = true;
            this.listViewProjects.HideSelection = false;
            this.listViewProjects.Location = new System.Drawing.Point(0, 0);
            this.listViewProjects.Name = "listViewProjects";
            this.listViewProjects.Size = new System.Drawing.Size(378, 332);
            this.listViewProjects.TabIndex = 0;
            this.listViewProjects.UseCompatibleStateImageBehavior = false;
            this.listViewProjects.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "No.";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "工程名";
            this.columnHeader2.Width = 308;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 378);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "组名";
            // 
            // comboBoxRows
            // 
            this.comboBoxRows.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRows.FormattingEnabled = true;
            this.comboBoxRows.Location = new System.Drawing.Point(90, 375);
            this.comboBoxRows.Name = "comboBoxRows";
            this.comboBoxRows.Size = new System.Drawing.Size(246, 20);
            this.comboBoxRows.TabIndex = 2;
            this.comboBoxRows.SelectedIndexChanged += new System.EventHandler(this.comboBoxRows_SelectedIndexChanged);
            // 
            // buttonBackup
            // 
            this.buttonBackup.Location = new System.Drawing.Point(46, 453);
            this.buttonBackup.Name = "buttonBackup";
            this.buttonBackup.Size = new System.Drawing.Size(75, 23);
            this.buttonBackup.TabIndex = 3;
            this.buttonBackup.Text = "备份";
            this.buttonBackup.UseVisualStyleBackColor = true;
            this.buttonBackup.Click += new System.EventHandler(this.buttonBackup_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(155, 453);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(75, 23);
            this.buttonDelete.TabIndex = 3;
            this.buttonDelete.Text = "删除";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonCancle
            // 
            this.buttonCancle.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancle.Location = new System.Drawing.Point(261, 453);
            this.buttonCancle.Name = "buttonCancle";
            this.buttonCancle.Size = new System.Drawing.Size(75, 23);
            this.buttonCancle.TabIndex = 3;
            this.buttonCancle.Text = "取消";
            this.buttonCancle.UseVisualStyleBackColor = true;
            this.buttonCancle.Click += new System.EventHandler(this.buttonCancle_Click);
            // 
            // checkBoxRawCopyMode
            // 
            this.checkBoxRawCopyMode.AutoSize = true;
            this.checkBoxRawCopyMode.Checked = true;
            this.checkBoxRawCopyMode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxRawCopyMode.Location = new System.Drawing.Point(57, 407);
            this.checkBoxRawCopyMode.Name = "checkBoxRawCopyMode";
            this.checkBoxRawCopyMode.Size = new System.Drawing.Size(150, 16);
            this.checkBoxRawCopyMode.TabIndex = 5;
            this.checkBoxRawCopyMode.Text = "Raw文件转换为普通格式";
            this.checkBoxRawCopyMode.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(55, 426);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(179, 12);
            this.label2.TabIndex = 6;
            this.label2.Text = "使用此功能请保证下位机GPU正常";
            // 
            // buttonChooseAll
            // 
            this.buttonChooseAll.Location = new System.Drawing.Point(90, 338);
            this.buttonChooseAll.Name = "buttonChooseAll";
            this.buttonChooseAll.Size = new System.Drawing.Size(75, 23);
            this.buttonChooseAll.TabIndex = 7;
            this.buttonChooseAll.Text = "全选";
            this.buttonChooseAll.UseVisualStyleBackColor = true;
            this.buttonChooseAll.Click += new System.EventHandler(this.buttonChooseAll_Click);
            // 
            // buttonChooseNone
            // 
            this.buttonChooseNone.Location = new System.Drawing.Point(216, 338);
            this.buttonChooseNone.Name = "buttonChooseNone";
            this.buttonChooseNone.Size = new System.Drawing.Size(75, 23);
            this.buttonChooseNone.TabIndex = 7;
            this.buttonChooseNone.Text = "全不选";
            this.buttonChooseNone.UseVisualStyleBackColor = true;
            this.buttonChooseNone.Click += new System.EventHandler(this.buttonChooseNone_Click);
            // 
            // BackupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 502);
            this.Controls.Add(this.buttonChooseNone);
            this.Controls.Add(this.buttonChooseAll);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.checkBoxRawCopyMode);
            this.Controls.Add(this.buttonCancle);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonBackup);
            this.Controls.Add(this.comboBoxRows);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listViewProjects);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BackupForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "备份与删除";
            this.Load += new System.EventHandler(this.BackupForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listViewProjects;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxRows;
        private System.Windows.Forms.Button buttonBackup;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonCancle;
        private System.Windows.Forms.CheckBox checkBoxRawCopyMode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonChooseAll;
        private System.Windows.Forms.Button buttonChooseNone;
    }
}