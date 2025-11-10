using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class Category
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Type { get; set; }
    }

    public class CategoryDA
    {
        public List<Category> GetAll()
        {
            List<Category> list = new List<Category>();
            string query = "SELECT * FROM Category";

            using (SqlConnection conn = new SqlConnection(Ultilities.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Category category = new Category
                    {
                        ID = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Type = reader.GetInt32(2)
                    };
                    list.Add(category);
                }

                reader.Close();
            }

            return list;
        }

        public int Insert_Update_Delete(Category category, int action)
        {
            using (SqlConnection conn = new SqlConnection(Ultilities.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("Category_InsertUpdateDelete", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // ID parameter (InputOutput)
                SqlParameter parID = new SqlParameter("@ID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.InputOutput,
                    Value = category.ID
                };
                cmd.Parameters.Add(parID);

                // Name parameter - if null, send DBNull.Value so the parameter is still supplied
                SqlParameter parName = new SqlParameter("@Name", SqlDbType.NVarChar, 200)
                {
                    Value = (object)category.Name ?? DBNull.Value
                };
                cmd.Parameters.Add(parName);

                // Type parameter - if not provided, send DBNull.Value to be explicit
                SqlParameter parType = new SqlParameter("@Type", SqlDbType.Int)
                {
                    Value = (object)category.Type ?? DBNull.Value
                };
                cmd.Parameters.Add(parType);

                // Action parameter
                SqlParameter parAction = new SqlParameter("@Action", SqlDbType.Int)
                {
                    Value = action
                };
                cmd.Parameters.Add(parAction);

                conn.Open();
                int result = cmd.ExecuteNonQuery();

                // If insert (Action = 0), update the category.ID from output parameter
                if (action == 0 && parID.Value != DBNull.Value)
                {
                    category.ID = Convert.ToInt32(parID.Value);
                }

                return result;
            }
        }
    }
}
