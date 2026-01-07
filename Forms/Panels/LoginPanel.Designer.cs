namespace KomunaliniuP.Forms
{
    partial class LoginPanel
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
            BoxLgnName = new TextBox();
            BoxLgnPassw = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnLgn = new Button();
            SuspendLayout();
            // 
            // BoxLgnName
            // 
            BoxLgnName.Location = new Point(556, 328);
            BoxLgnName.Name = "BoxLgnName";
            BoxLgnName.Size = new Size(137, 23);
            BoxLgnName.TabIndex = 0;
            // 
            // BoxLgnPassw
            // 
            BoxLgnPassw.Location = new Point(556, 373);
            BoxLgnPassw.Name = "BoxLgnPassw";
            BoxLgnPassw.PasswordChar = '*';
            BoxLgnPassw.Size = new Size(137, 23);
            BoxLgnPassw.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(423, 331);
            label1.Name = "label1";
            label1.Size = new Size(111, 15);
            label1.TabIndex = 2;
            label1.Text = "Prisijungimo vardas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(468, 376);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 3;
            label2.Text = "Slaptažodis";
            // 
            // btnLgn
            // 
            btnLgn.Location = new Point(583, 419);
            btnLgn.Name = "btnLgn";
            btnLgn.Size = new Size(83, 28);
            btnLgn.TabIndex = 4;
            btnLgn.Text = "Prisijungti";
            btnLgn.UseVisualStyleBackColor = true;
            btnLgn.Click += btnLgn_click;
            // 
            // LoginPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(btnLgn);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(BoxLgnPassw);
            Controls.Add(BoxLgnName);
            Name = "LoginPanel";
            Size = new Size(1280, 720);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox BoxLgnName;
        private TextBox BoxLgnPassw;
        private Label label1;
        private Label label2;
        private Button btnLgn;
    }
}
