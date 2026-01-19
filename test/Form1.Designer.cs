using System;
using System.Windows.Forms;

namespace test
{
    partial class Form1:Form
    {
        public Form1()
        {
            InitializeComponent();  
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bibliotečni_informacijski_sustav bibliotečniForm = new bibliotečni_informacijski_sustav();
            bibliotečniForm.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            unos_knjige unosKnjigeForm = new unos_knjige();
            unosKnjigeForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
            {
            bibliotečni_informacijski_sustav bibliotečniForm = new bibliotečni_informacijski_sustav();
            bibliotečniForm.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            statistika_žanrova knjigaForm = new statistika_žanrova();
            knjigaForm.Show();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}