using MHRS.Model.Giris;
using MHRS.Model.LabaratuvarSonuc;
using MHRS.Model.GoruntulemeSonuc;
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
    public partial class LabaratuvarSonuclari : BaseForm
    {
        string ad;
        string soyad;
        string kimlik;
        public LabaratuvarSonuclari()
        {
            InitializeComponent();
            txtKimlik.KeyPress += new KeyPressEventHandler(txtKimlik_KeyPress);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            ad = txtAd.Text;
            soyad = txtSoyad.Text;
            kimlik = txtKimlik.Text;

            using (var context = new VeritabaniContext())
            {
                var hasta = context.Hasta.FirstOrDefault(h => h.Ad == ad && h.Soyad == soyad && h.Kimlik == kimlik);

                if (hasta != null)
                {
                    var labaratuvar = new LabaratuvarSonuc
                    {
                        hastaID = hasta.HastaID,
                        personelID = Globals.personel,
                        testTip = txtTest.Text,
                        sonuc = txtSonuc.Text,
                        tarih = guna2DateTimePicker1.Value
                    };
                    context.LabaratuvarSonuc.Add(labaratuvar);
                    context.SaveChanges();

                    MessageBox.Show("Sonuç başarıyla eklendi.");
                }
                else
                {
                    MessageBox.Show("Hasta bulunamadı!");
                }
            }
        }

        private void LabaratuvarSonuclari_Load(object sender, EventArgs e)
        {

        }

        private void btnLabsonuc_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<LabaratuvarSonucListesi>();
        }
        private void txtKimlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
