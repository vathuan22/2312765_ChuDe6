using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Security.Principal;

namespace DataAccess
{
    public class Account
    {
        public int ID { get; set; }
        public string AccountName { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public System.DateTime DateCreated { get; set; }
    }

    public class AccountDA
    {
        public DataTable GetAll()
        {
            using (SqlConnection conn = Ultilities.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("Account_GetAll", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public int GetAccountIDByUsername(string username)
        {
            int accountID = 0;
            string query = "SELECT ID FROM Account WHERE Username = @Username";

            using (SqlConnection conn = Ultilities.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();

                    object result = cmd.ExecuteScalar(); // Trả về giá trị duy nhất (ID)

                    if (result != null && result != DBNull.Value)
                    {
                        accountID = Convert.ToInt32(result);
                    }
                }
            }
            return accountID;
        }
        public int InsertUpdateDelete(Account acc, int action)
        {
            using (SqlConnection conn = Ultilities.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("Account_InsertUpdateDelete", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Always set the AccountID parameter explicitly:
                    SqlParameter idParam = new SqlParameter("@AccountID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.InputOutput,
                        // Ensure 0 for insert, actual ID for update/delete
                        Value = (action == 0) ? 0 : acc.ID
                    };
                    cmd.Parameters.Add(idParam);

                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 100)
                        .Value = string.IsNullOrEmpty(acc.AccountName) ? (object)DBNull.Value : acc.AccountName;

                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 200)
                        .Value = string.IsNullOrEmpty(acc.Password) ? (object)DBNull.Value : acc.Password;

                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 1000)
                        .Value = string.IsNullOrEmpty(acc.FullName) ? (object)DBNull.Value : acc.FullName;

                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 1000)
                        .Value = string.IsNullOrEmpty(acc.Email) ? (object)DBNull.Value : acc.Email;

                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 200)
                        .Value = string.IsNullOrEmpty(acc.Phone) ? (object)DBNull.Value : acc.Phone;

                    cmd.Parameters.Add("@Action", SqlDbType.Int)
                        .Value = action;

                    // Diagnostic: write what we're sending (remove in production)
                    Debug.WriteLine($"[AccountDA] Executing SP: Action={action}, AccountID={cmd.Parameters["@AccountID"].Value}, UserName={acc.AccountName}");

                    int result = cmd.ExecuteNonQuery();

                    if (action == 0 && result > 0)
                    {
                        if (idParam.Value != null && idParam.Value != DBNull.Value)
                        {
                            acc.ID = Convert.ToInt32(idParam.Value);
                        }
                    }

                    return result;
                }
            }
        }
    }
}
