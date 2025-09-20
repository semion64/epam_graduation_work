namespace Entities
{
    using System;

    public class CourseDTO
    {
        public enum Roles : byte {
            None,
            Admin,
            SuperAdmin
        }

        public CourseDTO(
            Guid id,
            string name,
            DateTime date, 
            Guid? userId,
            string text = "",
            bool isPublic = true,
            ImageEntity image = null)
        {
            if (id == null)
            {
                throw new EntityBadArgumentException("id", typeof(CourseDTO), new ArgumentNullException());
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new EntityBadArgumentException("name", typeof(CourseDTO), new ArgumentNullException());
            }

            this.Id = id;
            this.Name = name;
            this.Text = text;
            this.IsPublic = isPublic;
            this.Image = image;
            this.Date = date;
            this.UserId = userId;
        }

        public DateTime Date { get; set; }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid? UserId { get; set; }

        public ImageEntity Image { get; set; }

        public string Text { get; set; }

        public bool IsPublic { get; set; }
    }
}