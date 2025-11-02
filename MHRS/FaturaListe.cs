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
    public partial class FaturaListe : BaseForm
    {

        public FaturaListe()
        {
            InitializeComponent();


        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<Fatura>();

        }

        private void FaturaListe_Load(object sender, EventArgs e)
        {
            try
            {
      using (var context = new VeritabaniContext())
            {
                var faturaListe = (from f in context.FaturaBilgi
                                   join h in context.Hasta on f.hastaID equals h.HastaID
                                   join p in context.Personel on f.personelID equals p.personelID
                                   select new
                                   {
                                       faturaID = f.faturaID,
                                       HastaAd = h.Ad,
                                       HastaSoyad = h.Soyad,
                                       faturaTutar = f.faturaTutar,
                                       odemeDurum = f.odemeDurum,
                                       faturaAciklama = f.aciklama,
                                       PersonelAd = p.ad,
                                       PersonelSoyad = p.soyad,
                                       Tarih = f.faturaTarih
                                   }).ToList();
                guna2DataGridView1.DataSource = faturaListe;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
      
           
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
            string ad = txtHastaAd.Text.Trim();
            string soyad = txtHastaSoyad.Text.Trim();

            using (var context = new VeritabaniContext())
            {
                var faturaAra = (from h in context.Hasta
                                 join f in context.FaturaBilgi on h.HastaID equals f.hastaID
                                 join p in context.Personel on f.personelID equals p.personelID
                                 where h.Ad.Contains(ad) && h.Soyad.Contains(soyad)
                                 select new
                                 {
                                     faturaID = f.faturaID,
                                     HastaAd = h.Ad,
                                     HastaSoyad = h.Soyad ,
                                     faturaTutar = f.faturaTutar,
                                     odemeDurum = f.odemeDurum,
                                     faturaAciklama = f.aciklama,
                                     PersonelAd = p.ad,
                                     PersonelSoyad = p.soyad,
                                     Tarih = f.faturaTarih
                                 }).ToList();

                guna2DataGridView1.DataSource = faturaAra;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

