using Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBDAL
{
    public static class DBAct
    {
        public static bool StoredProcedureExe(string connectionString, string procedureName, Dictionary<string, object> parametrs)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand com = new SqlCommand(procedureName, conn);
                com.CommandType = System.Data.CommandType.StoredProcedure;
                foreach (var item in parametrs)
                {
                    com.Parameters.AddWithValue(item.Key, item.Value);
                }

                conn.Open();
                com.ExecuteNonQuery();
               // curSales = myCmd.Parameters("@ItemCount").Value;
                return true;
            }
        }

        public static ImageEntity GetImageOnlyId(object id)
        {
            ImageEntity img = null;

            try
            {
                if (id != DBNull.Value)
                {
                    img = new ImageEntity(Guid.Parse(id.ToString()), null, "");
                }
            }
            catch (Exception ex)
            {
                
            }

            return img;
        }
    }
}
