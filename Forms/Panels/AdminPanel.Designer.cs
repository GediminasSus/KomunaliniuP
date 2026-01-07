namespace KomunaliniuP.Forms
{
    partial class AdminPanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            comboBoxComSort = new ComboBox();
            TextBoxComSearch = new TextBox();
            dataGridViewCom = new DataGridView();
            BtnComModify = new Button();
            BtnComSort = new Button();
            BtnComSearch = new Button();
            BtnComRefresh = new Button();
            tabPage2 = new TabPage();
            dataGridViewUti = new DataGridView();
            textBoxUtiSearch = new TextBox();
            comboBoxUtiSort = new ComboBox();
            BtnUtiSearch = new Button();
            BtnUtiRefresh = new Button();
            BtnUtiSort = new Button();
            BtnUtiEdit = new Button();
            tabPage3 = new TabPage();
            checkBoxAdminAdmin = new CheckBox();
            dataGridViewAdminUser = new DataGridView();
            checkBoxAdminUser = new CheckBox();
            checkBoxAdminMan = new CheckBox();
            BtnAdminUserSearch = new Button();
            textBoxAdminUserSearch = new TextBox();
            BtnAdminUserRefresh = new Button();
            BtnAdminUserDelete = new Button();
            BtnAdmUserCrt = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCom).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUti).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAdminUser).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1015, 631);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BorderStyle = BorderStyle.FixedSingle;
            tabPage1.CausesValidation = false;
            tabPage1.Controls.Add(comboBoxComSort);
            tabPage1.Controls.Add(TextBoxComSearch);
            tabPage1.Controls.Add(dataGridViewCom);
            tabPage1.Controls.Add(BtnComModify);
            tabPage1.Controls.Add(BtnComSort);
            tabPage1.Controls.Add(BtnComSearch);
            tabPage1.Controls.Add(BtnComRefresh);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1007, 603);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Bendrijos";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // comboBoxComSort
            // 
            comboBoxComSort.AllowDrop = true;
            comboBoxComSort.BackColor = SystemColors.Window;
            comboBoxComSort.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxComSort.FormattingEnabled = true;
            comboBoxComSort.Items.AddRange(new object[] { "Id 1-2", "Id 2-1", "Pavadinimas A-B", "Pavadinimas B-A" });
            comboBoxComSort.Location = new Point(586, 6);
            comboBoxComSort.Name = "comboBoxComSort";
            comboBoxComSort.Size = new Size(128, 23);
            comboBoxComSort.TabIndex = 22;
            // 
            // TextBoxComSearch
            // 
            TextBoxComSearch.Location = new Point(854, 6);
            TextBoxComSearch.Name = "TextBoxComSearch";
            TextBoxComSearch.Size = new Size(145, 23);
            TextBoxComSearch.TabIndex = 21;
            // 
            // dataGridViewCom
            // 
            dataGridViewCom.AllowUserToAddRows = false;
            dataGridViewCom.AllowUserToDeleteRows = false;
            dataGridViewCom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCom.Location = new Point(6, 35);
            dataGridViewCom.Name = "dataGridViewCom";
            dataGridViewCom.ReadOnly = true;
            dataGridViewCom.Size = new Size(1280, 564);
            dataGridViewCom.TabIndex = 20;
            // 
            // BtnComModify
            // 
            BtnComModify.Location = new Point(6, 7);
            BtnComModify.Name = "BtnComModify";
            BtnComModify.Size = new Size(219, 23);
            BtnComModify.TabIndex = 19;
            BtnComModify.Text = "Trinti/Redaguoti/Kurti Bendriją";
            BtnComModify.UseVisualStyleBackColor = true;
            BtnComModify.Click += BtnComModify_Click_1;
            // 
            // BtnComSort
            // 
            BtnComSort.Location = new Point(505, 7);
            BtnComSort.Name = "BtnComSort";
            BtnComSort.Size = new Size(75, 23);
            BtnComSort.TabIndex = 18;
            BtnComSort.Text = "Rušiuoti";
            BtnComSort.UseVisualStyleBackColor = true;
            BtnComSort.Click += BtnComSort_Click;
            // 
            // BtnComSearch
            // 
            BtnComSearch.Location = new Point(773, 6);
            BtnComSearch.Name = "BtnComSearch";
            BtnComSearch.Size = new Size(75, 23);
            BtnComSearch.TabIndex = 17;
            BtnComSearch.Text = "Paieška";
            BtnComSearch.UseVisualStyleBackColor = true;
            BtnComSearch.Click += BtnComSearch_Click;
            // 
            // BtnComRefresh
            // 
            BtnComRefresh.Location = new Point(231, 7);
            BtnComRefresh.Name = "BtnComRefresh";
            BtnComRefresh.Size = new Size(104, 23);
            BtnComRefresh.TabIndex = 16;
            BtnComRefresh.Text = "Atnaujinti Sąraša";
            BtnComRefresh.UseVisualStyleBackColor = true;
            BtnComRefresh.Click += BtnRefreshCom_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dataGridViewUti);
            tabPage2.Controls.Add(textBoxUtiSearch);
            tabPage2.Controls.Add(comboBoxUtiSort);
            tabPage2.Controls.Add(BtnUtiSearch);
            tabPage2.Controls.Add(BtnUtiRefresh);
            tabPage2.Controls.Add(BtnUtiSort);
            tabPage2.Controls.Add(BtnUtiEdit);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1007, 603);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Paslaugos";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridViewUti
            // 
            dataGridViewUti.AllowUserToAddRows = false;
            dataGridViewUti.AllowUserToDeleteRows = false;
            dataGridViewUti.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUti.Location = new Point(6, 35);
            dataGridViewUti.Name = "dataGridViewUti";
            dataGridViewUti.ReadOnly = true;
            dataGridViewUti.Size = new Size(1280, 564);
            dataGridViewUti.TabIndex = 11;
            // 
            // textBoxUtiSearch
            // 
            textBoxUtiSearch.Location = new Point(842, 7);
            textBoxUtiSearch.Name = "textBoxUtiSearch";
            textBoxUtiSearch.Size = new Size(143, 23);
            textBoxUtiSearch.TabIndex = 10;
            // 
            // comboBoxUtiSort
            // 
            comboBoxUtiSort.AllowDrop = true;
            comboBoxUtiSort.BackColor = SystemColors.Window;
            comboBoxUtiSort.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxUtiSort.FormattingEnabled = true;
            comboBoxUtiSort.Items.AddRange(new object[] { "Id 1-2", "Id 2-1", "Pavadinimas A-B", "Pavadinimas B-A" });
            comboBoxUtiSort.Location = new Point(589, 7);
            comboBoxUtiSort.Name = "comboBoxUtiSort";
            comboBoxUtiSort.Size = new Size(128, 23);
            comboBoxUtiSort.TabIndex = 9;
            // 
            // BtnUtiSearch
            // 
            BtnUtiSearch.Location = new Point(761, 6);
            BtnUtiSearch.Name = "BtnUtiSearch";
            BtnUtiSearch.Size = new Size(75, 23);
            BtnUtiSearch.TabIndex = 5;
            BtnUtiSearch.Text = "Paieška";
            BtnUtiSearch.UseVisualStyleBackColor = true;
            BtnUtiSearch.Click += BtnUtiSearch_Click;
            // 
            // BtnUtiRefresh
            // 
            BtnUtiRefresh.Location = new Point(288, 6);
            BtnUtiRefresh.Name = "BtnUtiRefresh";
            BtnUtiRefresh.Size = new Size(115, 23);
            BtnUtiRefresh.TabIndex = 4;
            BtnUtiRefresh.Text = "Atnaujinti Sąrašą";
            BtnUtiRefresh.UseVisualStyleBackColor = true;
            BtnUtiRefresh.Click += BtnUtiRefresh_Click;
            // 
            // BtnUtiSort
            // 
            BtnUtiSort.Location = new Point(508, 6);
            BtnUtiSort.Name = "BtnUtiSort";
            BtnUtiSort.Size = new Size(75, 23);
            BtnUtiSort.TabIndex = 3;
            BtnUtiSort.Text = "Rušiuoti";
            BtnUtiSort.UseVisualStyleBackColor = true;
            BtnUtiSort.Click += BtnUtiSort_Click;
            // 
            // BtnUtiEdit
            // 
            BtnUtiEdit.Location = new Point(6, 7);
            BtnUtiEdit.Name = "BtnUtiEdit";
            BtnUtiEdit.Size = new Size(199, 23);
            BtnUtiEdit.TabIndex = 2;
            BtnUtiEdit.Text = "Trinti/Redaguoti/Kurti Paslaugą";
            BtnUtiEdit.UseVisualStyleBackColor = true;
            BtnUtiEdit.Click += BtnUtiEdit_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(checkBoxAdminAdmin);
            tabPage3.Controls.Add(dataGridViewAdminUser);
            tabPage3.Controls.Add(checkBoxAdminUser);
            tabPage3.Controls.Add(checkBoxAdminMan);
            tabPage3.Controls.Add(BtnAdminUserSearch);
            tabPage3.Controls.Add(textBoxAdminUserSearch);
            tabPage3.Controls.Add(BtnAdminUserRefresh);
            tabPage3.Controls.Add(BtnAdminUserDelete);
            tabPage3.Controls.Add(BtnAdmUserCrt);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1007, 603);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Vartotojai";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // checkBoxAdminAdmin
            // 
            checkBoxAdminAdmin.AutoSize = true;
            checkBoxAdminAdmin.Checked = true;
            checkBoxAdminAdmin.CheckState = CheckState.Checked;
            checkBoxAdminAdmin.Location = new Point(526, 9);
            checkBoxAdminAdmin.Name = "checkBoxAdminAdmin";
            checkBoxAdminAdmin.Size = new Size(114, 19);
            checkBoxAdminAdmin.TabIndex = 10;
            checkBoxAdminAdmin.Text = "Administratorius";
            checkBoxAdminAdmin.UseVisualStyleBackColor = true;
            // 
            // dataGridViewAdminUser
            // 
            dataGridViewAdminUser.AllowUserToAddRows = false;
            dataGridViewAdminUser.AllowUserToDeleteRows = false;
            dataGridViewAdminUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAdminUser.Location = new Point(6, 34);
            dataGridViewAdminUser.Name = "dataGridViewAdminUser";
            dataGridViewAdminUser.ReadOnly = true;
            dataGridViewAdminUser.Size = new Size(1280, 564);
            dataGridViewAdminUser.TabIndex = 9;
            // 
            // checkBoxAdminUser
            // 
            checkBoxAdminUser.AutoSize = true;
            checkBoxAdminUser.Checked = true;
            checkBoxAdminUser.CheckState = CheckState.Checked;
            checkBoxAdminUser.Location = new Point(442, 9);
            checkBoxAdminUser.Name = "checkBoxAdminUser";
            checkBoxAdminUser.Size = new Size(78, 19);
            checkBoxAdminUser.TabIndex = 8;
            checkBoxAdminUser.Text = "Vartotojas";
            checkBoxAdminUser.UseVisualStyleBackColor = true;
            // 
            // checkBoxAdminMan
            // 
            checkBoxAdminMan.AutoSize = true;
            checkBoxAdminMan.Checked = true;
            checkBoxAdminMan.CheckState = CheckState.Checked;
            checkBoxAdminMan.Location = new Point(341, 9);
            checkBoxAdminMan.Name = "checkBoxAdminMan";
            checkBoxAdminMan.Size = new Size(95, 19);
            checkBoxAdminMan.TabIndex = 7;
            checkBoxAdminMan.Text = "Vadybininkas";
            checkBoxAdminMan.UseVisualStyleBackColor = true;
            // 
            // BtnAdminUserSearch
            // 
            BtnAdminUserSearch.Location = new Point(776, 6);
            BtnAdminUserSearch.Name = "BtnAdminUserSearch";
            BtnAdminUserSearch.Size = new Size(75, 23);
            BtnAdminUserSearch.TabIndex = 6;
            BtnAdminUserSearch.Text = "Paieška";
            BtnAdminUserSearch.UseVisualStyleBackColor = true;
            BtnAdminUserSearch.Click += BtnAdminUserSearch_Click;
            // 
            // textBoxAdminUserSearch
            // 
            textBoxAdminUserSearch.Location = new Point(857, 7);
            textBoxAdminUserSearch.Name = "textBoxAdminUserSearch";
            textBoxAdminUserSearch.Size = new Size(144, 23);
            textBoxAdminUserSearch.TabIndex = 5;
            // 
            // BtnAdminUserRefresh
            // 
            BtnAdminUserRefresh.Location = new Point(214, 6);
            BtnAdminUserRefresh.Name = "BtnAdminUserRefresh";
            BtnAdminUserRefresh.Size = new Size(112, 23);
            BtnAdminUserRefresh.TabIndex = 2;
            BtnAdminUserRefresh.Text = "Atnaujinti Sąraša";
            BtnAdminUserRefresh.UseVisualStyleBackColor = true;
            BtnAdminUserRefresh.Click += BtnAdminUserRefresh_Click;
            // 
            // BtnAdminUserDelete
            // 
            BtnAdminUserDelete.Location = new Point(108, 6);
            BtnAdminUserDelete.Name = "BtnAdminUserDelete";
            BtnAdminUserDelete.Size = new Size(100, 23);
            BtnAdminUserDelete.TabIndex = 1;
            BtnAdminUserDelete.Text = "Trinti Vartotoją";
            BtnAdminUserDelete.UseVisualStyleBackColor = true;
            BtnAdminUserDelete.Click += BtnAdminUserDelete_Click;
            // 
            // BtnAdmUserCrt
            // 
            BtnAdmUserCrt.Location = new Point(6, 6);
            BtnAdmUserCrt.Name = "BtnAdmUserCrt";
            BtnAdmUserCrt.Size = new Size(96, 23);
            BtnAdmUserCrt.TabIndex = 0;
            BtnAdmUserCrt.Text = "Kurti Vartotoją";
            BtnAdmUserCrt.UseVisualStyleBackColor = true;
            BtnAdmUserCrt.Click += BtnAdmUserCrt_Click;
            // 
            // AdminPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabControl1);
            Name = "AdminPanel";
            Size = new Size(1015, 631);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCom).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUti).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAdminUser).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage1;
        private Button BtnUtiSearch;
        private Button BtnUtiRefresh;
        private Button BtnUtiSort;
        private Button BtnUtiEdit;
        private ComboBox comboBoxUtiSort;
        private TextBox textBoxUtiSearch;
        private Button BtnAdminUserRefresh;
        private Button BtnAdminUserDelete;
        private Button BtnAdmUserCrt;
        private CheckBox checkBoxAdminUser;
        private CheckBox checkBoxAdminMan;
        private Button BtnAdminUserSearch;
        private TextBox textBoxAdminUserSearch;
        private DataGridView dataGridViewUti;
        private DataGridView dataGridViewAdminUser;
        private ComboBox comboBoxComSort;
        private TextBox TextBoxComSearch;
        private DataGridView dataGridViewCom;
        private Button BtnComModify;
        private Button BtnComSort;
        private Button BtnComSearch;
        private Button BtnComRefresh;
        private CheckBox checkBoxAdminAdmin;
    }
}
