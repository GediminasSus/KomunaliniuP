namespace KomunaliniuP.Forms
{
    partial class DeleteUser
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
            label1 = new Label();
            textBoxDeleteUserID = new TextBox();
            BtnDeleteUserLoad = new Button();
            BtnDeleteUserDelete = new Button();
            dgvDeleteUser = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDeleteUser).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // textBoxDeleteUserID
            // 
            textBoxDeleteUserID.Location = new Point(36, 6);
            textBoxDeleteUserID.Name = "textBoxDeleteUserID";
            textBoxDeleteUserID.Size = new Size(100, 23);
            textBoxDeleteUserID.TabIndex = 1;
            // 
            // BtnDeleteUserLoad
            // 
            BtnDeleteUserLoad.Location = new Point(156, 6);
            BtnDeleteUserLoad.Name = "BtnDeleteUserLoad";
            BtnDeleteUserLoad.Size = new Size(75, 23);
            BtnDeleteUserLoad.TabIndex = 2;
            BtnDeleteUserLoad.Text = "Užkrauti";
            BtnDeleteUserLoad.UseVisualStyleBackColor = true;
            BtnDeleteUserLoad.Click += BtnDeleteUserLoad_Click;
            // 
            // BtnDeleteUserDelete
            // 
            BtnDeleteUserDelete.Location = new Point(246, 6);
            BtnDeleteUserDelete.Name = "BtnDeleteUserDelete";
            BtnDeleteUserDelete.Size = new Size(75, 23);
            BtnDeleteUserDelete.TabIndex = 3;
            BtnDeleteUserDelete.Text = "Ištrinti ";
            BtnDeleteUserDelete.UseVisualStyleBackColor = true;
            BtnDeleteUserDelete.Click += BtnDeleteUserDelete_Click;
            // 
            // dgvDeleteUser
            // 
            dgvDeleteUser.AllowUserToAddRows = false;
            dgvDeleteUser.AllowUserToDeleteRows = false;
            dgvDeleteUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeleteUser.Location = new Point(12, 35);
            dgvDeleteUser.Name = "dgvDeleteUser";
            dgvDeleteUser.ReadOnly = true;
            dgvDeleteUser.Size = new Size(776, 403);
            dgvDeleteUser.TabIndex = 4;
            // 
            // DeleteUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvDeleteUser);
            Controls.Add(BtnDeleteUserDelete);
            Controls.Add(BtnDeleteUserLoad);
            Controls.Add(textBoxDeleteUserID);
            Controls.Add(label1);
            Name = "DeleteUser";
            Text = "DeleteUser";
            ((System.ComponentModel.ISupportInitialize)dgvDeleteUser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxDeleteUserID;
        private Button BtnDeleteUserLoad;
        private Button BtnDeleteUserDelete;
        private DataGridView dgvDeleteUser;
    }
}