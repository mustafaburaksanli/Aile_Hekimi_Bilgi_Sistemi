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
    public partial class Randevular : BaseForm
    {
        public Randevular()
        {
            InitializeComponent();
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Randevular_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new VeritabaniContext())
            {
                var randevuListesi = (from r in context.Randevu
                                      join h in context.Hasta on r.hastaID equals h.HastaID
                                      join p in context.Personel on r.personelID equals p.personelID
                                      select new
                                      {
                                          RandevuID = r.randevuID,
                                          HastaAd = h.Ad,         // Hasta adının gösterilmesi
                                          HastaSoyad = h.Soyad,   // Hasta soyadının gösterilmesi
                                          PersonelAd = p.ad,      // Personel adının gösterilmesi
                                          PersonelSoyad = p.soyad,// Personel soyadının gösterilmesi
                                          Tarih = r.tarih
                                      }).ToList();

                guna2DataGridView1.DataSource = randevuListesi;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<RandevuEkle>();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = txtAd.Text.Trim();
            string soyad=txtSoyad.Text.Trim();
            using (var context = new VeritabaniContext())
            {
                var randevuListesi = (from r in context.Randevu
                                      join h in context.Hasta on r.hastaID equals h.HastaID
                                      join p in context.Personel on r.personelID equals p.personelID
                                      where h.Ad.Contains(ad) && h.Soyad.Contains(soyad)
                                      select new
                                      {
                                          RandevuID = r.randevuID,
                                          HastaAd = h.Ad,         // Hasta adının gösterilmesi
                                          HastaSoyad = h.Soyad,   // Hasta soyadının gösterilmesi
                                          PersonelAd = p.ad,      // Personel adının gösterilmesi
                                          PersonelSoyad = p.soyad,// Personel soyadının gösterilmesi
                                          Tarih = r.tarih
                                      }).ToList();

                guna2DataGridView1.DataSource = randevuListesi;
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

