using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DataAccess
{
    public class Table
    {
        public int ID { get; set; }
       
        public string Name { get; set; }
        public string Status { get; set; }
        public string Seats { get; set; }
        
    }

    public class TableDA
    {
        public List<Table> GetAll()
        {
            SqlConnection conn = new SqlConnection(Ultilities.ConnectionString);
            conn.Open();

            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = Ultilities.Table_GetAll;

            SqlDataReader reader = cmd.ExecuteReader();
            List<Table> list = new List<Table>();

            while (reader.Read())
            {
                Table table = new Table();
                table.ID = Convert.ToInt32(reader["ID"]);
                
                table.Name = reader["Name"].ToString();
                table.Status = reader["Status"].ToString();
                table.Seats = reader["Seats"].ToString();

                list.Add(table);
            }

            conn.Close();
            return list;
        }

        public int Insert_Update_Delete(Table table, int action)
        {
            // SỬA LỖI: Sử dụng khối 'using' để đảm bảo kết nối được đóng, ngay cả khi có lỗi
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                // Sử dụng khối 'using' cho SqlCommand cũng là tốt
                using (SqlCommand command = sqlConn.CreateCommand())
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = Ultilities.Table_InsertUpdateDelete;

                    SqlParameter IDPara = new SqlParameter("@ID", SqlDbType.Int);
                    IDPara.Direction = ParameterDirection.InputOutput;
                    command.Parameters.Add(IDPara).Value = table.ID;

                    // Đảm bảo tên tham số khớp với SQL Procedure
                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 1000).Value = table.Name ?? (object)DBNull.Value;
                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 100).Value = table.Status ?? (object)DBNull.Value;
                    command.Parameters.Add("@Seats", SqlDbType.NVarChar, 100).Value = table.Seats ?? (object)DBNull.Value;
                    command.Parameters.Add("@Action", SqlDbType.Int).Value = action;

                    sqlConn.Open();
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        // Kiểm tra xem ID có phải là DBNull trước khi chuyển đổi
                        if (command.Parameters["@ID"].Value != DBNull.Value)
                        {
                            return (int)command.Parameters["@ID"].Value;
                        }
                    }
                    return 0;
                }
            } // Kết nối được đóng tự động tại đây
        }
    }
}
