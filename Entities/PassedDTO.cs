namespace Entities
{
    using System;

    enum PassedEntity {
        None,
        User,
        Test,
        Course,
        Passed
    }

    public class PassedDTO
    {
        public PassedDTO(Guid id, Guid userId, Guid testId, DateTime timeStart, DateTime? timeEnd)
        {
            if (timeStart > timeEnd)
            {
                throw new EntityBadArgumentException("time start less than timeEnd", typeof(PassedDTO));
            }

            this.Id = id;
            this.UserId = userId;
            this.TestId = testId;
            this.TimeStart = timeStart;
            this.TimeEnd = timeEnd;
        }

        public Guid Id { get; set; }

        public Guid TestId { get; set; }

        public DateTime? TimeEnd { get; set; }

        public DateTime TimeStart { get; set; }

        public Guid UserId { get; set; }
    }
}
