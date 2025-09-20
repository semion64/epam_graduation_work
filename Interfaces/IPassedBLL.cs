namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using Entities;

    public interface IPassedBLL
    {
        bool SetAnswer(Guid passedId, Guid questionId, Guid answerId);

        bool Delete(Guid passedId);

        bool Start(PassedDTO passed);

        bool StopAll(Guid userId);

        PassedDTO GetNotEndPassed(Guid userId);

        PassedDTO GetById(Guid passedId);

        IEnumerable<PassedDTO> GetByUser(Guid userId);

        IEnumerable<PassedDTO> GetByTest(Guid testId);

        IEnumerable<Guid> GetSelectAnswers(Guid passedId);
    }
}
