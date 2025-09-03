using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace KutuphaneWinForms
{


	public static class Db
	{

		private static string baglanti =
			"Server=MELEK\\SQLEXPRESS;Database=KUTUPHANE;Trusted_Connection=True;TrustServerCertificate=True;";

		public static DataTable TabloGetir(string sql, params SqlParameter[] parametreler)
		{
			using (var con = new SqlConnection(baglanti))
			using (var da = new SqlDataAdapter(sql, con))
			{
				if (parametreler != null && parametreler.Length > 0)
					da.SelectCommand.Parameters.AddRange(parametreler);

				var dt = new DataTable();
				da.Fill(dt);
				return dt;
			}
		}

		public static int KomutCalistir(string sql, params SqlParameter[] parametreler)
		{
			using (var con = new SqlConnection(baglanti))
			using (var cmd = new SqlCommand(sql, con))
			{
				if (parametreler != null && parametreler.Length > 0)
					cmd.Parameters.AddRange(parametreler);
				con.Open();
				return cmd.ExecuteNonQuery();
			}
		}

		public static object DegerGetir(string sql, params SqlParameter[] parametreler)
		{
			using (var con = new SqlConnection(baglanti))
			using (var cmd = new SqlCommand(sql, con))
			{
				if (parametreler != null && parametreler.Length > 0)
					cmd.Parameters.AddRange(parametreler);
				con.Open();
				return cmd.ExecuteScalar();
			}
		}
	}
}


