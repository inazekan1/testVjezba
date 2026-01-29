namespace TestVjezba
{
    partial class Form3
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
            comboBox1 = new ComboBox();
            btnPretrazi = new Button();
            btnOsvjezi = new Button();
            btnZatvori = new Button();
            lstKnjige = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 36);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Naslov ili autor:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(123, 33);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 1;
            // 
            // btnPretrazi
            // 
            btnPretrazi.Location = new Point(268, 33);
            btnPretrazi.Name = "btnPretrazi";
            btnPretrazi.Size = new Size(75, 23);
            btnPretrazi.TabIndex = 2;
            btnPretrazi.Text = "pretraži";
            btnPretrazi.UseVisualStyleBackColor = true;
            // 
            // btnOsvjezi
            // 
            btnOsvjezi.Location = new Point(364, 32);
            btnOsvjezi.Name = "btnOsvjezi";
            btnOsvjezi.Size = new Size(75, 23);
            btnOsvjezi.TabIndex = 3;
            btnOsvjezi.Text = "osvježi";
            btnOsvjezi.UseVisualStyleBackColor = true;
            // 
            // btnZatvori
            // 
            btnZatvori.Location = new Point(28, 141);
            btnZatvori.Name = "btnZatvori";
            btnZatvori.Size = new Size(75, 23);
            btnZatvori.TabIndex = 4;
            btnZatvori.Text = "zatvori";
            btnZatvori.UseVisualStyleBackColor = true;
            // 
            // lstKnjige
            // 
            lstKnjige.FormattingEnabled = true;
            lstKnjige.ItemHeight = 15;
            lstKnjige.Location = new Point(28, 62);
            lstKnjige.Name = "lstKnjige";
            lstKnjige.Size = new Size(411, 64);
            lstKnjige.TabIndex = 5;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstKnjige);
            Controls.Add(btnZatvori);
            Controls.Add(btnOsvjezi);
            Controls.Add(btnPretrazi);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Pregled knjiga";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBox1;
        private Button btnPretrazi;
        private Button btnOsvjezi;
        private Button btnZatvori;
        private ListBox lstKnjige;
    }
}