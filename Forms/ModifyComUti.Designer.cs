namespace KomunaliniuP.Forms
{
    partial class ModifyComUti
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
            txtCommunityId = new TextBox();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCommunityName = new TextBox();
            cmbService = new ComboBox();
            txtPrice = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 17);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // txtCommunityId
            // 
            txtCommunityId.Location = new Point(46, 12);
            txtCommunityId.Name = "txtCommunityId";
            txtCommunityId.Size = new Size(39, 23);
            txtCommunityId.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(91, 12);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Užkrauti";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnLoad_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 65);
            label2.Name = "label2";
            label2.Size = new Size(50, 15);
            label2.TabIndex = 3;
            label2.Text = "Bendrija";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 96);
            label3.Name = "label3";
            label3.Size = new Size(54, 15);
            label3.TabIndex = 4;
            label3.Text = "Paslauga";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(329, 128);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 5;
            label4.Text = "Kaina";
            // 
            // txtCommunityName
            // 
            txtCommunityName.Location = new Point(105, 62);
            txtCommunityName.Name = "txtCommunityName";
            txtCommunityName.ReadOnly = true;
            txtCommunityName.Size = new Size(327, 23);
            txtCommunityName.TabIndex = 6;
            // 
            // cmbService
            // 
            cmbService.FormattingEnabled = true;
            cmbService.Location = new Point(105, 93);
            cmbService.Name = "cmbService";
            cmbService.Size = new Size(327, 23);
            cmbService.TabIndex = 7;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(371, 125);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(61, 23);
            txtPrice.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(191, 166);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(79, 23);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Prideti ";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(357, 166);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Istrinti ";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(276, 166);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Keisti kaina";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // ModifyComUti
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 568);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtPrice);
            Controls.Add(cmbService);
            Controls.Add(txtCommunityName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(txtCommunityId);
            Controls.Add(label1);
            Name = "ModifyComUti";
            Text = "ModifyComUti";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCommunityId;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCommunityName;
        private ComboBox cmbService;
        private TextBox txtPrice;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
    }
}