using MHRS.Model.Giris;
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
    public partial class AnaSayfa : Form
    {
        public static AnaSayfa Instance { get; private set; }
        public AnaSayfa()
        {
            InitializeComponent();
            Instance = this;
        }
        public void LoadForm<T>() where T : BaseForm, new()
        {
            if (gosterPanel.Controls.Count > 0)
            {
                gosterPanel.Controls.RemoveAt(0);
            }
            T form = new T();
            gosterPanel.Controls.Add(form);
            form.Show();
            gosterPanel.Resize += (s, ev) =>
            {
                form.ClientSize = new Size(gosterPanel.Width, gosterPanel.Height);
            };
        }
        private void guna2Button11_Click(object sender, EventArgs e)
        {
            LoadForm<HastaEkle>();
        }

        private void btnHastaAra_Click(object sender, EventArgs e)
        {
            LoadForm<HastaAra>();
        }

        private void btnRandevu_Click(object sender, EventArgs e)
        {
            LoadForm<Randevular>();
        }

        private void btnGoruntu_Click(object sender, EventArgs e)
        {
            LoadForm<Goruntuleme>();
        }

        private void btnLabaratuvarSonuc_Click(object sender, EventArgs e)
        {
            LoadForm<LabaratuvarSonuclari>();
        }

        private void btnTedaviPlan_Click(object sender, EventArgs e)
        {
            LoadForm<TedaviPlanlari>();
        }

        private void btnFatura_Click(object sender, EventArgs e)
        {
            LoadForm<Fatura>();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            LoadForm<İlacStok>();
        }

        private void AnaSayfa_Load(object sender, EventArgs e)
        {
            LoadForm<HastaEkle>();
        }

        private void guna2Button9_Click(object sender, EventArgs e)
        {
            Globals.personel = 0;
            Close();
        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {
            LoadForm<Personel>();
        }

        private void guna2Button10_Click(object sender, EventArgs e)
        {
            LoadForm<Recete>();
        }

        public void gosterPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            LoadForm<Covid_19>();
        }

        private void btnKullanici_Click(object sender, EventArgs e)
        {
            LoadForm<KullaniciEkle>();
        }
    }
}
