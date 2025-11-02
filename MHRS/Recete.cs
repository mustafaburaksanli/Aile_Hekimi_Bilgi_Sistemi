using MHRS.Model.FaturaBilgi;
using MHRS.Model.Giris;
using MHRS.Model.Recete;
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
    public partial class Recete : BaseForm
    {
        string ad;
        string soyad;
        string kimlik;
        public Recete()
        {
            InitializeComponent();
            txtKimlik.KeyPress += new KeyPressEventHandler(txtKimlik_KeyPress);

        }

        private void Recete_Load(object sender, EventArgs e)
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
                    var recete = new HastaRecete
                    {
                        hastaID = hasta.HastaID,
                        personelID = Globals.personel,
                        tarih = guna2DateTimePicker1.Value,
                        ilacAd = txtİlacAd.Text,
                        dozaj = txtDoz.Text
                    };
                    context.Recete.Add(recete);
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

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<ReceteListe>();
        }
        private void txtKimlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
