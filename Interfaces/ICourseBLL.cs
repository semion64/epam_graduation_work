namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using Entities;

    public interface ICourseBLL
    {
        bool Create(CourseDTO course);
        bool Delete(Guid courseId);
        bool Update(CourseDTO course);
        IEnumerable<CourseDTO> GetAll();
        CourseDTO GetById(Guid courseId);
        IEnumerable<CourseDTO> WhereUserAdmin(Guid userId);
        bool CheckCourseForAdmin(Guid course, Guid user);

        bool IsParticipant(Guid courseId, Guid userId);

        bool IsRequestParticipant(Guid courseId, Guid userId);

        bool SetParticipate(Guid courseId, Guid userId, bool setRequest, bool set = true);

        IEnumerable<CourseDTO> SelectWhereUserParticipant(Guid userId);

    }
}
