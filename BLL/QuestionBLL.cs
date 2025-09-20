namespace BLL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Entities;
    using Interfaces;

    public class QuestionBLL : IQuestionBLL
    {
        IQuestionDAL dal;

        public QuestionBLL(IQuestionDAL dal)
        {
            this.dal = dal;
        }

        public bool Add(QuestionDTO question)
        {
            return this.dal.Create(question);
        }
        
        public bool Delete(Guid questionId)
        {
            return this.dal.Delete(questionId);
        }

        public IEnumerable<QuestionDTO> GetAllForTest(Guid testId)
        {
            return this.dal.GetAllForTest(testId).ToArray();
        }

        public QuestionDTO GetById(Guid id)
        {
            return this.dal.GetById(id);
        }

        public bool SetPosition(Guid questionId, int newPos)
        {
            throw new NotImplementedException();
        }

        public bool Update(QuestionDTO question)
        {
            return this.dal.Update(question);
        }
    }
}
