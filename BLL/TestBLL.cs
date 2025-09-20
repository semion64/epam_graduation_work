namespace BLL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Interfaces;
    using Entities;

    public class TestBLL : ITestBLL
    {
        ITestDAL dal;

        public TestBLL(ITestDAL dal)
        {
            this.dal = dal;
        }

        public bool Create(TestDTO test, Guid courseId)
        {
            if (test == null)
            {
                throw new BLLArgumentException("create course: course is null", new ArgumentNullException());
            }

            return this.dal.Create(test);
        }

        public bool Delete(Guid testId)
        {
            return this.dal.Delete(testId);
        }

        public IEnumerable<TestDTO> GetAll()
        {
            return this.dal.GetAll().ToArray();
        }

        public IEnumerable<TestDTO> GetByCourse(Guid courseId)
        {
            return this.dal.GetByCourse(courseId).ToArray();
        }

        public TestDTO GetById(Guid testId)
        {
            return this.dal.GetById(testId);
        }

        public bool Update(TestDTO test)
        {
            return this.dal.Update(test);
        }
    }
}