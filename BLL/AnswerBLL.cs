namespace BLL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Entities;
    using Interfaces;

    public class AnswerBLL : IAnswerBLL
    {
        IAnswerDAL dal;

        public AnswerBLL(IAnswerDAL dal)
        {
            this.dal = dal;
        }

        public bool Add(AnswerDTO answer)
        {
            return this.dal.Add(answer);
        }

        public bool Delete(Guid answerId)
        {
            return this.dal.Delete(answerId);
        }

        public IEnumerable<AnswerDTO> GetAllForQuestion(Guid questionId)
        {
            return this.dal.GetAllForQuestion(questionId).ToArray();
        }

        public AnswerDTO GetById(Guid id)
        {
            return this.GetById(id);
        }

        public bool Update(AnswerDTO answer)
        {
            return this.dal.Update(answer);
        }
    }
}
