using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PetShopOtomasyon
{
    /// <summary>
    /// Ortak veritabani yardimcisi.
    /// - Baglanti dizesi App.config'ten okunur.
    /// - Tum islemler parametreli Stored Procedure ile yapilir.
    /// - Hata mesajlari kullanici dostu gosterilir.
    /// </summary>
    public static class Db
    {
        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["PetShopDb"];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                    throw new InvalidOperationException("App.config icinde 'PetShopDb' connection string bulunamadi.");
                return cs.ConnectionString;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable ExecuteTable(string spName, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using (var conn = CreateConnection())
            using (var cmd = new SqlCommand(spName, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 30;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                da.Fill(dt);
            }
            return dt;
        }

        public static int ExecuteNonQuery(string spName, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 30;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string spName, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 30;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static SqlParameter OutInt(string name)
        {
            return new SqlParameter(name, SqlDbType.Int) { Direction = ParameterDirection.Output };
        }

        public static SqlParameter In(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static void ShowError(Exception ex, string context)
        {
            string msg = ex.Message;
            // SQL hatalarini biraz daha anlasilir goster
            if (ex is SqlException sqlEx)
            {
                // 547 FK, 2627/2601 unique, 50000 RAISERROR
                if (sqlEx.Number == 547)
                    msg = "Bu kayit baska kayitlarla iliskili oldugu icin islem yapilamadi.\nDetay: " + sqlEx.Message;
                else if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    msg = "Ayni degerde bir kayit zaten var (benzersizlik ihlali).\nDetay: " + sqlEx.Message;
                else if (sqlEx.Number == 50000)
                    msg = sqlEx.Message; // RAISERROR mesajini dogrudan goster
            }

            MessageBox.Show(msg, context + " - Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowInfo(string message, string title = "Bilgi")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string message, string title = "Onay")
        {
            return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
