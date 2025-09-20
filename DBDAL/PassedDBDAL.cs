
namespace DBDAL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    using Interfaces;
    using Entities;
    using DALException;
    using System.Data.SqlClient;

    public class PassedDBDAL : IPassedDAL
    {
        private string connString;

        public PassedDBDAL(string connString)
        {
            if (connString.Length < 5)
            {
                throw new DALInitializingException("invalid connString passed DBDAL");
            }

            this.connString = connString;
        }

        public bool Delete(Guid answerId)
        {
            try
            {
                return DBAct.StoredProcedureExe(
                    this.connString,
                    "[dbo].[Answers.Delete]", 
                    new Dictionary<string, object> { { "@Id", answerId } });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create answer exception", ex);
            }
        }

        public PassedDTO GetById(Guid passedId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Passed].[Id] as PassedId
    ,[dbo].[Passed].[Id_User] as UserId
    ,[dbo].[Passed].[TimeStart] as TimeStart
    ,[dbo].[Passed].[TimeEnd] as TimeEnd
    ,[dbo].[Passed].[Id_Test] as TestId
FROM [dbo].[Passed]
WHERE [dbo].[Passed].[Id] = @Id", conn);
                com.Parameters.AddWithValue("@Id", passedId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Passed get by id: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    return new PassedDTO(
                        Guid.Parse(reader["PassedId"].ToString()),
                        Guid.Parse(reader["UserId"].ToString()),
                        Guid.Parse(reader["TestId"].ToString()),
                        (DateTime)(reader["TimeStart"]),
                        reader["TimeEnd"] != DBNull.Value ? (DateTime?)reader["TimeEnd"] : null);
                }
            }

            return null;
        }

        public IEnumerable<PassedDTO> GetByTest(Guid testId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<PassedDTO> GetByUser(Guid userId)
        {
            throw new NotImplementedException();
        }

        public PassedDTO GetNotEnd(Guid userId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Passed].[Id] as PassedId
    ,[dbo].[Passed].[Id_User] as UserId
    ,[dbo].[Passed].[TimeStart] as TimeStart
    ,[dbo].[Passed].[Id_Test] as TestId
    ,[dbo].[Passed].[TimeEnd] as TimeEnd
FROM [dbo].[Passed]
WHERE [dbo].[Passed].[Id_User] = @Id AND [Passed].[TimeEnd] IS NULL", conn);
                com.Parameters.AddWithValue("@Id", userId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Passed get not end: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    return new PassedDTO(
                        Guid.Parse(reader["PassedId"].ToString()),
                        Guid.Parse(reader["UserId"].ToString()),
                        Guid.Parse(reader["TestId"].ToString()),
                        (DateTime)(reader["TimeStart"]),
                        reader["TimeEnd"] != DBNull.Value ? (DateTime?)reader["TimeEnd"] : null);
                }
            }

            return null;
        }

        public IEnumerable<Guid> GetSelectAnswers(Guid passedId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Passed_Answers].[Id_Answer] as AnswerId
FROM [dbo].[Passed_Answers]
WHERE [dbo].[Passed_Answers].[Id_Passed] = @Id", conn);
                com.Parameters.AddWithValue("@Id", passedId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Passed get by id: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    yield return Guid.Parse(reader["AnswerId"].ToString());
                }
            }
        }

        public bool SetAnswer(Guid passedId, Guid questionId, Guid answerId)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Passed_Answers.Set]",
                    new Dictionary<string, object> {
                    { "@PassedId", passedId },
                    { "@QuestionId", questionId },
                    { "@AnswerId", answerId }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create answer exception", ex);
            }
        }

        public bool Start(PassedDTO passed)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Passed.Start]",
                    new Dictionary<string, object> {
                    { "@Id", passed.Id },
                    { "@TestId", passed.TestId },
                    { "@UserId", passed.UserId },
                    { "@TimeStart", passed.TimeStart }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create answer exception", ex);
            }
        }

        public bool StopAll(Guid userId)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Passed.Stop]",
                    new Dictionary<string, object> {
                    { "@Id", userId },
                    { "@TimeEnd", DateTime.Now}
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create answer exception", ex);
            }
        }
    }
}
