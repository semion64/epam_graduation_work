namespace DBDAL
{
    using System;
    using System.Collections.Generic;
    using Entities;
    using Interfaces;
    using System.Data.SqlClient;
    using DALException;

    public class UserDBDAL : IUserDAL
    {
        private string connString;

        public UserDBDAL(string connString)
        {
            if (connString.Length < 5)
            {
                throw new DALInitializingException("invalid connString");
            }

            this.connString = connString;
        }

        public bool Add(UserDTO user)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Users.Register]",
                    new Dictionary<string, object> {
                    { "@Login", user.UserLogin != null ? user.UserLogin.Login : (object)DBNull.Value },
                    { "@Password", user.UserLogin != null ? user.UserLogin.GetPassword() : (object)DBNull.Value },
                    { "@Id", user.Id.ToString() },
                    { "@Name", user.Name },
                    { "@SecondName", user.SecondName },
                    { "@BirthDay", user.BirthDate },
                    { "@Image", user.Image == null ? "" : user.Image.Id.ToString() }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create user exception", ex);
            }
            
        }

        public bool Delete(Guid id)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Users.Delete]", 
                    new Dictionary<string, object> {{ "@Id", id }});
            }
            catch (Exception ex)
            {
                throw new DALOutputException("delete user exception", ex);
            }
        }

        public IEnumerable<UserDTO> GetAll()
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Users].[Id] as UserId
    ,[dbo].[Users].[Name] as UserName
    ,[dbo].[Users].[Surname] as UserSurname
    ,[dbo].[Users].[BirthDay] as UserBirthDay
    ,[dbo].[Images].[Id] as ImageId
	,[dbo].[Images].[Mime] as ImageMime
	,[dbo].[Images].[Binary] as ImageBinary
FROM [dbo].[Users] 
LEFT JOIN [dbo].[Images] ON [dbo].[Images].[Id] = [dbo].[Users].[Image]
", conn);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    new DALInputException("couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    ImageEntity img = null;

                    try
                    {
                        if (reader["ImageId"] != DBNull.Value && reader["ImageBinary"] != DBNull.Value && reader["ImageMime"] != DBNull.Value)
                        {
                            img = new ImageEntity(Guid.Parse(reader["ImageId"].ToString()), (byte[])reader["ImageBinary"], reader["ImageMime"].ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        new DALInputException("couldn't create image", ex);
                    }

                    yield return new UserDTO(
                        Guid.Parse(reader["UserId"].ToString()),
                        reader["UserName"].ToString(),
                        reader["UserSurname"].ToString(),
                        (DateTime)reader["UserBirthDay"],
                        img, null);
                }
            }
        }
        
        public UserDTO GetById(Guid id)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Users].[Id] as UserId
    ,[dbo].[Users].[Name] as UserName
    ,[dbo].[Users].[Surname] as UserSurname
    ,[dbo].[Users].[BirthDay] as UserBirthDay
    ,[dbo].[Images].[Id] as ImageId
	,[dbo].[Images].[Mime] as ImageMime
	,[dbo].[Images].[Binary] as ImageBinary
    ,[dbo].[Logins].[Login] as UserLogin
    ,[dbo].[Logins].[Password] as UserPassword
