namespace KomunaliniuP.Forms
{
    partial class ModifyCommunity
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
            textBoxModComId = new TextBox();
            BtnModComLoad = new Button();
            textBoxModComName = new TextBox();
            textBoxModComAdress = new TextBox();
            textBoxModComNameEdit = new TextBox();
            textBoxModComAdressEdit = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            BtnModComSave = new Button();
            BtnModComDelete = new Button();
            label6 = new Label();
            label7 = new Label();
            BtnModComNew = new Button();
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
            // textBoxModComId
            // 
            textBoxModComId.Location = new Point(36, 6);
            textBoxModComId.Name = "textBoxModComId";
            textBoxModComId.Size = new Size(100, 23);
            textBoxModComId.TabIndex = 1;
            // 
            // BtnModComLoad
            // 
            BtnModComLoad.Location = new Point(142, 6);
            BtnModComLoad.Name = "BtnModComLoad";
            BtnModComLoad.Size = new Size(75, 23);
            BtnModComLoad.TabIndex = 2;
            BtnModComLoad.Text = "Užkrauti";
            BtnModComLoad.UseVisualStyleBackColor = true;
            BtnModComLoad.Click += BtnModComLoad_Click;
            // 
            // textBoxModComName
            // 
            textBoxModComName.Location = new Point(117, 110);
            textBoxModComName.Name = "textBoxModComName";
            textBoxModComName.ReadOnly = true;
            textBoxModComName.Size = new Size(368, 23);
            textBoxModComName.TabIndex = 3;
            // 
            // textBoxModComAdress
            // 
            textBoxModComAdress.Location = new Point(117, 160);
            textBoxModComAdress.Name = "textBoxModComAdress";
            textBoxModComAdress.ReadOnly = true;
            textBoxModComAdress.Size = new Size(368, 23);
            textBoxModComAdress.TabIndex = 4;
            // 
            // textBoxModComNameEdit
            // 
            textBoxModComNameEdit.Location = new Point(117, 268);
            textBoxModComNameEdit.Name = "textBoxModComNameEdit";
            textBoxModComNameEdit.Size = new Size(368, 23);
            textBoxModComNameEdit.TabIndex = 5;
            // 
            // textBoxModComAdressEdit
            // 
            textBoxModComAdressEdit.Location = new Point(117, 301);
            textBoxModComAdressEdit.Name = "textBoxModComAdressEdit";
            textBoxModComAdressEdit.Size = new Size(368, 23);
            textBoxModComAdressEdit.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 163);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 7;
            label2.Text = "Adresas";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 113);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 8;
            label3.Text = "Pavadinimas";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(142, 92);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 9;
            label4.Text = "Esamas";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(142, 250);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 10;
            label5.Text = "Naujas";
            // 
            // BtnModComSave
            // 
            BtnModComSave.Location = new Point(117, 381);
            BtnModComSave.Name = "BtnModComSave";
            BtnModComSave.Size = new Size(136, 23);
            BtnModComSave.TabIndex = 11;
            BtnModComSave.Text = "Išsaugoti pakeitimus";
            BtnModComSave.UseVisualStyleBackColor = true;
            BtnModComSave.Click += BtnModComSave_Click;
            // 
            // BtnModComDelete
            // 
            BtnModComDelete.Location = new Point(256, 5);
            BtnModComDelete.Name = "BtnModComDelete";
            BtnModComDelete.Size = new Size(75, 23);
            BtnModComDelete.TabIndex = 12;
            BtnModComDelete.Text = "Ištrinti Bendriją";
            BtnModComDelete.UseVisualStyleBackColor = true;
            BtnModComDelete.Click += BtnModComDelete_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(48, 304);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 13;
            label6.Text = "Adresas";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(36, 271);
            label7.Name = "label7";
            label7.Size = new Size(74, 15);
            label7.TabIndex = 14;
            label7.Text = "Pavadinimas";
            // 
            // BtnModComNew
            // 
            BtnModComNew.Location = new Point(259, 381);
            BtnModComNew.Name = "BtnModComNew";
            BtnModComNew.Size = new Size(136, 23);
            BtnModComNew.TabIndex = 15;
            BtnModComNew.Text = "Kurti nauja";
            BtnModComNew.UseVisualStyleBackColor = true;
            BtnModComNew.Click += BtnModComNew_Click;
            // 
            // ModifyCommunity
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 480);
            Controls.Add(BtnModComNew);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(BtnModComDelete);
            Controls.Add(BtnModComSave);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBoxModComAdressEdit);
            Controls.Add(textBoxModComNameEdit);
            Controls.Add(textBoxModComAdress);
            Controls.Add(textBoxModComName);
            Controls.Add(BtnModComLoad);
            Controls.Add(textBoxModComId);
            Controls.Add(label1);
            Name = "ModifyCommunity";
            Text = "ModifyCommunity";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxModComId;
        private Button BtnModComLoad;
        private TextBox textBoxModComName;
        private TextBox textBoxModComAdress;
        private TextBox textBoxModComNameEdit;
        private TextBox textBoxModComAdressEdit;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button BtnModComSave;
        private Button BtnModComDelete;
        private Label label6;
        private Label label7;
        private Button BtnModComNew;
    }
}