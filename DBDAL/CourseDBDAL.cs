namespace DBDAL
{
    using System;
    using System.Collections.Generic;
    using Entities;
    using Interfaces;
    using DALException;
    using System.Data.SqlClient;
    using System.Text;

    public class CourseDBDAL : ICourseDAL
    {
        private string connString;

        public CourseDBDAL(string connString)
        {
            if (connString.Length < 5)
            {
                throw new DALInitializingException("invalid connString");
            }

            this.connString = connString;
        }

        public bool AddParticipate(Guid courseId, Guid userId, bool request)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    request ? "[dbo].[RequestParticipants.Add]" : "[dbo].[CourseParticipants.Add]",
                    new Dictionary<string, object> {
                    { "@CourseId", courseId },
                    { "@UserId", userId }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create course exception", ex);
            }
        }

        public bool Create(CourseDTO course)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Courses.Create]",
                    new Dictionary<string, object> {
                    { "@Id", course.Id },
                    { "@Name", course.Name },
                    { "@Text", course.Text },
                    { "@Date", course.Date },
                    { "@IsPublic", course.IsPublic },
                    { "@Image", course.Image == null ? "" : course.Image.Id.ToString() },
                    { "@UserId", course.UserId },
                    { "@AdminRole", (byte)CourseDTO.Roles.SuperAdmin}
                });
            }
            catch(Exception ex)
            {
                throw new DALOutputException("create course exception", ex);
            }
        }

        public bool Delete(Guid courseId)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Courses.Delete]",
                    new Dictionary<string, object> {
                    { "@Id", courseId }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("delete course exception", ex);
            }
        }

        public bool DeleteParticipate(Guid courseId, Guid userId, bool request)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    request ? "[dbo].[RequestParticipants.Delete]" : "[dbo].[CourseParticipants.Delete]",
                    new Dictionary<string, object> {
                    { "@CourseId", courseId },
                    { "@UserId", userId }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create course exception", ex);
            }
        }

        public IEnumerable<CourseDTO> GetAll()
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Courses].[Id] as CourseId
    ,[dbo].[Courses].[Name] as CourseName
    ,[dbo].[Courses].[Text] as CourseText
    ,[dbo].[Courses].[Date] as CourseDate
    ,[dbo].[Courses].[IsPublic] as CourseIsPublic
    ,[dbo].[Images].[Id] as ImageId
    ,[dbo].[Users_Courses].Id_User as UserId
FROM [dbo].[Courses] 
LEFT JOIN [dbo].[Images] ON [dbo].[Images].[Id] = [dbo].[Courses].[Image]
LEFT JOIN [dbo].[Users_Courses] ON [dbo].[Users_Courses].[Id_Course] = [dbo].[Courses].[Id]
", conn);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Courses get all: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    ImageEntity img = null;

                    if (reader["ImageId"] != DBNull.Value)
                    {
                        img = new ImageEntity(Guid.Parse(reader["ImageId"].ToString()));
                    }

                    CourseDTO ret=null;
                    try
                    {
                        ret = new CourseDTO(
                            Guid.Parse(reader["CourseId"].ToString()),
                            reader["CourseName"].ToString(),
                            (DateTime)reader["CourseDate"],
                            Guid.Parse(reader["UserId"].ToString()),
                            reader["CourseText"] != DBNull.Value ? reader["CourseText"].ToString() : "",
                            (bool)reader["CourseIsPublic"],
                            img);
                    }
                    catch (Exception ex)
                    {
                        throw new DALOutputException("couldn't create CourseDTO class", ex);
                    }

                    yield return ret;
                }
            }
        }

        public CourseDTO GetById(Guid courseId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Courses].[Id] as CourseId
    ,[dbo].[Courses].[Name] as CourseName
    ,[dbo].[Courses].[Text] as CourseText
    ,[dbo].[Courses].[Date] as CourseDate
    ,[dbo].[Courses].[IsPublic] as CourseIsPublic
    ,[dbo].[Images].[Id] as ImageId
    ,[dbo].[Users_Courses].Id_User as UserId
