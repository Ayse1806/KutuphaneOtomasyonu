using System;
using System.Data.SqlClient;

namespace KutuphaneOtomasyonu.VeriErisimKatmani
{
    public class VeritabaniBaglantisi
    {
        // Kendi SQL Server ismini "Data Source" kısmına yazmalısın
        public static SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-J20CURF\SQLEXPRESS;Initial Catalog=KutuphaneOtomasyonu;Integrated Security=True;TrustServerCertificate=True");
    }
}