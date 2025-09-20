namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using Entities;

    public interface ICourseDAL
    {
        bool Create(CourseDTO course);

        bool Update(CourseDTO course);

        CourseDTO GetById(Guid courseId);

        IEnumerable<CourseDTO> GetAll();

        bool Delete(Guid courseId);

        IEnumerable<CourseDTO> SelectByUserId(Guid userId, bool whereAdmin = false);

        IEnumerable<UserDTO> SelectParticipants(Guid courseId, bool requestParticipants = false);

        bool AddParticipate(Guid courseId, Guid userId, bool request);

        bool DeleteParticipate(Guid courseId, Guid userId, bool request);
    }
}
