namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Entities;

    public interface IQuestionBLL
    {
        bool Add(QuestionDTO question);
        bool Delete(Guid questionId);
        bool Update(QuestionDTO question);
        bool SetPosition(Guid questionId, int newPos);
        QuestionDTO GetById(Guid id);
        IEnumerable<QuestionDTO> GetAllForTest(Guid testId);
    }
}
