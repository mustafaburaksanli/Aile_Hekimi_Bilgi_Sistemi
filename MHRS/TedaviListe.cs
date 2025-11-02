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
    public partial class TedaviListe : BaseForm
    {
        public TedaviListe()
        {
            InitializeComponent();
        }

        private void TedaviListe_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new VeritabaniContext())
            {
                var tedaviListe = (from t in context.TedaviPlan
                                   join h in context.Hasta on t.hastaID equals h.HastaID
                                   join p in context.Personel on t.personelID equals p.personelID
                                   select new
                                   {
                                       tedaviID = t.TedaviID,
                                       HastaAd = h.Ad,
                                       HastaSoyad = h.Soyad,
                                       Semptom = t.semptom,
                                       Tani = t.tani,
                                       TedaviPlan = t.tedaviPlan,
                                       İlac_Doz = t.ilacDoz,
                                       Baslangic = t.baslangicTarih,
                                       Bitis = t.bitisTarih,
                                       PersonelAd = p.ad,
                                       PersonelSoyad = p.soyad
                                   }).ToList();
                guna2DataGridView1.DataSource = tedaviListe;
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<TedaviPlanlari>();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                string ad =txtHastaAd.Text.Trim();
            string soyad = txtHastaSoyad.Text.Trim();
            using (var context = new VeritabaniContext())
            {
                var tedaviAra = (from t in context.TedaviPlan
                                   join h in context.Hasta on t.hastaID equals h.HastaID
                                   join p in context.Personel on t.personelID equals p.personelID
                                   where h.Ad.Contains(ad) && h.Soyad.Contains(soyad)
                                   select new
                                   {
                                       tedaviID = t.TedaviID,
                                       HastaAd = h.Ad,
                                       HastaSoyad = h.Soyad,
                                       Semptom = t.semptom,
                                       Tani = t.tani,
                                       TedaviPlan = t.tedaviPlan,
                                       İlac_Doz = t.ilacDoz,
                                       Baslangic = t.baslangicTarih,
                                       Bitis = t.bitisTarih,
                                       PersonelAd = p.ad,
                                       PersonelSoyad = p.soyad
                                   }).ToList();
                guna2DataGridView1.DataSource = tedaviAra;
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
