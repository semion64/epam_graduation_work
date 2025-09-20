namespace Entities
{
    using System;

    public class UserLogin
    {
        private byte[] password;

        public UserLogin(string login, byte[] password)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                throw new EntityBadArgumentException("login", typeof(UserLogin), new ArgumentNullException());
            }

            if(password == null)
            {
                throw new EntityBadArgumentException("password", typeof(UserLogin), new ArgumentNullException());
            }

            this.Login = login;
            this.password = password;
        }

        public Guid Id { get; set; }

        public string Login { get; private set; }

        public bool Check(string login, byte[] password)
        {
            if (this.Login == login)
            {
                if (this.password.Length == password.Length)
                {
                    for (int i = 0; i < password.Length; i++)
                    {
                        if (password[i] != this.password[i])
                        {
                            return false;
                        }
                    }

                    return true;
                }
            }

            return false;
        }

        public byte[] GetPassword()
        {
            return this.password;
        }
    }
}
