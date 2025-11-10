using System;
using System.Data;
using System.Data.SqlClient;

namespace DataAccess
{
    public class Role
    {
        public string ID { get; set; }
        public string RoleName { get; set; }
        public string Path { get; set; }
        public string Notes { get; set; }
    }

    public class RoleDA
    {
        public DataTable GetAll()
        {
            using (SqlConnection conn = Ultilities.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("Role_GetAll", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public string GenerateNewRoleId(SqlConnection conn)
        {
            string newRoleId = "R01"; // Giá trị mặc định nếu bảng trống

            // Truy vấn để tìm RoleID lớn nhất có định dạng 'R' + [Số]
            // Ví dụ: MAX(RoleID) sẽ trả về 'R05'
            string maxIdQuery = "SELECT MAX(RoleID) FROM Role WHERE RoleID LIKE 'R%' AND ISNUMERIC(SUBSTRING(RoleID, 2, LEN(RoleID) - 1)) = 1;";

            try
            {
                // Kiểm tra và mở kết nối nếu chưa mở
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }

                SqlCommand maxIdCmd = new SqlCommand(maxIdQuery, conn);
                object result = maxIdCmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    string maxId = result.ToString().Trim();

                    // Loại bỏ ký tự 'R' và các khoảng trắng dư thừa
                    string numberPart = maxId.Trim().Substring(1);

                    // Cố gắng chuyển đổi phần số thành số nguyên
                    if (int.TryParse(numberPart, out int currentNumber))
                    {
                        // Tăng lên 1 và định dạng lại thành chuỗi có 2 chữ số (ví dụ: 5 + 1 = 6 -> "06")
                        newRoleId = "R" + (currentNumber + 1).ToString("D2");
                    }
                }
            }
            catch (SqlException ex)
            {
               
                
            }
            catch (Exception ex)
            {
                
                
            }
            finally
            {
                // Đảm bảo đóng kết nối nếu hàm mở nó, nhưng trong trường hợp này, 
                // tốt nhất là để hàm gọi chính (InsertUpdateDelete) quản lý việc đóng kết nối
                if (conn.State == ConnectionState.Open)
                {
                    // Không đóng ở đây vì hàm gọi đang sử dụng 'using' và muốn giữ kết nối mở
                }
            }

            return newRoleId;
        }
        public int InsertUpdateDelete(Role role, int action)
        {
            using (SqlConnection conn = Ultilities.GetConnection())
            {
                // === BƯỚC QUAN TRỌNG: MỞ KẾT NỐI SỚM ===
                conn.Open();

                // BƯỚC 1: Xử lý tạo ID (chỉ gọi khi thêm mới)
                if (action == 0 || string.IsNullOrWhiteSpace(role.ID))
                {
                    // Hàm này sẽ sử dụng kết nối đang mở
                    role.ID = GenerateNewRoleId(conn);
                }

                // BƯỚC 2: Thực thi Stored Procedure
                SqlCommand cmd = new SqlCommand("Role_InsertUpdateDelete", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Truyền ID đã tạo
                cmd.Parameters.Add("@ID", SqlDbType.NChar, 10).Value = role.ID;

                // ... (Khai báo các tham số còn lại) ...
                cmd.Parameters.AddWithValue("@RoleName", role.RoleName);
       
                cmd.Parameters.AddWithValue("@Action", action);


                int result = cmd.ExecuteNonQuery();
                // Không cần conn.Close() vì using sẽ tự động đóng.

                return result;
            }
        }
    }
}
