namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using Entities;

    public interface IAnswerBLL
    {
        bool Add(AnswerDTO answer);
        bool Delete(Guid answerId);
        bool Update(AnswerDTO answer);
        AnswerDTO GetById(Guid id);
        IEnumerable<AnswerDTO> GetAllForQuestion(Guid questionId);
    }
}
