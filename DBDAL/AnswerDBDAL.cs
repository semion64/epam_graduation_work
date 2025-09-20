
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

    public class AnswerDBDAL : IAnswerDAL
    {
        private string connString;

        public AnswerDBDAL(string connString)
        {
            if (connString.Length < 5)
            {
                throw new DALInitializingException("invalid connString Question DBDAL");
            }

            this.connString = connString;
        }

        public bool Add(AnswerDTO answer)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Answers.Create]",
                    new Dictionary<string, object> {
                    { "@Id", answer.Id },
                    { "@QuestionId", answer.QuestionId },
                    { "@Text", answer.Text },
                    { "@IsCorrect", answer.IsCorrect },
                    { "@Image", answer.Image != null ? answer.Image.Id.ToString() : "" },
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create answer exception", ex);
            }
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

        public IEnumerable<AnswerDTO> GetAllForQuestion(Guid questionId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Answers].[Id] as AnswerId
    ,[dbo].[Answers].[Text] as AnswerText
    ,[dbo].[Answers].[IsCorrect] as AnswerIsCorrect
    ,[dbo].[Answers].[Image] as AnswerImage
    ,[dbo].[Questions_Answers].[Number] as AnswerNumber
FROM [dbo].[Answers]
    INNER JOIN [dbo].[Questions_Answers] ON [Questions_Answers].[Id_Answer] = [Answers].[Id]
WHERE [dbo].[Questions_Answers].[Id_Question] = @QuestionId
ORDER BY [dbo].[Questions_Answers].[Number] DESC", conn);
                com.Parameters.AddWithValue("@QuestionId", questionId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Answers get all: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    yield return new AnswerDTO(
                        Guid.Parse(reader["AnswerId"].ToString()),
                        questionId,
                        reader["AnswerText"].ToString(),
                        (bool)reader["AnswerIsCorrect"],
                        (int)reader["AnswerNumber"],
                        DBAct.GetImageOnlyId(reader["AnswerImage"]));
                }
            }
        }

        public AnswerDTO GetById(Guid answerId)
        {
            using (SqlConnection conn = new SqlConnection(this.connString))
            {
                SqlCommand com = new SqlCommand(@"
SELECT [dbo].[Answers].[Id] as AnswerId
    ,[dbo].[Answers].[Text] as AnswerText
    ,[dbo].[Answers].[IsCorrect] as AnswerIsCorrect
    ,[dbo].[Answers].[Image] as AnswerImage
    ,[dbo].[Questions_Answers].[Number] as AnswerNumber
    ,[dbo].[Questions_Answers].[Id_Question] as QuestionId
FROM [dbo].[Answers]
    INNER JOIN [dbo].[Questions_Answers] ON [Questions_Answers].[Id_Answer] = [Answers].[Id]
WHERE [dbo].[Answers].[Id] = @AnswerId", conn);
                com.Parameters.AddWithValue("@AnswerId", answerId);
                SqlDataReader reader = null;
                try
                {
                    conn.Open();
                    reader = com.ExecuteReader();
                }
                catch (Exception ex)
                {
                    throw new DALInputException("Answers get all: couldn't connect or read from db", ex);
                }

                while (reader.Read())
                {
                    return new AnswerDTO(
                        Guid.Parse(reader["AnswerId"].ToString()),
                        Guid.Parse(reader["QuestionId"].ToString()),
                        reader["AnswerText"].ToString(),
                        (bool)reader["AnswerIsCorrect"],
                        (int)reader["AnswerNumber"],
                        DBAct.GetImageOnlyId(reader["AnswerImage"]));
                }
            }

            return null;
        }

        public bool Update(AnswerDTO answer)
        {
            try
            {
                return DBAct.StoredProcedureExe(this.connString,
                    "[dbo].[Answers.Update]",
                    new Dictionary<string, object> {
                    { "@Id", answer.Id },
                    { "@Text", answer.Text },
                    { "@IsCorrect", answer.IsCorrect },
                    { "@Image", answer.Image != null ? answer.Image.Id.ToString() : "" },
                });
            }
            catch (Exception ex)
            {
                throw new DALOutputException("create answer exception", ex);
            }
        }
    }
}
