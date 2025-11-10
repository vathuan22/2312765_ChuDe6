using System;
using System.Data;
using System.Data.Sql;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Food
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public int FoodCategoryID { get; set; }
        public decimal Price { get; set; }
        public string Notes { get; set; }
    }

    public class FoodDA
    {
        public List<Food> GetAll()
        {
            SqlConnection conn = new SqlConnection(Ultilities.ConnectionString);
            conn.Open();

            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = Ultilities.Food_GetAll;

            SqlDataReader reader = cmd.ExecuteReader();
            List<Food> list = new List<Food>();

            while (reader.Read())
            {
                Food food = new Food();
                food.ID = Convert.ToInt32(reader["FoodID"]);
                food.Name = reader["FoodName"].ToString();
                food.Unit = reader["DonViTinh"].ToString();
                food.FoodCategoryID = Convert.ToInt32(reader["FoodCategoryID"]);
                food.Price = Convert.ToInt32(reader["DonGia"]);
                food.Notes = reader["GhiChu"].ToString();
                list.Add(food);
            }
            conn.Close();
            return list;
        }

        public int Insert_Update_Delete(Food food, int action)
        {
            // Khai báo đối tượng SqlConnection và mở kết nối
            // Đối tuong SqlConnection truyen vao chuoi ket noi trong App. config
            using (SqlConnection sqlConn = new SqlConnection(Ultilities.ConnectionString))
            {
                sqlConn.Open();
                //Khai bao đoi tuong SqlCommand co kieu xu ly la StoredProcedure
                using (SqlCommand command = sqlConn.CreateCommand())
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandText = Ultilities.Food_InsertUpdateDelete;
                    // Thêm cac tham so cho thu tuc; Cac tham so nay chinh la cac tham so trong thu tuc;
                    //ID là tham số có giá trị lấy ra khi thêm và truyền vào khi xoa, sửa
                    // Use the parameter name that matches the stored procedure: "@ID"
                    SqlParameter IDPara = new SqlParameter("@ID", SqlDbType.Int);
                    IDPara.Direction = ParameterDirection.InputOutput;
                    IDPara.Value = food.ID;
                    command.Parameters.Add(IDPara);
                    //Các biến còn lại chỉ truyền vào
                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 1000)
                    .Value = food.Name;
                    command.Parameters.Add("@Unit", SqlDbType.NVarChar, 100)
                    .Value = food.Unit;
                    command.Parameters.Add("@FoodCategoryID", SqlDbType.Int)
                    .Value = food.FoodCategoryID;
                    command.Parameters.Add("@Price", SqlDbType.Decimal).Value = food.Price;
                    command.Parameters.Add("@Notes", SqlDbType.NVarChar, 3000).Value = food.Notes;
                    command.Parameters.Add("@Action", SqlDbType.Int)
                    .Value = action;
                    int result = command.ExecuteNonQuery();
                    // Thực thi lệnh
                    if (result > 0) // Nếu thanh cong thì tra về ID đa thêm
                    {
                        return (int)command.Parameters["@ID"].Value;
                    }
                    return 0;
                }
            }
        }
    }
}
