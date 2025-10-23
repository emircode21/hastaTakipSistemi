using System.Data.SqlClient;

namespace hastaTakipSistemi
{
    internal class frmSqlBaglanti
    {
        string adres = "Data Source=EMIR\\SQLEXPRESS;Initial Catalog=HastaneYonetim;Integrated Security=True;Trusted_Connection=True";
        public SqlConnection baglan()
        {
            SqlConnection baglanti=new SqlConnection(adres);
            baglanti.Open();
            return baglanti;
        }
    }
}
