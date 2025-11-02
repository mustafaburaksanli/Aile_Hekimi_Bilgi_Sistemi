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
    public partial class İlacStok : BaseForm
    {
        public İlacStok()
        {
            InitializeComponent();
        }

        private void İlacStok_Load(object sender, EventArgs e)
        {
            try
            {
                using (var context = new VeritabaniContext())
            {
                var ilac = (from i in context.İlac
                            join p in context.Personel on i.personelID equals p.personelID
                            select new
                            {
                                ilacID = i.ilacID,
                                ilacAd = i.ilacAd,
                                tarih = i.tarih,
                                personelAd = p.ad,
                                personelSoyad = p.soyad
                            }).ToList();

                guna2DataGridView1.DataSource = ilac;
            }
        }
            catch(Exception ex)
            {
            MessageBox.Show(ex.Message);
            }
}

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<İlacEkle>();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string ilac = txtİlacAd.Text.Trim();
            using (var context = new VeritabaniContext())
            {
                var ilacAra = (from i in context.İlac
                            join p in context.Personel on i.personelID equals p.personelID
                            where i.ilacAd.Contains(ilac)
                            select new
                            {
                                ilacID = i.ilacID,
                                ilacAd = i.ilacAd,
                                tarih = i.tarih,
                                personelAd = p.ad,
                                personelSoyad = p.soyad
                            }).ToList();

                guna2DataGridView1.DataSource = ilacAra;
            }
}
            catch(Exception ex)
            {
            MessageBox.Show(ex.Message);
            }
        }
    }
}