using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface ITestBLL
    {
        bool Create(TestDTO test, Guid courseId);

        bool Delete(Guid testId);

        bool Update(TestDTO test);

        IEnumerable<TestDTO> GetAll();

        TestDTO GetById(Guid sestId);

        IEnumerable<TestDTO> GetByCourse(Guid courseId);
    }
}
