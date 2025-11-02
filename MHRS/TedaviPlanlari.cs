using MHRS.Model.Giris;
using MHRS.Model.TedaviPlan;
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
    public partial class TedaviPlanlari : BaseForm
    {
        string ad;
        string soyad;
        string kimlik;
        public TedaviPlanlari()
        {
            InitializeComponent();
            txtKimlik.KeyPress += new KeyPressEventHandler(txtKimlik_KeyPress);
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
                    var tPlan = new TedaviPlan
                    {
                        hastaID = hasta.HastaID,
                        personelID = Globals.personel,
                        baslangicTarih = guna2DateTimePicker1.Value,
                        bitisTarih = guna2DateTimePicker2.Value,
                        tani = txtTani.Text,
                        semptom = txtSemptom.Text,
                        fizikMuayeneBulgu = txtFizik.Text,
                        labaratuvarTest = txtLabaratuvar.Text,
                        tedaviPlan = txtTedavi.Text,
                        ilacDoz = txtİlac.Text
                    };

                    context.TedaviPlan.Add(tPlan);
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

        private void TedaviPlanlari_Load(object sender, EventArgs e)
        {

        }

        private void btnTedaviListe_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<TedaviListe>();

        }
        private void txtKimlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
