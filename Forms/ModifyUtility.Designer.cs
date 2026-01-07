namespace KomunaliniuP.Forms
{
    partial class ModifyUtility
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
            textBoxModUtiId = new TextBox();
            BtnModUtiLoad = new Button();
            BtnModUtiDelete = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBoxModUtiOldName = new TextBox();
            textBoxModUtiName = new TextBox();
            BtnModUtiSave = new Button();
            BtnModUtiNew = new Button();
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
            // textBoxModUtiId
            // 
            textBoxModUtiId.Location = new Point(36, 6);
            textBoxModUtiId.Name = "textBoxModUtiId";
            textBoxModUtiId.Size = new Size(89, 23);
            textBoxModUtiId.TabIndex = 1;
            // 
            // BtnModUtiLoad
            // 
            BtnModUtiLoad.Location = new Point(146, 6);
            BtnModUtiLoad.Name = "BtnModUtiLoad";
            BtnModUtiLoad.Size = new Size(75, 23);
            BtnModUtiLoad.TabIndex = 2;
            BtnModUtiLoad.Text = "Užkrauti";
            BtnModUtiLoad.UseVisualStyleBackColor = true;
            BtnModUtiLoad.Click += BtnModUtiLoad_Click;
            // 
            // BtnModUtiDelete
            // 
            BtnModUtiDelete.Location = new Point(270, 6);
            BtnModUtiDelete.Name = "BtnModUtiDelete";
            BtnModUtiDelete.Size = new Size(75, 23);
            BtnModUtiDelete.TabIndex = 3;
            BtnModUtiDelete.Text = "Ištrinti";
            BtnModUtiDelete.UseVisualStyleBackColor = true;
            BtnModUtiDelete.Click += BtnModUtiDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 110);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 4;
            label2.Text = "Pavadinimas";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(270, 89);
            label3.Name = "label3";
            label3.Size = new Size(37, 15);
            label3.TabIndex = 5;
            label3.Text = "Senas";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(270, 140);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 6;
            label4.Text = "Naujas";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 161);
            label5.Name = "label5";
            label5.Size = new Size(74, 15);
            label5.TabIndex = 7;
            label5.Text = "Pavadinimas";
            // 
            // textBoxModUtiOldName
            // 
            textBoxModUtiOldName.Location = new Point(111, 107);
            textBoxModUtiOldName.Name = "textBoxModUtiOldName";
            textBoxModUtiOldName.ReadOnly = true;
            textBoxModUtiOldName.Size = new Size(377, 23);
            textBoxModUtiOldName.TabIndex = 8;
            // 
            // textBoxModUtiName
            // 
            textBoxModUtiName.Location = new Point(111, 158);
            textBoxModUtiName.Name = "textBoxModUtiName";
            textBoxModUtiName.Size = new Size(377, 23);
            textBoxModUtiName.TabIndex = 9;
            // 
            // BtnModUtiSave
            // 
            BtnModUtiSave.Location = new Point(204, 222);
            BtnModUtiSave.Name = "BtnModUtiSave";
            BtnModUtiSave.Size = new Size(75, 23);
            BtnModUtiSave.TabIndex = 10;
            BtnModUtiSave.Text = "Išsaugoti pakeitimus";
            BtnModUtiSave.UseVisualStyleBackColor = true;
            BtnModUtiSave.Click += BtnModUtiSave_Click;
            // 
            // BtnModUtiNew
            // 
            BtnModUtiNew.Location = new Point(337, 222);
            BtnModUtiNew.Name = "BtnModUtiNew";
            BtnModUtiNew.Size = new Size(75, 23);
            BtnModUtiNew.TabIndex = 11;
            BtnModUtiNew.Text = "Kurti Nauja";
            BtnModUtiNew.UseVisualStyleBackColor = true;
            BtnModUtiNew.Click += BtnModUtiNew_Click;
            // 
            // ModifyUtility
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(674, 450);
            Controls.Add(BtnModUtiNew);
            Controls.Add(BtnModUtiSave);
            Controls.Add(textBoxModUtiName);
            Controls.Add(textBoxModUtiOldName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(BtnModUtiDelete);
            Controls.Add(BtnModUtiLoad);
            Controls.Add(textBoxModUtiId);
            Controls.Add(label1);
            Name = "ModifyUtility";
            Text = "ModifyUtility";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxModUtiId;
        private Button BtnModUtiLoad;
        private Button BtnModUtiDelete;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBoxModUtiOldName;
        private TextBox textBoxModUtiName;
        private Button BtnModUtiSave;
        private Button BtnModUtiNew;
    }
}