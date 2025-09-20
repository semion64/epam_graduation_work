namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using Entities;

    public interface IQuestionDAL
    {
        bool Create(QuestionDTO question);
        bool Update(QuestionDTO question);
        QuestionDTO GetById(Guid questionId);
        IEnumerable<QuestionDTO> GetAllForTest(Guid testId);
        bool Delete(Guid questionId);
    }
}