FROM [dbo].[Users] 
LEFT JOIN [dbo].[Images] ON [dbo].[Images].[Id] = [dbo].[Users].[Image]
LEFT JOIN [dbo].[Logins] ON [dbo].[Logins].[Id] = [dbo].[Users].[Id]
WHERE [dbo].[Users].[Id] = @Id
", conn);
                com.Parameters.AddWithValue("@Id", id);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    new DALInputException("couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    ImageEntity img = null;
                    UserLogin ul = null;

                    try
                    {
                        if (reader["ImageId"] != DBNull.Value && reader["ImageBinary"] != DBNull.Value && reader["ImageMime"] != DBNull.Value)
                        {
                            img = new ImageEntity(Guid.Parse(reader["ImageId"].ToString()), (byte[])reader["ImageBinary"], reader["ImageMime"].ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        new DALInputException("couldn't create image", ex);
                    }

                    if (reader["UserLogin"] != DBNull.Value)
                    {
                        try
                        {
                            ul = new UserLogin(reader["UserLogin"].ToString(), (byte[]) reader["UserPassword"]);
                        }
                        catch (Exception ex)
                        {
                            new DALInputException("couldn't create user login", ex);
                        }
                    }

                    return new UserDTO(
                        Guid.Parse(reader["UserId"].ToString()),
                        reader["UserName"].ToString(),
                        reader["UserSurname"].ToString(),
                        (DateTime)reader["UserBirthDay"],
                        img, ul);
                }
            }

            return null;
        }

        public UserDTO GetByLogin(string login)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Users].[Id] as UserId
    ,[dbo].[Users].[Name] as UserName
    ,[dbo].[Users].[Surname] as UserSurname
    ,[dbo].[Users].[BirthDay] as UserBirthDay
    ,[dbo].[Images].[Id] as ImageId
	,[dbo].[Images].[Mime] as ImageMime
	,[dbo].[Images].[Binary] as ImageBinary
    ,[dbo].[Logins].[Login] as UserLogin
    ,[dbo].[Logins].[Password] as UserPassword
FROM [dbo].[Users] 
INNER JOIN [dbo].[Logins] ON [dbo].[Logins].[Id] = [dbo].[Users].[Id]
LEFT JOIN [dbo].[Images] ON [dbo].[Images].[Id] = [dbo].[Users].[Image]
WHERE [dbo].[Logins].[Login] = @Login
", conn);
                com.Parameters.AddWithValue("@Login", login);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    new DALInputException("couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    ImageEntity img = null;
                    UserLogin ul = null;

                    try
                    {
                        if (reader["ImageId"] != DBNull.Value && reader["ImageBinary"] != DBNull.Value && reader["ImageMime"] != DBNull.Value)
                        {
                            img = new ImageEntity(Guid.Parse(reader["ImageId"].ToString()), (byte[])reader["ImageBinary"], reader["ImageMime"].ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        new DALInputException("couldn't create image", ex);
                    }

                    if (reader["UserLogin"] != DBNull.Value)
                    {
                        try
                        {
                            ul = new UserLogin(reader["UserLogin"].ToString(), (byte[])reader["UserPassword"]);
                        }
                        catch (Exception ex)
                        {
                            new DALInputException("couldn't create user login", ex);
                        }
                    }

                    return new UserDTO(
                        Guid.Parse(reader["UserId"].ToString()),
                        reader["UserName"].ToString(),
                        reader["UserSurname"].ToString(),
                        (DateTime)reader["UserBirthDay"],
                        img, ul);
                }
            }

            return null;
        }

        public IEnumerable<string> GetRoles(Guid userId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"SELECT [dbo].[Roles].[Role] FROM [dbo].[Roles] WHERE [dbo].[Roles].[Id_User] = @Id
", conn);
                com.Parameters.AddWithValue("@Id", userId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    new DALInputException("GetRoles: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    yield return reader["Role"].ToString();
                }
            }
        }

        public bool RemoveRole(Guid userId, byte role)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                        "[dbo].[Roles.RemoveRole]",
                        new Dictionary<string, object> {
                            { "@Id", userId },
                            { "@Role", role } });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("remove role exc", ex);
            }
        }

        public bool SetRole(Guid userId, byte role)
        {
            try
            {
                return DBAct.StoredProcedureExe(
                   this.connString,
                   "[dbo].[Roles.SetRole]",
                    new Dictionary<string, object> {
                        { "@Id", userId },
                        { "@Role", role } });
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Update(UserDTO user)
        {
            try
            {
                return DBAct.StoredProcedureExe(
                   this.connString,
                   "[dbo].[Users.Update]",
                    new Dictionary<string, object> {
                        { "@Id", user.Id.ToString() },
                        { "@Name", user.Name },
                        { "@Surname", user.SecondName },
                        { "@BirthDay", user.BirthDate },
                        { "@Image", user.Image == null ? "" : user.Image.Id.ToString() } });
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
