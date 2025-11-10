using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccess
{
    public class Invoice
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int TableID { get; set; }
        public double Total { get; set; }
        public double Discount { get; set; }
        public double Tax { get; set; }
        public int Status { get; set; }
        public string Active { get; set; }
        public int AccountID { get; set; }
        public System.DateTime CheckoutDate { get; set; }
    }

    public class InvoiceDA
    {
        public DataTable GetAll()
        {
            using (SqlConnection conn = Ultilities.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(Ultilities.Invoice_GetAll, conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public int InsertUpdateDelete(Invoice inv, int action)
        {
            using (SqlConnection conn = Ultilities.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(Ultilities.Invoice_InsertUpdateDelete, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // CHỈ TRUYỀN @ID KHI UPDATE (1) HOẶC DELETE (2)
                    if (action == 1 || action == 2)
                    {
                        cmd.Parameters.AddWithValue("@ID", inv.ID);
                    }
                    // KHÔNG TRUYỀN @ID KHI INSERT (0) để tránh lỗi Identity

                    // LƯU Ý: SP bạn cung cấp không có tham số @Name
                    //cmd.Parameters.AddWithValue("@Name", inv.Name ?? ""); 

                    cmd.Parameters.AddWithValue("@TableID", inv.TableID);
                    cmd.Parameters.AddWithValue("@Total", inv.Total);
                    cmd.Parameters.AddWithValue("@Discount", inv.Discount);
                    cmd.Parameters.AddWithValue("@Tax", inv.Tax);

                    // SỬA: Đồng bộ tên tham số thành @Status và đảm bảo kiểu dữ liệu phù hợp
                    // Giả định inv.Active (hoặc trạng thái của bạn) là chuỗi:
                    // treat null Active as DB NULL
                    cmd.Parameters.AddWithValue("@Status", inv.Active == null ? (object)DBNull.Value : inv.Active);

                    cmd.Parameters.AddWithValue("@AccountID", inv.AccountID);

                    // Xử lý giá trị CheckoutDate có thể NULL (DBNull.Value)
                    cmd.Parameters.AddWithValue("@CheckoutDate", inv.CheckoutDate == DateTime.MinValue ? (object)DBNull.Value : inv.CheckoutDate);

                    cmd.Parameters.AddWithValue("@Action", action);

                    conn.Open();
                    var res = cmd.ExecuteNonQuery();
                    // KHÔNG cần conn.Close() vì using sẽ tự động làm điều đó (nếu Ultilities.GetConnection() trả về một đối tượng mới)
                    return res;
                }
            }
        }

        public int CreateForTable(int? tableID, string accountID, out int newInvoiceID)
        {
            newInvoiceID = 0;

            using (SqlConnection conn = Ultilities.GetConnection())
            using (SqlCommand cmd = conn.CreateCommand())
            {
                // ... (CommandText giữ nguyên) ...
                cmd.CommandType = CommandType.Text;
                cmd.CommandText =
                    "INSERT INTO Bill (TableID, AccountID, DateCheckIn, Discount, Tax, TotalAmount, Active) " +
                    "VALUES (@TableID, @AccountID, GETDATE(), 0, 0, 0, 1); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);";

                // 1. SỬA LỖI TRUYỀN TABLEID VÀO DB
                object tableIDParamValue;

                // Nếu TableID = -1 (tức là để trống trên Form) hoặc null
                if (tableID == -1 || tableID == null)
                {
                    // PHẢI ĐẢM BẢO TableID trong bảng Bill cho phép NULL
                    tableIDParamValue = DBNull.Value;
                }
                else
                {
                    tableIDParamValue = tableID.Value;
                }

                // 2. Xử lý tham số @AccountID
                object accountIDParamValue = string.IsNullOrWhiteSpace(accountID) ? (object)DBNull.Value : accountID;

                cmd.Parameters.AddWithValue("@TableID", tableIDParamValue);
                cmd.Parameters.AddWithValue("@AccountID", accountIDParamValue);

                // ... (Thực thi và return) ...
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    newInvoiceID = Convert.ToInt32(result);
                    return 1;
                }

                return 0;
            }
        }

        public int Checkout(int invoiceID, double discount, double tax, double paidAmount, string accountID)
        {
            using (SqlConnection conn = Ultilities.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("Invoice_Checkout", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);
                cmd.Parameters.AddWithValue("@Discount", discount);
                cmd.Parameters.AddWithValue("@Tax", tax);
                cmd.Parameters.AddWithValue("@PaidAmount", paidAmount);
                cmd.Parameters.AddWithValue("@AccountID", accountID ?? "");

                conn.Open();
                int r = cmd.ExecuteNonQuery();
                conn.Close();
                return r;
            }
        }
    }
}
