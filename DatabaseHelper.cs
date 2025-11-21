using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Configuration;
using System.Windows.Forms;

namespace OlympiadRegistrationApp
{
    public static class DatabaseHelper
    {
        private static string ConnectionString =
            ConfigurationManager.ConnectionStrings["OlympiadDB"].ConnectionString;

        // Хэширование пароля (SHA-256)
        public static byte[] HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        // Получение подключения
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Проверка входа
        public static bool Login(string login, string password)
        {
            /*string sql = "SELECT PasswordHash FROM Participants WHERE Login = @login";
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    byte[] storedHash = (byte[])result;
                    byte[] inputHash = HashPassword(password);
                    return CompareByteArrays(storedHash, inputHash);
                }
            }
            return false;*/

            string sql = "SELECT PasswordHash FROM Participants WHERE Login = @login";

            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);   // ← ЭТО БЫЛО ПОТЕРЯНО!

                conn.Open();
                var result = cmd.ExecuteScalar();

                if (result == null)
                    return false; // пользователя нет

                byte[] storedHash = (byte[])result;
                byte[] inputHash = HashPassword(password);

                return CompareByteArrays(storedHash, inputHash);
            }
        }

        // Сравнение байтовых массивов
        private static bool CompareByteArrays(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }

        // Регистрация участника
        public static bool RegisterParticipant(
            string lastName, string firstName, string middleName,
            int institutionId, string supervisor, int nominationId,
            string phone, string email, string login, string password)
        {
            string sql = @"
                INSERT INTO Participants 
                (LastName, FirstName, MiddleName, InstitutionID, Supervisor, 
                 NominationID, Phone, Email, Login, PasswordHash)
                VALUES 
                (@LastName, @FirstName, @MiddleName, @InstitutionID, @Supervisor,
                 @NominationID, @Phone, @Email, @Login, @PasswordHash)";

            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@LastName", lastName);
                cmd.Parameters.AddWithValue("@FirstName", firstName);
                cmd.Parameters.AddWithValue("@MiddleName", (object)middleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@InstitutionID", institutionId);
                cmd.Parameters.AddWithValue("@Supervisor", supervisor);
                cmd.Parameters.AddWithValue("@NominationID", nominationId);
                cmd.Parameters.AddWithValue("@Phone", (object)phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Login", login);
                cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password));

                conn.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (SqlException ex) when (ex.Number == 2627) // дубликат логина
                {
                    return false;
                }
            }
        }

        // Загрузка ComboBox
        public static DataTable GetInstitutions()
        {
            return ExecuteQuery("SELECT InstitutionID, InstitutionName FROM EducationalInstitutions ORDER BY InstitutionName");
        }

        public static DataTable GetNominations()
        {
            return ExecuteQuery("SELECT NominationID, NominationName FROM Nominations ORDER BY NominationName");
        }

        private static DataTable ExecuteQuery(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        // Отчёты
        public static DataTable GetReport(string viewName)
        {
            return ExecuteQuery($"SELECT * FROM {viewName}");
        }

        // Проверка, является ли пользователь организатором
        public static bool IsUserOrganizer(string login)
        {
            string sql = "SELECT IsOrganizer FROM Participants WHERE Login = @login";
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result != null && (bool)result;
            }
        }

        // Получение данных текущего участника
        public static DataRow GetCurrentUserData(string login)
        {
            string sql = @"
        SELECT p.*, 
               ei.InstitutionName, 
               n.NominationName 
        FROM Participants p
        LEFT JOIN EducationalInstitutions ei ON p.InstitutionID = ei.InstitutionID
        LEFT JOIN Nominations n ON p.NominationID = n.NominationID
        WHERE p.Login = @login";

            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);   // ← ЭТО ОБЯЗАТЕЛЬНО!

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                conn.Open();
                da.Fill(dt);

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }
    }
}