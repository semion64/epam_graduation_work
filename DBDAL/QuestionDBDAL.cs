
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

    public class QuestionDBDAL : IQuestionDAL
    {
        private string connString;

        public QuestionDBDAL(string connString)
        {
            if (connString.Length < 5)
            {
                throw new DALInitializingException("invalid connString Question DBDAL");
            }

            this.connString = connString;
        }

        public bool Create(QuestionDTO question)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Questions.Create]",
                    new Dictionary<string, object> {
                    { "@Id", question.Id },
                    { "@TestId", question.TestId },
                    { "@Text", question.Text },
                    { "@Type", question.Type },
                    { "@Weight", question.Weight},
                    { "@Image", question.Image != null ? question.Image.Id.ToString() : "" },
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create quest exception", ex);
            }
        }

        public bool Delete(Guid questionId)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Questions.Delete]",
                    new Dictionary<string, object> {
                    { "@Id", questionId }
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("delete quest exception", ex);
            }
        }

        public IEnumerable<QuestionDTO> GetAllForTest(Guid testId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Questions].[Id] as QuestionId
    ,[dbo].[Questions].[Text] as QuestionText
    ,[dbo].[Questions].[Weight] as QuestionWeight
    ,[dbo].[Questions].[Answer_type] as QuestionType
    ,[dbo].[Questions].[Image] as QuestionImage
    ,[dbo].[Tests_Questions].[Number] as QuestionNumber
FROM [dbo].[Questions]
    INNER JOIN [dbo].[Tests_Questions] ON [Tests_Questions].[Id_Question] = [Questions].[Id]
WHERE [dbo].[Tests_Questions].[Id_Test] = @TestId 
ORDER BY [dbo].[Tests_Questions].[Number] DESC", conn);
                com.Parameters.AddWithValue("@TestId", testId);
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
                    yield return new QuestionDTO(
                        Guid.Parse(reader["QuestionId"].ToString()),
                        testId,
                        reader["QuestionText"].ToString(),
                        (byte)reader["QuestionType"],
                        (int)reader["QuestionNumber"],
                        (byte)reader["QuestionWeight"],
                        DBAct.GetImageOnlyId(reader["QuestionImage"]));
                }
            }
        }

        public QuestionDTO GetById(Guid questionId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Questions].[Id] as QuestionId
    ,[dbo].[Questions].[Text] as QuestionText
    ,[dbo].[Questions].[Weight] as QuestionWeight
    ,[dbo].[Questions].[Answer_type] as QuestionType
    ,[dbo].[Questions].[Image] as QuestionImage
    ,[dbo].[Tests_Questions].[Number] as QuestionNumber
    ,[dbo].[Tests_Questions].[Id_Test] as TestId
FROM [dbo].[Questions]
    INNER JOIN [dbo].[Tests_Questions] ON [Tests_Questions].[Id_Question] = [Questions].[Id]
WHERE [dbo].[Questions].[Id_Question] = @TestId", conn);
                com.Parameters.AddWithValue("@TestId", questionId);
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
                    return new QuestionDTO(
                        Guid.Parse(reader["QuestionId"].ToString()),
                         Guid.Parse(reader["TestId"].ToString()),
                        reader["QuestionText"].ToString(),
                        (byte)reader["QuestionType"],
                        (int)reader["QuestionNumber"],
                        (byte)reader["QuestionWeight"],
                        DBAct.GetImageOnlyId(reader["QuestionImage"]));
                }
            }

            return null;
        }

        public bool Update(QuestionDTO question)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Questions.Update]",
                    new Dictionary<string, object> {
                    { "@Id", question.Id },
                    { "@TestId", question.TestId },
                    { "@Text", question.Text },
                    { "@Type", question.Type },
                    { "@Weight", question.Weight},
                    { "@Image", question.Image != null ? question.Image.Id.ToString() : "" },
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("update quest exception", ex);
            }
        }
    }
}