FROM [dbo].[Courses] 
LEFT JOIN [dbo].[Images] ON [dbo].[Images].[Id] = [dbo].[Courses].[Image]
INNER JOIN [dbo].[Users_Courses] ON [dbo].[Users_Courses].[Id_Course] = [dbo].[Courses].[Id]
WHERE [dbo].[Courses].[Id] = @Id
", conn);
                com.Parameters.AddWithValue("@Id", courseId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Courses get all: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    ImageEntity img = null;

                    if (reader["ImageId"] != DBNull.Value)
                    {
                        img = new ImageEntity(Guid.Parse(reader["ImageId"].ToString()));
                    }


                    return new CourseDTO(
                        Guid.Parse(reader["CourseId"].ToString()),
                        reader["CourseName"].ToString(),
                        (DateTime)reader["CourseDate"],
                        Guid.Parse(reader["UserId"].ToString()),
                        reader["CourseText"] != DBNull.Value ? reader["CourseText"].ToString() : "",
                        (bool)reader["CourseIsPublic"],
                        img);
                }
            }

            return null;
        }

        public IEnumerable<CourseDTO> SelectByUserId(Guid userId, bool whereAdmin = false)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                StringBuilder sb = new StringBuilder(@"
                SELECT [dbo].[Courses].[Id] as CourseId
                    ,[dbo].[Courses].[Name] as CourseName
                    ,[dbo].[Courses].[Text] as CourseText
                    ,[dbo].[Courses].[Date] as CourseDate
                    ,[dbo].[Courses].[IsPublic] as CourseIsPublic
                    ,[dbo].[Images].[Id] as ImageId
                    ,[dbo].[Users_Courses].Id_User as UserId
                    FROM [dbo].[Courses] 
                    INNER JOIN[dbo].[Users_Courses] ON [dbo].[Users_Courses].[Id_Course] = [dbo].[Courses].[Id] ");
                sb.Append(!whereAdmin ? " INNER JOIN [dbo].[CourseParticipants] ON [dbo].[CourseParticipants].[Id_Course] = [dbo].[Courses].[Id]" : "");
                sb.Append(@" LEFT JOIN [dbo].[Images] ON [dbo].[Images].[Id] = [dbo].[Courses].[Image] WHERE ");
                sb.Append(whereAdmin ? " [dbo].[Users_Courses].[Id_User] = @Id" : " [dbo].[CourseParticipants].[Id_User] = @Id");

                SqlCommand com = new SqlCommand(sb.ToString(), conn);
                com.Parameters.AddWithValue("@Id", userId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Courses get by user id: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    ImageEntity img = null;

                    if (reader["ImageId"] != DBNull.Value)
                    {
                        img = new ImageEntity(Guid.Parse(reader["ImageId"].ToString()));
                    }

                    yield return new CourseDTO(
                        Guid.Parse(reader["CourseId"].ToString()),
                        reader["CourseName"].ToString(),
                        (DateTime)reader["CourseDate"],
                        Guid.Parse(reader["UserId"].ToString()),
                        reader["CourseText"] != DBNull.Value ? reader["CourseText"].ToString() : "",
                        (bool)reader["CourseIsPublic"],
                        img);
                }
            }
        }

        public IEnumerable<UserDTO> SelectParticipants(Guid courseId, bool requestParticipants = false)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Users].[Id] as UserId
    ,[dbo].[Users].[Name] as UserName
    ,[dbo].[Users].[Surname] as UserSurname
    ,[dbo].[Images].[Id] as ImageId
FROM [dbo].[Users]
    INNER JOIN [dbo].[" + (requestParticipants ? "RequestParticipants" : "CourseParticipants") + @"] ON 
    [dbo].[" + (requestParticipants ? "RequestParticipants" : "CourseParticipants") + @"].[Id_User] = [dbo].[Users].[Id]
    LEFT JOIN [dbo].[Images] ON [dbo].[Images].[Id] = [dbo].[Users].[Image]
    WHERE [dbo].[" + (requestParticipants ? "RequestParticipants" : "CourseParticipants") + @"].[Id_Course] = @Id", conn);
                com.Parameters.AddWithValue("@Id", courseId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Course SelectParticipants ex", ex);
                }

                while (reader.Read())
                {
                    ImageEntity img = null;

                    if (reader["ImageId"] != DBNull.Value)
                    {
                        img = new ImageEntity(Guid.Parse(reader["ImageId"].ToString()));
                    }

                    yield return new UserDTO(
                        Guid.Parse(reader["UserId"].ToString()),
                        reader["UserName"].ToString(),
                        reader["UserSurname"].ToString(),
                        new DateTime(), img);
                }
            }
        }

        public bool Update(CourseDTO course)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Courses.Update]",
                    new Dictionary<string, object> {
                    { "@Id", course.Id },
                    { "@Name", course.Name },
                    { "@Text", course.Text },
                    { "@Date", course.Date },
                    { "@IsPublic", course.IsPublic },
                    { "@Image", course.Image == null ? "" : course.Image.Id.ToString() }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("update course exception", ex);
            }
        }
    }
}
