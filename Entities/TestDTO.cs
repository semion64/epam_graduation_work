using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class TestDTO
    {
        public TestDTO(Guid id, Guid courseId, string name, string text, DateTime date, bool available, short timeLimit = 0, int numQuestions = 0)
        {
            if (id == null)
            {
                throw new EntityBadArgumentException("id", typeof(CourseDTO), new ArgumentNullException());
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new EntityBadArgumentException("name", typeof(CourseDTO), new ArgumentNullException());
            }


            if (numQuestions < 0)
            {
                throw new EntityBadArgumentException("numQuestions", typeof(CourseDTO), new ArgumentOutOfRangeException());
            }

            this.Id = id;
            this.Name = name;
            this.Text = text;
            this.NumQuestions = numQuestions;
            this.TimeLimit = timeLimit;
            this.Available = available;
            this.Date = date;
            this.CourseId = courseId;
        }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid UserId { get; set; }

        public int NumQuestions { get; set; }

        public short TimeLimit { get; set; }

        public string Text { get; set; }

        public bool Available { get; set; }

        public DateTime Date { get;  set; }

        public Guid CourseId { get;  set; }
    }
}