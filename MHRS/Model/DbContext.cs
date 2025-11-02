using MHRS.Model.Giris;
using MHRS.Model.Cinsiyet;
using Microsoft.EntityFrameworkCore;
using MHRS.Model.Hasta;
using MHRS.Model.Il;
using MHRS.Model.Ilce;
using MHRS.Model.KanGrubu;
using MHRS.Model.GoruntulemeSonuc;
using MHRS;
using MHRS.Model.GoruntulemeTur;
using MHRS.Model.LabaratuvarSonuc;
using MHRS.Model.TedaviPlan;
using MHRS.Model.FaturaBilgi;
using MHRS.Model.Randevu;
using MHRS.Model.Personel;
using MHRS.Model.İlacStok;
using MHRS.Model.Unvan;
using MHRS.Model.Recete;
using System.Diagnostics.PerformanceData;
using MHRS.Model.CovidApi;
using System.Collections.Generic;

public class VeritabaniContext : DbContext
{
    public DbSet<Giris> Kullanici { get; set; }
    public DbSet<Cinsiyet> Cinsiyet { get; set; }
    public DbSet<Hasta> Hasta { get; set; }
    public DbSet<Il> Il { get; set; }
    public DbSet<Ilce> Ilce { get; set; }
    public DbSet<KanGrubu> kanGrubu { get; set; }
    public DbSet<GoruntulemeSonuc> GoruntulemeSonuc { get; set; }
    public DbSet<goruntulemeTur> goruntulemeTur { get; set; }
    public DbSet<LabaratuvarSonuc> LabaratuvarSonuc { get; set; }
    public DbSet<TedaviPlan> TedaviPlan { get; set; }
    public DbSet<FaturaBilgi> FaturaBilgi { get; set; }
    public DbSet<Randevu> Randevu { get; set; }
    public DbSet<PersonelTable> Personel { get; set; }
    public DbSet<İlac> İlac { get; set; }
    public DbSet<Unvan> Unvan { get; set; }
    public DbSet<HastaRecete> Recete { get; set; }
    public DbSet<CountryData> CovidResult { get; set; } // CountryData'yı kullanın

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=Buraya server ismi;Initial Catalog=AhbsDB;User Id=buraya kullanıcı adı;Password=buraya şifre;TrustServerCertificate=true;");
    }
}
