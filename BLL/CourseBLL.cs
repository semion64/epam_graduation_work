namespace BLL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Interfaces;
    using Entities;
    using DBDAL;

    public class CourseBLL : ICourseBLL
    {
        ICourseDAL courseDal;

        public CourseBLL(ICourseDAL courseDal)
        {
            this.courseDal = courseDal;
        }

        public bool Create(CourseDTO course)
        {
            if (course == null)
            {
                throw new BLLArgumentException("create course: course is null", new ArgumentNullException());
            }

            return this.courseDal.Create(course);
        }

        public IEnumerable<CourseDTO> WhereUserAdmin(Guid userId)
        {
            return this.courseDal.SelectByUserId(userId, true).ToArray();
        }

        public bool CheckCourseForAdmin(Guid course, Guid user)
        {
            return this.courseDal.GetById(course).UserId == user;
        }

        public bool Delete(Guid courseId)
        {
            return this.courseDal.Delete(courseId);
        }

        public IEnumerable<CourseDTO> GetAll()
        {
            return this.courseDal.GetAll().ToArray();
        }

        public CourseDTO GetById(Guid courseId)
        {
            return this.courseDal.GetById(courseId);
        }

        public bool Update(CourseDTO course)
        {
            return this.courseDal.Update(course);
        }

        public bool IsParticipant(Guid courseId, Guid userId)
        {
            foreach (var item in this.courseDal.SelectParticipants(courseId))
            {
                if (item.Id == userId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsRequestParticipant(Guid courseId, Guid userId)
        {
            foreach (var item in this.courseDal.SelectParticipants(courseId, true))
            {
                if (item.Id == userId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool SetParticipate(Guid courseId, Guid userId, bool request, bool set = true)
        {
            return set ? this.courseDal.AddParticipate(courseId, userId, request) :  this.courseDal.DeleteParticipate(courseId, userId, request);
        }

        public IEnumerable<CourseDTO> SelectWhereUserParticipant(Guid userId)
        {
            return this.courseDal.SelectByUserId(userId, false).ToArray();
        }
    }
}
