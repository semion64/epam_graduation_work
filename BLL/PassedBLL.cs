namespace BLL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Entities;
    using Interfaces;

    public class PassedBLL : IPassedBLL
    {
        IPassedDAL dal;

        public PassedBLL(IPassedDAL dal)
        {
            this.dal = dal;
        }

        public bool Delete(Guid passedId)
        {
            return this.dal.Delete(passedId);
        }

        public PassedDTO GetById(Guid passedId)
        {
            return this.dal.GetById(passedId);
        }

        public IEnumerable<PassedDTO> GetByTest(Guid testId)
        {

            return this.dal.GetByTest(testId).ToArray();
        }

        public IEnumerable<PassedDTO> GetByUser(Guid userId)
        {
            return this.dal.GetByUser(userId).ToArray();
        }

        public PassedDTO GetNotEndPassed(Guid userId)
        {
            return this.dal.GetNotEnd(userId);
        }

        public IEnumerable<Guid> GetSelectAnswers(Guid passedId)
        {
            return this.dal.GetSelectAnswers(passedId).ToArray();
        }

        public bool SetAnswer(Guid passedId, Guid questionId, Guid answerId)
        {
            return this.dal.SetAnswer(passedId, questionId, answerId);
        }

        public bool Start(PassedDTO passed)
        {
            return this.dal.Start(passed);
        }

        public bool StopAll(Guid userId)
        {
            return this.dal.StopAll(userId);
        }
    }
}
