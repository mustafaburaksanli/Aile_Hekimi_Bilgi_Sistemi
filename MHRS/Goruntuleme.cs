using MHRS.Model.Giris;
using MHRS.Model.GoruntulemeSonuc;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static MHRS.HastaEkle;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MHRS
{
    public partial class Goruntuleme : BaseForm
    {
        int secilenGoruntuTur;
        string ad;
        string soyad;
        string kimlik;
        public Goruntuleme()
        {
            InitializeComponent();
            goruntulemeTur();
            txtKimlik.KeyPress += new KeyPressEventHandler(txtKimlik_KeyPress);
            txtDosya.Enabled = false;

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTur.SelectedIndex != -1)
            {
                secilenGoruntuTur = (cmbTur.SelectedItem as ListItem)?.Value ?? -1;
            }
        }
        private void goruntulemeTur()
        {
            try
            {
                using (var context = new VeritabaniContext())
            {
                var cinsiyet = context.goruntulemeTur.ToList();
                cmbTur.Items.Clear();
                foreach (var c in cinsiyet)
                {
                    cmbTur.Items.Add(new ListItem(c.goruntuTur, c.goruntuTurID));
                }
            }
          }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            }
        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {

        }

        private void btnHasta_Click(object sender, EventArgs e)
        {
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtKimlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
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
                    var goruntuleme = new GoruntulemeSonuc
                    {
                        hastaID = hasta.HastaID,
                        personelID = Globals.personel,
                        goruntuDosya = txtDosya.Text,
                        goruntuTarih = guna2DateTimePicker1.Value,
                        goruntuTur = secilenGoruntuTur
                    };
                    context.GoruntulemeSonuc.Add(goruntuleme);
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




        private void btnDosya_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dosyaSec = new OpenFileDialog())
                {
                    dosyaSec.InitialDirectory = "C:\\";
                    dosyaSec.Filter = "DICOM Dosyaları (*.dcm)|*.dcm|NIfTI Dosyaları (*.nii, *.nii.gz)|*.nii;*.nii.gz|MRI Dosyaları (*.mri)|*.mri|CT Dosyaları (*.ct, *.ct.gz)|*.ct;*.ct.gz|PNG Dosyaları (*.png)|*.png|JPEG Dosyaları (*.jpg, *.jpeg)|*.jpg;*.jpeg|Tüm Dosyalar (*.*)|*.*";
                    dosyaSec.FilterIndex = 1;
                    dosyaSec.RestoreDirectory = true;

                    if (dosyaSec.ShowDialog() == DialogResult.OK)
                    {

                        string dosyaYolu = dosyaSec.FileName;
                        txtDosya.Text = dosyaYolu;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Goruntuleme_Load(object sender, EventArgs e)
        {

        }

        private void btnListe_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<GoruntuListe>();
        }

        private void txtDosya_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
