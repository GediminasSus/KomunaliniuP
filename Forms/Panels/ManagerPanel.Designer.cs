namespace KomunaliniuP.Forms
{
    partial class ManagerPanel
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
            BtnManComEdit = new Button();
            BtnRefreshManView = new Button();
            BtnManFilter = new Button();
            BtnManSearch = new Button();
            textBoxManSearch = new TextBox();
            comboBoxManFilter = new ComboBox();
            dataGridViewMan = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMan).BeginInit();
            SuspendLayout();
            // 
            // BtnManComEdit
            // 
            BtnManComEdit.Location = new Point(3, 3);
            BtnManComEdit.Name = "BtnManComEdit";
            BtnManComEdit.Size = new Size(125, 23);
            BtnManComEdit.TabIndex = 0;
            BtnManComEdit.Text = "Redaguoti Bendrija";
            BtnManComEdit.UseVisualStyleBackColor = true;
            BtnManComEdit.Click += BtnManComEdit_Click;
            // 
            // BtnRefreshManView
            // 
            BtnRefreshManView.Location = new Point(134, 3);
            BtnRefreshManView.Name = "BtnRefreshManView";
            BtnRefreshManView.Size = new Size(112, 23);
            BtnRefreshManView.TabIndex = 1;
            BtnRefreshManView.Text = "Atnaujinti Sąrašą";
            BtnRefreshManView.UseVisualStyleBackColor = true;
            BtnRefreshManView.Click += BtnRefreshManView_Click;
            // 
            // BtnManFilter
            // 
            BtnManFilter.Location = new Point(364, 3);
            BtnManFilter.Name = "BtnManFilter";
            BtnManFilter.Size = new Size(75, 23);
            BtnManFilter.TabIndex = 2;
            BtnManFilter.Text = "Rušiuoti";
            BtnManFilter.UseVisualStyleBackColor = true;
            BtnManFilter.Click += BtnManFilter_Click;
            // 
            // BtnManSearch
            // 
            BtnManSearch.Location = new Point(649, 4);
            BtnManSearch.Name = "BtnManSearch";
            BtnManSearch.Size = new Size(75, 23);
            BtnManSearch.TabIndex = 3;
            BtnManSearch.Text = "Paieška";
            BtnManSearch.UseVisualStyleBackColor = true;
            BtnManSearch.Click += BtnManSearch_Click;
            // 
            // textBoxManSearch
            // 
            textBoxManSearch.Location = new Point(730, 5);
            textBoxManSearch.Name = "textBoxManSearch";
            textBoxManSearch.Size = new Size(134, 23);
            textBoxManSearch.TabIndex = 4;
            // 
            // comboBoxManFilter
            // 
            comboBoxManFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxManFilter.FormattingEnabled = true;
            comboBoxManFilter.Items.AddRange(new object[] { "Id 1-2", "Id 2-1", "Pavadinimas A-B", "Pavadinimas B-A" });
            comboBoxManFilter.Location = new Point(445, 4);
            comboBoxManFilter.Name = "comboBoxManFilter";
            comboBoxManFilter.Size = new Size(121, 23);
            comboBoxManFilter.TabIndex = 5;
            // 
            // dataGridViewMan
            // 
            dataGridViewMan.AllowUserToAddRows = false;
            dataGridViewMan.AllowUserToDeleteRows = false;
            dataGridViewMan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMan.Location = new Point(3, 34);
            dataGridViewMan.Name = "dataGridViewMan";
            dataGridViewMan.ReadOnly = true;
            dataGridViewMan.Size = new Size(1280, 564);
            dataGridViewMan.TabIndex = 6;
            // 
            // ManagerPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGridViewMan);
            Controls.Add(comboBoxManFilter);
            Controls.Add(textBoxManSearch);
            Controls.Add(BtnManSearch);
            Controls.Add(BtnManFilter);
            Controls.Add(BtnRefreshManView);
            Controls.Add(BtnManComEdit);
            Name = "ManagerPanel";
            Size = new Size(1280, 720);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnManComEdit;
        private Button BtnRefreshManView;
        private Button BtnManFilter;
        private Button BtnManSearch;
        private TextBox textBoxManSearch;
        private ComboBox comboBoxManFilter;
        private DataGridView dataGridViewMan;
    }
}
