namespace DBDAL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Entities;
    using Interfaces;
    using DALException;
    using System.Data.SqlClient;

    public class TestDBDAL : ITestDAL
    {
        private string connString;

        public TestDBDAL(string connString)
        {
            if (connString.Length < 5)
            {
                throw new DALInitializingException("invalid connString");
            }

            this.connString = connString;
        }

        public bool Create(TestDTO test)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Tests.Create]",
                    new Dictionary<string, object> {
                    { "@Id", test.Id },
                    { "@Name", test.Name },
                    { "@Text", test.Text },
                    { "@Date", test.Date },
                    { "@Available", test.Available },
                    { "@TimeLimit", test.TimeLimit},
                    { "@CourseId", test.CourseId }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create test exception", ex);
            }
        }

        public bool Delete(Guid testId)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Tests.Delete]",
                    new Dictionary<string, object> {
                    { "@Id", testId }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("delete test exception", ex);
            }
        }

        public IEnumerable<TestDTO> GetAll()
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Tests].[Id] as TestId
    ,[dbo].[Tests].[Name] as TestName
    ,[dbo].[Tests].[Text] as TestText
    ,[dbo].[Tests].[Date] as TestDate
    ,[dbo].[Tests].[Available] as TestAvailable
    ,[dbo].[Tests].[TimeLimit] as TestTimeLimit
    ,[dbo].[Courses_Test].[Id_Course] as CourseId
FROM [dbo].[Tests]
    INNER JOIN [dbo].[Courses_Tests] ON [Courses_Tests].[Id_Test] = [Tests].[Id]", conn);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Tests get all: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    yield return new TestDTO(
                        Guid.Parse(reader["TestId"].ToString()),
                        Guid.Parse(reader["CourseId"].ToString()),
                        reader["TestName"].ToString(),
                        reader["TestText"].ToString(),
                        (DateTime)reader["TestDate"],
                        (bool) reader["TestAvailable"],
                        (short) reader["TestTimeLimit"],
                        0);
                }
            }
        }

        public TestDTO GetById(Guid testId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Tests].[Id] as TestId
    ,[dbo].[Tests].[Name] as TestName
    ,[dbo].[Tests].[Text] as TestText
    ,[dbo].[Tests].[Date] as TestDate
    ,[dbo].[Tests].[Available] as TestAvailable
    ,[dbo].[Tests].[TimeLimit] as TestTimeLimit
    ,[dbo].[Courses_Tests].[Id_Course] as CourseId
FROM [dbo].[Tests]
    INNER JOIN [dbo].[Courses_Tests] ON [Courses_Tests].[Id_Test] = [Tests].[Id]
    WHERE [dbo].[Tests].[Id] = @Id", conn);
                com.Parameters.AddWithValue("@Id", testId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Tests get all: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    return new TestDTO(
                        Guid.Parse(reader["TestId"].ToString()),
                        Guid.Parse(reader["CourseId"].ToString()),
                        reader["TestName"].ToString(),
                        reader["TestText"].ToString(),
                        (DateTime)reader["TestDate"],
                        (bool)reader["TestAvailable"],
                        (short)reader["TestTimeLimit"],
                        0);
                }
            }

            return null;
        }

        public IEnumerable<TestDTO> GetByCourse(Guid courseId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Tests].[Id] as TestId
    ,[dbo].[Tests].[Name] as TestName
    ,[dbo].[Tests].[Text] as TestText
    ,[dbo].[Tests].[Date] as TestDate
    ,[dbo].[Tests].[Available] as TestAvailable
    ,[dbo].[Tests].[TimeLimit] as TestTimeLimit
FROM [dbo].[Tests]
    INNER JOIN [dbo].[Courses_Tests] ON [Courses_Tests].[Id_Test] = [Tests].[Id]
WHERE [Courses_Tests].[Id_Course] = @Id", conn);
                com.Parameters.AddWithValue("@Id", courseId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Tests get all: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    yield return new TestDTO(
                        Guid.Parse(reader["TestId"].ToString()),
                        courseId,
                        reader["TestName"].ToString(),
                        reader["TestText"].ToString(),
                        (DateTime)reader["TestDate"],
                        (bool)reader["TestAvailable"],
                        (short)reader["TestTimeLimit"],
                        0);
                }
            }
        }

        public bool Update(TestDTO test)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Tests.Update]",
                    new Dictionary<string, object> {
                    { "@Id", test.Id },
                    { "@Name", test.Name },
                    { "@Text", test.Text },
                    { "@Date", test.Date },
                    { "@Available", test.Available },
                    { "@TimeLimit", test.TimeLimit}
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("update test exception", ex);
            }
        }
    }
}
