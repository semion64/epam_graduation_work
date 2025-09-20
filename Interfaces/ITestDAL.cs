namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using Entities;

    public interface ITestDAL
    {
        bool Create(TestDTO test);

        bool Update(TestDTO test);

        TestDTO GetById(Guid testId);

        IEnumerable<TestDTO> GetAll();

        bool Delete(Guid testId);

        IEnumerable<TestDTO> GetByCourse(Guid courseId);
    }
}