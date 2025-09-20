using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Interfaces;
using DALException;

namespace AwardDBDAL
{
    public class ImageDBDAL : IImage
    {
        private string connString;

        public ImageDBDAL(string connString)
        {
            if (connString.Length < 5)
            {
                throw new DALInitializingException("invalid connString");
            }

            this.connString = connString;
        }

        public bool Get(Guid id, out ImageEntity img)
        {
            img = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(this.connString))
                {
                    SqlCommand com = new SqlCommand(@"SELECT [Binary], [Mime] FROM [dbo].[Images] WHERE Id=@Id", conn);
                    com.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    var reader = com.ExecuteReader();
                    while (reader.Read())
                    {
                        img = new ImageEntity(id, (byte[])reader["Binary"], reader["Mime"].ToString());
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DALOutputException("get image exception", ex);
            }

            return false;
        }

        public bool Upload(ImageEntity img)
        {
            if (img == null)
            {
                throw new DALArgumentException("image is null");
            }

            if (img.Array == null)
            {
                throw new DALArgumentException("image array is null");
            }

            if (img.MIME == null)
            {
                throw new DALArgumentException("MIME is null");
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(this.connString))
                {
                    bool exists = false;
                    SqlCommand com = new SqlCommand(@"SELECT [Id] FROM [dbo].[Images] WHERE Id=@Id", conn);
                    com.Parameters.AddWithValue("@Id", img.Id);
                    conn.Open();
                    var reader = com.ExecuteReader();
                    while (reader.Read())
                    {
                        exists = true;
                    }
                    reader.Close();
                    if (!exists)
                    {
                        com = new SqlCommand(@"
INSERT INTO [dbo].[Images]
           ([Id]
           ,[Binary]
           ,[Mime])
     VALUES
           (@Id
           ,@Binary
           ,@Mime)", conn);
                    }
                    else
                    {
                        com = new SqlCommand(@"
UPDATE [dbo].[Images]
     SET  Binary = @Binary,
          Mime = @Mime
    WHERE Id = @Id", conn);
                    }

                    com.Parameters.AddWithValue("@Id", img.Id);
                    com.Parameters.AddWithValue("@Binary", img.Array);
                    com.Parameters.AddWithValue("@Mime", img.MIME);
                    return com.ExecuteNonQuery() == 1;
                }
            }
            catch (Exception ex)
            {
                throw new DALOutputException("upload image exception", ex);
            }
        }
    }
}
