using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestSharp;
using Newtonsoft.Json;
using MHRS.Model.CovidApi;
using Guna.UI2.WinForms;
using Microsoft.EntityFrameworkCore;

namespace MHRS
{
    public partial class Covid_19 : BaseForm
    {
        public Covid_19()
        {
            InitializeComponent();
        }

        private void Covid_19_Load(object sender, EventArgs e)
        {
            try
            {
            var istemci = new RestClient("https://api.collectapi.com/corona/countriesData");
            var istek = new RestRequest(Method.GET);
            istek.AddHeader("authorization", "apikey 2SSZUvD4wsQz4FA6EpOUNo:113yGxZmO5EUOplogsETNf");
            istek.AddHeader("content-type", "application/json");

            IRestResponse yanit = istemci.Execute(istek);

            if (yanit.IsSuccessful)
            {
                ApiResponse apiYanit = JsonConvert.DeserializeObject<ApiResponse>(yanit.Content);

                if (apiYanit.Success)
                {
                    List<CountryData> tumUlkelerVerisi = apiYanit.Result;
                    using (var context = new VeritabaniContext())
                    {
                        foreach (var ulkeVerisi in tumUlkelerVerisi)
                        {
                            var mevcutVeri = context.CovidResult.FirstOrDefault(c => c.Country == ulkeVerisi.Country);

                            if (mevcutVeri == null || !VeriEsitMi(mevcutVeri, ulkeVerisi))
                            {
                                if (mevcutVeri != null)
                                {
                                    context.Entry(mevcutVeri).State = EntityState.Detached;
                                }

                                ulkeVerisi.Date = DateTime.Now;
                                if (mevcutVeri == null)
                                {
                                    context.CovidResult.Add(ulkeVerisi);
                                }
                                else
                                {
                                    context.CovidResult.Update(ulkeVerisi);
                                }
                            }
                        }
                        context.SaveChanges();

                        guna2DataGridView1.DataSource = tumUlkelerVerisi;
                        guna2DataGridView1.Columns["Country"].HeaderText = "Ülke";
                        guna2DataGridView1.Columns["TotalCases"].HeaderText = "Toplam Vaka";
                        guna2DataGridView1.Columns["NewCases"].HeaderText = "Yeni Vaka";
                        guna2DataGridView1.Columns["TotalDeaths"].HeaderText = "Toplam Ölüm";
                        guna2DataGridView1.Columns["NewDeaths"].HeaderText = "Yeni Ölüm";
                        guna2DataGridView1.Columns["TotalRecovered"].HeaderText = "Toplam İyileşen";
                        guna2DataGridView1.Columns["ActiveCases"].HeaderText = "Aktif Vaka";
                        guna2DataGridView1.Columns["Date"].HeaderText = "Güncelleme Tarihi";
                    }
                }
                else
                {
                    MessageBox.Show("API yanıtı başarısız oldu.");
                }
            }
            else
            {
                MessageBox.Show("Hata: " + yanit.ErrorMessage);
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        private bool VeriEsitMi(CountryData veri1, CountryData veri2)
        {
                   return veri1.TotalCases == veri2.TotalCases &&
                   veri1.NewCases == veri2.NewCases &&
                   veri1.TotalDeaths == veri2.TotalDeaths &&
                   veri1.NewDeaths == veri2.NewDeaths &&
                   veri1.TotalRecovered == veri2.TotalRecovered &&
                   veri1.ActiveCases == veri2.ActiveCases;
        }
    }
    }

