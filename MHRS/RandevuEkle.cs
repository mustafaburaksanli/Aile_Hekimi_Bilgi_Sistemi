using MHRS.Model.Giris;
using MHRS.Model.Hasta;
using MHRS.Model.Randevu;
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
    public partial class RandevuEkle : BaseForm
    {
        string ad;
        string soyad;
        string kimlik;

        public RandevuEkle()
        {
            InitializeComponent();
            txtKimlik.KeyPress += new KeyPressEventHandler(txtKimlik_KeyPress);

        }

        private void RandevuEkle_Load(object sender, EventArgs e)
        {
          
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
            ad = txtAd.Text;
            soyad = txtSoyad.Text;
            kimlik = txtKimlik.Text;

            using (var context = new VeritabaniContext())
            {
                var hasta = context.Hasta.FirstOrDefault(h => h.Ad == ad && h.Soyad == soyad && h.Kimlik == kimlik);

                if (hasta != null)
                {
                    var randevuEkle = new Randevu
                    {
                        hastaID = hasta.HastaID,
                        personelID = Globals.personel,
                        tarih = guna2DateTimePicker1.Value
                    };
                    context.Randevu.Add(randevuEkle);
                    context.SaveChanges();

                    MessageBox.Show("Sonuç başarıyla eklendi.");
                }
                else
                {
                    MessageBox.Show("Hasta bulunamadı!");
                }
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void txtKimlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
