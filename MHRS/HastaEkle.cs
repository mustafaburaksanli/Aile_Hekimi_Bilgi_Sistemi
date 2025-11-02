using MHRS.Model.Giris;
using MHRS.Model.Hasta;
using MHRS.Model.Il;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MHRS
{
    public partial class HastaEkle : BaseForm
    {
        int secilenIlID;
        int secilenİlceID;
        int secilenKanGrubuID;
        int secilenCinsiyetID;

        public HastaEkle()
        {
            InitializeComponent();
            KanGrubuComboBox();
            Il();
            CinsiyetListele();
            txtKimlik.KeyPress += new KeyPressEventHandler(txtKimlik_KeyPress);
        }
        private void KanGrubuComboBox()
        {
            using (var context = new VeritabaniContext())
            {
                var kanGruplari = context.kanGrubu.ToList();

                foreach (var kanGrubu in kanGruplari)
                {
                    cmbKan.Items.Add(new ListItem(kanGrubu.kanGrubuAdi, kanGrubu.kanGrubuID));

                }
            }
        }
        public class ListItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public ListItem(string text, int value)
            {
                Text = text;
                Value = value;
            }
            public override string ToString()
            {
                return Text;
            }
        }
        private void Il()
        {
            using (var context = new VeritabaniContext())
            {
                var Iller = context.Il.ToList();

                foreach (var Il in Iller)
                {
                    cmbİl.Items.Add(new ListItem(Il.ad, Il.ilID));

                }
            }
        }
        private void IlceleriListele(int ilID)
        {
            using (var context = new VeritabaniContext())
            {
                var ilceler = context.Ilce
                                    .Where(ilce => ilce.ilID == ilID)
                                    .ToList();

                cmbİlce.Items.Clear(); // Önceki ilçe listesini temizle

                foreach (var ilce in ilceler)
                {
                    cmbİlce.Items.Add(new ListItem(ilce.ad, ilce.ilceID));
                }
            }
        }
        private void CinsiyetListele()
        {
            using (var context = new VeritabaniContext())
            {
                var cinsiyet = context.Cinsiyet.ToList();

                cmbİlce.Items.Clear(); // Önceki ilçe listesini temizle

                foreach (var c in cinsiyet)
                {
                    cmbCinsiyet.Items.Add(new ListItem(c.ad, c.cinsiyetId));
                }
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void HastaEkle_Load(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new VeritabaniContext())
                {
                    var yeniHasta = new Hasta
                    {
                        Ad = txtAd.Text,
                        Soyad = txtSoyad.Text,
                        Cinsiyet = secilenCinsiyetID,
                        DogumTarihi = guna2DateTimePicker1.Value,
                        DogumYeri = secilenİlceID,
                        Kimlik = txtKimlik.Text,
                        Telefon = txtTelefon.Text,
                        Adres = txtAdres.Text,
                        KanGrubu = secilenKanGrubuID,
                        Alerjiler = txtAlerji.Text,
                        KronikHastaliklar = txtKronik.Text,
                        AcilDurumBilgisi = txtAcil.Text,
                        KayitTarihi = DateTime.Now,
                        personelID = Globals.personel
                    };
                    context.Hasta.Add(yeniHasta);
                    context.SaveChanges();
                    MessageBox.Show("Hasta başarıyla eklendi.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void cmbİl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbİl.SelectedIndex != -1)
            {
                secilenIlID = (cmbİl.SelectedItem as ListItem)?.Value ?? -1;
                IlceleriListele(secilenIlID);
            }
        }

        private void cmbİlce_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbİlce.SelectedIndex != -1)
            {
                secilenİlceID = (cmbİlce.SelectedItem as ListItem)?.Value ?? -1;

            }
        }

        private void cmbKan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKan.SelectedIndex != -1)
            {
                secilenKanGrubuID = (cmbKan.SelectedItem as ListItem)?.Value ?? -1;
            }
        }

        private void cmbCinsiyet_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCinsiyet.SelectedIndex != -1)
            {
                secilenCinsiyetID = (cmbCinsiyet.SelectedItem as ListItem)?.Value ?? -1;
            }
        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtKimlik_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtKimlik_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}

