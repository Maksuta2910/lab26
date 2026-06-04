namespace Lab26
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCompany = new TextBox();
            txtHeadline = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtDescription = new TextBox();
            cmbTemplates = new ComboBox();
            picPreview = new PictureBox();
            btnGenerate = new Button();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            SuspendLayout();
            // 
            // txtCompany
            // 
            txtCompany.Location = new Point(154, 40);
            txtCompany.Name = "txtCompany";
            txtCompany.Size = new Size(302, 27);
            txtCompany.TabIndex = 0;
            // 
            // txtHeadline
            // 
            txtHeadline.Location = new Point(154, 82);
            txtHeadline.Name = "txtHeadline";
            txtHeadline.Size = new Size(302, 27);
            txtHeadline.TabIndex = 1;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(154, 127);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(302, 27);
            txtPhone.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(154, 173);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(302, 27);
            txtEmail.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 40);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 4;
            label1.Text = "Компанія:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 85);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 5;
            label2.Text = "Заголовок:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 130);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 6;
            label3.Text = "Телефон:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 176);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 7;
            label4.Text = "E-mail:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 221);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 8;
            label5.Text = "Опис:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(154, 214);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(302, 124);
            txtDescription.TabIndex = 9;
            // 
            // cmbTemplates
            // 
            cmbTemplates.FormattingEnabled = true;
            cmbTemplates.Location = new Point(533, 40);
            cmbTemplates.Name = "cmbTemplates";
            cmbTemplates.Size = new Size(255, 28);
            cmbTemplates.TabIndex = 10;
            cmbTemplates.SelectedIndexChanged += cmbTemplates_SelectedIndexChanged;
            // 
            // picPreview
            // 
            picPreview.Location = new Point(533, 82);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(255, 195);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 11;
            picPreview.TabStop = false;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(533, 309);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(255, 29);
            btnGenerate.TabIndex = 12;
            btnGenerate.Text = "Згенерувати";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGenerate);
            Controls.Add(picPreview);
            Controls.Add(cmbTemplates);
            Controls.Add(txtDescription);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtHeadline);
            Controls.Add(txtCompany);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCompany;
        private TextBox txtHeadline;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtDescription;
        private ComboBox cmbTemplates;
        private PictureBox picPreview;
        private Button btnGenerate;
    }
}
