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
    public partial class Personel : BaseForm
    {
        public Personel()
        {
            InitializeComponent();
        }

        private void Personel_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new VeritabaniContext())
            {
                var personelListe = (from p in context.Personel
                                     join ic in context.Ilce on p.dogumYeri equals ic.ilceID
                                     join i in context.Il on ic.ilID equals i.ilID
                                     join c in context.Cinsiyet on p.cinsiyet equals c.cinsiyetId
                                     join u in context.Unvan on p.unvan equals u.unvanID
                                     select new
                                     {
                                         PersonelID = p.personelID,
                                         PersonelAd = p.ad,
                                         PersonelSoyad = p.soyad,
                                         Il = i.ad,
                                         İlce = ic.ad,
                                         Cinsiyet = c.ad,
                                         Kimlik = p.kimlik,
                                         DogumTarih = p.dogumTarih,
                                         ePosta = p.ePosta,
                                         telefon = p.telefon,
                                         Unvan = u.unvanAd

                                     }).ToList();

                guna2DataGridView1.DataSource = personelListe;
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
                string ad=txtAd.Text.Trim();
            string soyad=txtSoyad.Text.Trim();
            using (var context = new VeritabaniContext())
            {
                var personelAra = (from p in context.Personel
                                     join ic in context.Ilce on p.dogumYeri equals ic.ilceID
                                     join i in context.Il on ic.ilID equals i.ilID
                                     join c in context.Cinsiyet on p.cinsiyet equals c.cinsiyetId
                                     join u in context.Unvan on p.unvan equals u.unvanID
                                     where p.ad.Contains(ad) && p.soyad.Contains(soyad)
                                     select new
                                     {
                                         PersonelID = p.personelID,
                                         PersonelAd = p.ad,
                                         PersonelSoyad = p.soyad,
                                         Il = i.ad,
                                         İlce = ic.ad,
                                         Cinsiyet = c.ad,
                                         Kimlik = p.kimlik,
                                         DogumTarih = p.dogumTarih,
                                         ePosta = p.ePosta,
                                         telefon = p.telefon,
                                         Unvan = u.unvanAd

                                     }).ToList();

                guna2DataGridView1.DataSource = personelAra;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
