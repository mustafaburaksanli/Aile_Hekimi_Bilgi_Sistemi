using MHRS.Model.FaturaBilgi;
using MHRS.Model.Giris;
using MHRS.Model.LabaratuvarSonuc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Guna.UI2.Native.WinApi;

namespace MHRS
{
    public partial class Fatura : BaseForm
    {
        string ad;
        string soyad;
        string kimlik;

        public Fatura()
        {
            InitializeComponent();
            txtKimlik.KeyPress += new KeyPressEventHandler(txtKimlik_KeyPress);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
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
                    var fatura = new FaturaBilgi
                    {
                        hastaID = hasta.HastaID,
                        personelID = Globals.personel,
                        faturaTarih = guna2DateTimePicker1.Value,
                        faturaTutar = Convert.ToDecimal(txtTutar.Text),
                        aciklama = txtAciklama.Text,
                        odemeDurum = txtOdemeDurum.Text
                    };
                    context.FaturaBilgi.Add(fatura);
                    context.SaveChanges();

                    MessageBox.Show("Sonuç başarıyla eklendi.");
                }
                else
                {
                    MessageBox.Show("Hasta bulunamadı!");
                }
            }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        private void btnFaturaList_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<FaturaListe>();
        }

        private void Fatura_Load(object sender, EventArgs e)
        {

        }

        private void txtOdemeDurum_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtKimlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
