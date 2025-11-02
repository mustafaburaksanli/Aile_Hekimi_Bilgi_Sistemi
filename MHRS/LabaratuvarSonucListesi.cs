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
    public partial class LabaratuvarSonucListesi : BaseForm
    {
        public LabaratuvarSonucListesi()
        {
            InitializeComponent();
        }

        private void LabaratuvarSonucListesi_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new VeritabaniContext())
            {
                var labaratuvarListesi = (from l in context.LabaratuvarSonuc
                                          join h in context.Hasta on l.hastaID equals h.HastaID
                                          join p in context.Personel on l.personelID equals p.personelID
                                          select new
                                          {
                                              labaratuvarID = l.labaratuvarID,
                                              HastaAd = h.Ad,
                                              HastaSoyad = h.Soyad,
                                              testTip = l.testTip,
                                              sonuc = l.sonuc,
                                              PersonelAd = p.ad,
                                              PersonelSoyad = p.soyad,
                                              Tarih = l.tarih
                                          }).ToList();
                guna2DataGridView1.DataSource = labaratuvarListesi;
            }
        }
            catch(Exception ex)
            {
            MessageBox.Show(ex.Message);
            }
}

        private void btnGeri_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<LabaratuvarSonuclari>();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
            string ad = txtAd.Text.Trim();
            string soyad=txtSoyad.Text.Trim();
            using (var context = new VeritabaniContext())
            {
                var labAra = (from l in context.LabaratuvarSonuc
                                          join h in context.Hasta on l.hastaID equals h.HastaID
                                          join p in context.Personel on l.personelID equals p.personelID
                                          where h.Ad.Contains(ad) && h.Soyad.Contains(soyad)
                                          select new
                                          {
                                              labaratuvarID = l.labaratuvarID,
                                              HastaAd = h.Ad,
                                              HastaSoyad = h.Soyad,
                                              testTip = l.testTip,
                                              sonuc = l.sonuc,
                                              PersonelAd = p.ad,
                                              PersonelSoyad = p.soyad,
                                              Tarih = l.tarih
                                          }).ToList();
                guna2DataGridView1.DataSource = labAra;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
