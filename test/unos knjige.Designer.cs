using System.Windows.Forms;

namespace test
{
    public partial class unos_knjige : Form
    { 
        public unos_knjige()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            string zapis txtNaslov.Text + "," + txtAutor.Text + "," + txtGodina.Text + "," + txtZanr.Text;
            Admin.SaveBook(zapis);
            MessageBox.Show("Knjiga je uspješno unesena.");
            txt.naslov="";
            txt.autor="";
            godina="";
            cbZanr="";
            brStr="";
            dostupnost.Checked=false;
        }
        private void button2_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
    

}