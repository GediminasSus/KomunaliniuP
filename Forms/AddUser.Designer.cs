namespace KomunaliniuP.Forms
{
    partial class AddUser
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
            label2 = new Label();
            label3 = new Label();
            Prisijungimo = new Label();
            textBoxAddUserName = new TextBox();
            textBoxAddUserSName = new TextBox();
            label4 = new Label();
            label6 = new Label();
            textBoxAddUserPnumber = new TextBox();
            textBoxAddUserEmail = new TextBox();
            checkBoxAddUserRole = new CheckBox();
            BtnAddUserGenerate = new Button();
            label11 = new Label();
            textBoxAddUserLgn = new TextBox();
            textBoxAddUserPass = new TextBox();
            BtnAddUserCreate = new Button();
            label5 = new Label();
            cmbAddUserUti = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 29);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 0;
            label1.Text = "Vardas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 56);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 1;
            label2.Text = "Pavardė";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(71, 85);
            label3.Name = "label3";
            label3.Size = new Size(30, 15);
            label3.TabIndex = 2;
            label3.Text = "Rolė";
            // 
            // Prisijungimo
            // 
            Prisijungimo.AutoSize = true;
            Prisijungimo.Location = new Point(27, 237);
            Prisijungimo.Name = "Prisijungimo";
            Prisijungimo.Size = new Size(74, 30);
            Prisijungimo.TabIndex = 3;
            Prisijungimo.Text = "Prisijungimo\r\nVardas";
            // 
            // textBoxAddUserName
            // 
            textBoxAddUserName.Location = new Point(107, 26);
            textBoxAddUserName.Name = "textBoxAddUserName";
            textBoxAddUserName.Size = new Size(100, 23);
            textBoxAddUserName.TabIndex = 5;
            // 
            // textBoxAddUserSName
            // 
            textBoxAddUserSName.Location = new Point(107, 53);
            textBoxAddUserSName.Name = "textBoxAddUserSName";
            textBoxAddUserSName.Size = new Size(100, 23);
            textBoxAddUserSName.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 115);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 9;
            label4.Text = "Tel. Numeris";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(46, 151);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 10;
            label6.Text = "El. paštas";
            // 
            // textBoxAddUserPnumber
            // 
            textBoxAddUserPnumber.Location = new Point(107, 115);
            textBoxAddUserPnumber.Name = "textBoxAddUserPnumber";
            textBoxAddUserPnumber.Size = new Size(100, 23);
            textBoxAddUserPnumber.TabIndex = 11;
            // 
            // textBoxAddUserEmail
            // 
            textBoxAddUserEmail.Location = new Point(107, 148);
            textBoxAddUserEmail.Name = "textBoxAddUserEmail";
            textBoxAddUserEmail.Size = new Size(100, 23);
            textBoxAddUserEmail.TabIndex = 12;
            // 
            // checkBoxAddUserRole
            // 
            checkBoxAddUserRole.AutoSize = true;
            checkBoxAddUserRole.Location = new Point(110, 86);
            checkBoxAddUserRole.Name = "checkBoxAddUserRole";
            checkBoxAddUserRole.Size = new Size(95, 19);
            checkBoxAddUserRole.TabIndex = 13;
            checkBoxAddUserRole.Text = "Vadybininkas";
            checkBoxAddUserRole.UseVisualStyleBackColor = true;
            // 
            // BtnAddUserGenerate
            // 
            BtnAddUserGenerate.Location = new Point(12, 208);
            BtnAddUserGenerate.Name = "BtnAddUserGenerate";
            BtnAddUserGenerate.Size = new Size(195, 23);
            BtnAddUserGenerate.TabIndex = 14;
            BtnAddUserGenerate.Text = "Generuoti Prisijungimo Duomenis";
            BtnAddUserGenerate.UseVisualStyleBackColor = true;
            BtnAddUserGenerate.Click += BtnAddUserGenerate_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(27, 285);
            label11.Name = "label11";
            label11.Size = new Size(66, 15);
            label11.TabIndex = 20;
            label11.Text = "Slaptažodis\r\n";
            // 
            // textBoxAddUserLgn
            // 
            textBoxAddUserLgn.Location = new Point(105, 237);
            textBoxAddUserLgn.Name = "textBoxAddUserLgn";
            textBoxAddUserLgn.Size = new Size(100, 23);
            textBoxAddUserLgn.TabIndex = 21;
            // 
            // textBoxAddUserPass
            // 
            textBoxAddUserPass.Location = new Point(105, 282);
            textBoxAddUserPass.Name = "textBoxAddUserPass";
            textBoxAddUserPass.Size = new Size(100, 23);
            textBoxAddUserPass.TabIndex = 22;
            // 
            // BtnAddUserCreate
            // 
            BtnAddUserCreate.Location = new Point(86, 332);
            BtnAddUserCreate.Name = "BtnAddUserCreate";
            BtnAddUserCreate.Size = new Size(119, 23);
            BtnAddUserCreate.TabIndex = 23;
            BtnAddUserCreate.Text = "Sukurti Vartotoja";
            BtnAddUserCreate.UseVisualStyleBackColor = true;
            BtnAddUserCreate.Click += BtnAddUserCreate_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(51, 181);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 24;
            label5.Text = "Bendrija";
            // 
            // cmbAddUserUti
            // 
            cmbAddUserUti.FormattingEnabled = true;
            cmbAddUserUti.Location = new Point(107, 178);
            cmbAddUserUti.Name = "cmbAddUserUti";
            cmbAddUserUti.Size = new Size(121, 23);
            cmbAddUserUti.TabIndex = 25;
            // 
            // AddUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(374, 450);
            Controls.Add(cmbAddUserUti);
            Controls.Add(label5);
            Controls.Add(BtnAddUserCreate);
            Controls.Add(textBoxAddUserPass);
            Controls.Add(textBoxAddUserLgn);
            Controls.Add(label11);
            Controls.Add(BtnAddUserGenerate);
            Controls.Add(checkBoxAddUserRole);
            Controls.Add(textBoxAddUserEmail);
            Controls.Add(textBoxAddUserPnumber);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(textBoxAddUserSName);
            Controls.Add(textBoxAddUserName);
            Controls.Add(Prisijungimo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddUser";
            Text = "AddUser";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label Prisijungimo;
        private TextBox textBoxAddUserName;
        private TextBox textBoxAddUserSName;
        private Label label4;
        private Label label6;
        private TextBox textBoxAddUserPnumber;
        private TextBox textBoxAddUserEmail;
        private CheckBox checkBoxAddUserRole;
        private Button BtnAddUserGenerate;
        private Label label11;
        private TextBox textBoxAddUserLgn;
        private TextBox textBoxAddUserPass;
        private Button BtnAddUserCreate;
        private Label label5;
        private ComboBox cmbAddUserUti;
    }
}