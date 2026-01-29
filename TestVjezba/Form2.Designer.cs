namespace TestVjezba
{
    partial class Form2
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
            groupBox1 = new GroupBox();
            txtNaslov = new TextBox();
            txtAutor = new TextBox();
            dtpGodina = new DateTimePicker();
            cbZanr = new ComboBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            nupBrojStr = new NumericUpDown();
            cbDostupnost = new CheckBox();
            label2 = new Label();
            btnSpremi = new Button();
            btnOdustani = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nupBrojStr).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cbZanr);
            groupBox1.Controls.Add(txtNaslov);
            groupBox1.Controls.Add(dtpGodina);
            groupBox1.Controls.Add(txtAutor);
            groupBox1.Location = new Point(39, 43);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(291, 191);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Podatci o knjizi";
            // 
            // txtNaslov
            // 
            txtNaslov.Location = new Point(6, 22);
            txtNaslov.Name = "txtNaslov";
            txtNaslov.Size = new Size(100, 23);
            txtNaslov.TabIndex = 1;
            txtNaslov.Text = "Naslov:";
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(6, 51);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(100, 23);
            txtAutor.TabIndex = 2;
            txtAutor.Text = "Autor:";
            // 
            // dtpGodina
            // 
            dtpGodina.Location = new Point(6, 115);
            dtpGodina.Name = "dtpGodina";
            dtpGodina.Size = new Size(200, 23);
            dtpGodina.TabIndex = 3;
            // 
            // cbZanr
            // 
            cbZanr.FormattingEnabled = true;
            cbZanr.Items.AddRange(new object[] { "Roman", "komedija", "tragedija", "bajka", "basna", "biografija", "autobiografija" });
            cbZanr.Location = new Point(6, 144);
            cbZanr.Name = "cbZanr";
            cbZanr.Size = new Size(121, 23);
            cbZanr.TabIndex = 4;
            cbZanr.Text = "Žanr";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 97);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 1;
            label1.Text = "Godina izdavanja:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(cbDostupnost);
            groupBox2.Controls.Add(nupBrojStr);
            groupBox2.Location = new Point(359, 43);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(180, 126);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dodatni podatci";
            // 
            // nupBrojStr
            // 
            nupBrojStr.Location = new Point(6, 51);
            nupBrojStr.Name = "nupBrojStr";
            nupBrojStr.Size = new Size(120, 23);
            nupBrojStr.TabIndex = 2;
            // 
            // cbDostupnost
            // 
            cbDostupnost.AutoSize = true;
            cbDostupnost.Location = new Point(6, 93);
            cbDostupnost.Name = "cbDostupnost";
            cbDostupnost.Size = new Size(141, 19);
            cbDostupnost.TabIndex = 3;
            cbDostupnost.Text = "Dostupna za posudbu";
            cbDostupnost.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 30);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 4;
            label2.Text = "Broj stranica:";
            // 
            // btnSpremi
            // 
            btnSpremi.Location = new Point(359, 187);
            btnSpremi.Name = "btnSpremi";
            btnSpremi.Size = new Size(75, 23);
            btnSpremi.TabIndex = 2;
            btnSpremi.Text = "spremi";
            btnSpremi.UseVisualStyleBackColor = true;
            // 
            // btnOdustani
            // 
            btnOdustani.Location = new Point(464, 186);
            btnOdustani.Name = "btnOdustani";
            btnOdustani.Size = new Size(75, 23);
            btnOdustani.TabIndex = 3;
            btnOdustani.Text = "odustani";
            btnOdustani.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOdustani);
            Controls.Add(btnSpremi);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form2";
            Text = "unos knjige";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nupBrojStr).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private ComboBox cbZanr;
        private TextBox txtNaslov;
        private DateTimePicker dtpGodina;
        private TextBox txtAutor;
        private GroupBox groupBox2;
        private Label label2;
        private CheckBox cbDostupnost;
        private NumericUpDown nupBrojStr;
        private Button btnSpremi;
        private Button btnOdustani;
    }
}