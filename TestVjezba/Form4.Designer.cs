namespace TestVjezba
{
    partial class Form4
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
            btnBrKnjiga = new Button();
            btnZatvori = new Button();
            lstStats = new ListBox();
            SuspendLayout();
            // 
            // btnBrKnjiga
            // 
            btnBrKnjiga.Location = new Point(12, 27);
            btnBrKnjiga.Name = "btnBrKnjiga";
            btnBrKnjiga.Size = new Size(192, 23);
            btnBrKnjiga.TabIndex = 0;
            btnBrKnjiga.Text = "Broj knjiga po žanrovima";
            btnBrKnjiga.UseVisualStyleBackColor = true;
            // 
            // btnZatvori
            // 
            btnZatvori.Location = new Point(12, 156);
            btnZatvori.Name = "btnZatvori";
            btnZatvori.Size = new Size(75, 23);
            btnZatvori.TabIndex = 1;
            btnZatvori.Text = "zatvori";
            btnZatvori.UseVisualStyleBackColor = true;
            // 
            // lstStats
            // 
            lstStats.FormattingEnabled = true;
            lstStats.ItemHeight = 15;
            lstStats.Location = new Point(12, 56);
            lstStats.Name = "lstStats";
            lstStats.Size = new Size(192, 94);
            lstStats.TabIndex = 2;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstStats);
            Controls.Add(btnZatvori);
            Controls.Add(btnBrKnjiga);
            Name = "Form4";
            Text = "Statistika žanrova";
            ResumeLayout(false);
        }

        #endregion

        private Button btnBrKnjiga;
        private Button btnZatvori;
        private ListBox lstStats;
    }
}