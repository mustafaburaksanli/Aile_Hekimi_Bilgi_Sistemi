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
    public partial class ReceteListe : BaseForm
    {
        public ReceteListe()
        {
            InitializeComponent();
        }

        private void ReceteListe_Load(object sender, EventArgs e)
        {
            try 
            { 
            using (var context = new VeritabaniContext())
            {
                var receteListe = (from r in context.Recete
                                   join h in context.Hasta on r.hastaID equals h.HastaID
                                   join p in context.Personel on r.personelID equals p.personelID
                                   select new
                                   {
                                       receteID = r.receteID,
                                       HastaAd = h.Ad,
                                       HastaSoyad = h.Soyad,
                                       ilacAd = r.ilacAd,
                                       ilacDoz = r.dozaj,
                                       Tarih = r.tarih,
                                       PersonelAd = p.ad,
                                       PersonelSoyad = p.soyad
                                   }).ToList();
                guna2DataGridView1.DataSource = receteListe;
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnGeri_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<Recete>();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                string ad=txtHastaAd.Text.Trim();
            string soyad=txtHastaSoyad.Text.Trim();
            using (var context = new VeritabaniContext())
            {
                var receteListe = (from r in context.Recete
                                   join h in context.Hasta on r.hastaID equals h.HastaID
                                   join p in context.Personel on r.personelID equals p.personelID
                                   where h.Ad.Contains(ad) && h.Soyad.Contains(soyad)
                                   select new
                                   {
                                       receteID = r.receteID,
                                       HastaAd = h.Ad,
                                       HastaSoyad = h.Soyad,
                                       ilacAd = r.ilacAd,
                                       ilacDoz = r.dozaj,
                                       Tarih = r.tarih,
                                       PersonelAd = p.ad,
                                       PersonelSoyad = p.soyad
                                   }).ToList();
                guna2DataGridView1.DataSource = receteListe;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
