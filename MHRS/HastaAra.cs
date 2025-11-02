using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; 

namespace MHRS
{
    public partial class HastaAra : BaseForm
    {
        public HastaAra()
        {
            InitializeComponent();
        }

        private void HastaAnaSayfa_Load(object sender, EventArgs e)
        {
            try
            {
            using (var context = new VeritabaniContext())
            {
                var hastaListe = (from h in context.Hasta
                                      join ic in context.Ilce on h.DogumYeri equals ic.ilceID
                                      join i in context.Il on ic.ilID equals i.ilID
                                      join c in context.Cinsiyet on h.Cinsiyet equals c.cinsiyetId
                                      join k in context.kanGrubu on h.KanGrubu equals k.kanGrubuID
                                      select new
                                      {
                                          hastaID = h.HastaID,
                                          Ad = h.Ad,
                                          Soyad = h.Soyad,
                                          Cinsiyet = c.ad,
                                          Il = i.ad,
                                          Ilce = ic.ad,
                                          DogumTarih = h.DogumTarihi,
                                          KanGrup = k.kanGrubuAdi,
                                          KimlikNo = h.Kimlik,
                                          TelefonNo = h.Telefon,
                                          Adres = h.Adres,
                                          Alerji = h.Alerjiler,
                                          KronikHastalik = h.KronikHastaliklar,
                                          AcilDurum = h.AcilDurumBilgisi,
                                          KayıtTarih = h.KayitTarihi

                                      }).ToList();
                guna2DataGridView1.DataSource = hastaListe;
            }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void hastaBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
            string ad = txtHastaAd.Text.Trim();
            string soyad = txtHastaSoyad.Text.Trim();

            using (var context = new VeritabaniContext())
            {
                var hastaAra = (from h in context.Hasta
                                      join ic in context.Ilce on h.DogumYeri equals ic.ilceID
                                      join i in context.Il on ic.ilID equals i.ilID
                                      join c in context.Cinsiyet on h.Cinsiyet equals c.cinsiyetId
                                      join k in context.kanGrubu on h.KanGrubu equals k.kanGrubuID
                                      where h.Ad.Contains(ad) && h.Soyad.Contains(soyad)
                                      select new
                                      {
                                          HastaID = h.HastaID,
                                          Ad = h.Ad,
                                          Soyad = h.Soyad,
                                          Cinsiyet = c.ad,
                                          Il = i.ad,
                                          Ilce = ic.ad,
                                          DogumTarih = h.DogumTarihi,
                                          KanGrup = k.kanGrubuAdi,
                                          KimlikNo = h.Kimlik,
                                          TelefonNo = h.Telefon,
                                          Adres = h.Adres,
                                          Alerji = h.Alerjiler,
                                          KronikHastalik = h.KronikHastaliklar,
                                          AcilDurum = h.AcilDurumBilgisi,
                                          KayitTarih = h.KayitTarihi
                                      }).ToList();

                guna2DataGridView1.DataSource = hastaAra;
            }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }  

        }
    }


}

