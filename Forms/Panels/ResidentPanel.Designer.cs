namespace KomunaliniuP.Forms
{
    partial class ResidentPanel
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
            BtnUserRefresh = new Button();
            dataGridView1User = new DataGridView();
            labelTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1User).BeginInit();
            SuspendLayout();
            // 
            // BtnUserRefresh
            // 
            BtnUserRefresh.Location = new Point(15, 14);
            BtnUserRefresh.Name = "BtnUserRefresh";
            BtnUserRefresh.Size = new Size(75, 23);
            BtnUserRefresh.TabIndex = 1;
            BtnUserRefresh.Text = "Atnaujinti";
            BtnUserRefresh.UseVisualStyleBackColor = true;
            BtnUserRefresh.Click += BtnUserRefresh_Click;
            // 
            // dataGridView1User
            // 
            dataGridView1User.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1User.Location = new Point(15, 58);
            dataGridView1User.Name = "dataGridView1User";
            dataGridView1User.Size = new Size(1280, 544);
            dataGridView1User.TabIndex = 2;
            // 
            // labelTotal
            // 
            labelTotal.AutoSize = true;
            labelTotal.Location = new Point(162, 22);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(0, 15);
            labelTotal.TabIndex = 3;
            // 
            // ResidentPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelTotal);
            Controls.Add(dataGridView1User);
            Controls.Add(BtnUserRefresh);
            Name = "ResidentPanel";
            Size = new Size(1280, 720);
            ((System.ComponentModel.ISupportInitialize)dataGridView1User).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnUserRefresh;
        private DataGridView dataGridView1User;
        private Label labelTotal;
    }
}
