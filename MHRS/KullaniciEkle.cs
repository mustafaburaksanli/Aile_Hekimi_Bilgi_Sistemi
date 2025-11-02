using MHRS.Model.Giris;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MHRS
{
    public partial class KullaniciEkle : BaseForm
    {
        public KullaniciEkle()
        {
            InitializeComponent();
            txtKimlik.KeyPress += new KeyPressEventHandler(txtKimlik_KeyPress);
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            try
            {
                string kimlik = txtKimlik.Text;
            int personelID;
            GirisManager girisManager = new GirisManager();
            using (var context = new VeritabaniContext())
            {
                var personel = context.Personel.FirstOrDefault(p => p.kimlik == kimlik);
                if (personel != null)
                {
                    personelID = personel.personelID; // Personel ID'sini al
                }
                else
                {
                    MessageBox.Show("Personel bulunamadı!");
                    return; // Personel bulunamadıysa devam etmeyin
                }
            }
            girisManager.YeniKullaniciEkle(txtAd.Text, txtSifre.Text, personelID);
        }
            catch(Exception ex)
            {
            MessageBox.Show(ex.Message);
            }
}
        private void txtKimlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void KullaniciEkle_Load(object sender, EventArgs e)
        {

        }
    }
}
