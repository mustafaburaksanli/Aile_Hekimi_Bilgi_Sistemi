using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MHRS
{
    public partial class GoruntuListe : BaseForm
    {
        public GoruntuListe()
        {
            InitializeComponent();
        }

        private void GoruntuListe_Load(object sender, EventArgs e)
        {
            try
            {
            using (var context = new VeritabaniContext())
            {
                var goruntuListesi = (from g in context.GoruntulemeSonuc
                                      join t in context.goruntulemeTur on g.goruntuTur equals t.goruntuTurID
                                      join h in context.Hasta on g.hastaID equals h.HastaID
                                      join p in context.Personel on g.personelID equals p.personelID
                                      select new
                                      {
                                          goruntuID = g.goruntuID,
                                          HastaAd = h.Ad,
                                          HastaSoyad = h.Soyad,
                                          Dosya = g.goruntuDosya,
                                          goruntuTur = t.goruntuTur,
                                          PersonelAd = p.ad,
                                          PersonelSoyad = p.soyad,
                                          Tarih = g.goruntuTarih
                                      }).ToList();

                guna2DataGridView1.DataSource = goruntuListesi;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<Goruntuleme>();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
          string ad = txtHastaAd.Text.Trim();
            string soyad = txtHastaSoyad.Text.Trim();
            using (var context = new VeritabaniContext())
            {
                var goruntuAra = (from g in context.GoruntulemeSonuc
                                  join t in context.goruntulemeTur on g.goruntuTur equals t.goruntuTurID
                                  join h in context.Hasta on g.hastaID equals h.HastaID
                                  join p in context.Personel on g.personelID equals p.personelID
                                  where h.Ad.Contains(ad) && h.Soyad.Contains(soyad)
                                  select new
                                  {
                                      goruntuID = g.goruntuID,
                                      HastaAd = h.Ad,
                                      HastaSoyad = h.Soyad,
                                      Dosya = g.goruntuDosya,
                                      goruntuTur = t.goruntuTur,
                                      PersonelAd = p.ad,
                                      PersonelSoyad = p.soyad,
                                      Tarih = g.goruntuTarih
                                  }).ToList();

                guna2DataGridView1.DataSource = goruntuAra;
            }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
  
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int dosyaSutunIndex = guna2DataGridView1.Columns["Dosya"].Index;
            if (e.RowIndex >= 0)
            {
                var cellValue = guna2DataGridView1.Rows[e.RowIndex].Cells[dosyaSutunIndex].Value;
                if (cellValue != null)
                {
                    string filePath = cellValue.ToString();
                    if (File.Exists(filePath))
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Dosya açılamadı: " + ex.Message);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Geçerli bir dosya yolu değil.");
                    }
                }
            }
        }
    }
}
    

