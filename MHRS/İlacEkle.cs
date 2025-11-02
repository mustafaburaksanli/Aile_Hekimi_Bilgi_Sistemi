using Guna.UI2.WinForms;
using MHRS.Model.Giris;
using MHRS.Model.Hasta;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MHRS.Model.İlacStok;

namespace MHRS
{
    public partial class İlacEkle : BaseForm
    {
        public İlacEkle()
        {
            InitializeComponent();
        }

        private void İlacEkle_Load(object sender, EventArgs e)
        {

        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            AnaSayfa.Instance.LoadForm<İlacStok>();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new VeritabaniContext())
            {
                var ilacEkle = new İlac
                {
                    ilacAd = txtİlac.Text,
                    tarih=DateTime.Now,
                    personelID=Globals.personel                
                };

                context.İlac.Add(ilacEkle);
                context.SaveChanges();

                MessageBox.Show("Hasta başarıyla eklendi.");
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
