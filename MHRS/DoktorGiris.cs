using MHRS.Model.Giris;

namespace MHRS
{
    public partial class DoktorGiris : Form
    {

        public DoktorGiris()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            try 
            {
            string kullaniciAd = txtKullaniciAd.Text;
            string sifre = txtSifre.Text;
            GirisManager girisManager = new GirisManager();
            bool girisBasarili = girisManager.GirisKontrolEt(kullaniciAd, sifre);

            if (girisBasarili)
            {
                MessageBox.Show("Giriþ Baþarýlý");
                AnaSayfa anaSayfa = new AnaSayfa();
                this.Hide();
                anaSayfa.Show();
            }
            else
            {
                MessageBox.Show("Kullanýcý adý veya þifre hatalý!");
            }
        }
            catch(Exception ex)
            {
            MessageBox.Show(ex.Message);
            }
        }
        private void lnkSifremiUnuttum_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}

