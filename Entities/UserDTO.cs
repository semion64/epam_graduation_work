namespace Entities
{
    using System;

    public enum Roles
    {
        None,
        User,
        Admin,
        SuperAdmin
    }

    public class UserDTO
    {
        public UserDTO(string name, string secondName, DateTime birthDate, ImageEntity image = null, UserLogin userLogin = null) : this(Guid.NewGuid(), name, secondName, birthDate, image, userLogin)
        {
        }

        public UserDTO(Guid id, string name, string secondName, DateTime birthDate, ImageEntity image = null, UserLogin userLogin = null)
        {
            if (id == null)
            {
                throw new EntityBadArgumentException("id", typeof(UserDTO), new ArgumentNullException());
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new EntityBadArgumentException("name", typeof(UserDTO), new ArgumentNullException());
            }

            if (string.IsNullOrWhiteSpace(secondName))
            {
                throw new EntityBadArgumentException("second name", typeof(UserDTO), new ArgumentNullException());
            }

            //if (birthDate.Year < 1900)
            //{
            //    throw new EntityBadArgumentException("year", typeof(UserDTO), new ArgumentNullException());
            //}

            this.Id = id;
            this.Name = name;
            this.SecondName = secondName;
            this.BirthDate = birthDate;
            this.Image = image;
            this.UserLogin = userLogin;
        }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string SecondName { get; set; }

        public DateTime BirthDate { get; set; }

        public ImageEntity Image { get; set; }

        public int Age
        {
            get
            {
                return new DateTime((DateTime.Now - this.BirthDate).Ticks).Year - 1;
            }
        }

        public UserLogin UserLogin { get; set; }

        public override string ToString()
        {
            return string.Format("{0} {1}", this.Name, this.SecondName);
        }
    }
}
