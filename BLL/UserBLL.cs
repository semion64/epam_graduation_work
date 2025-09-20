namespace BLL
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    using Entities;
    using Interfaces;
    using System.Security.Cryptography;

    public class UserBLL : IUserBLL
    {
        public const int MinYear = 1901;

        private IUserDAL userDal;

        public UserBLL(IUserDAL userDal)
        {
            this.userDal = userDal;
        }

        public bool Add(UserDTO user)
        {
            if (user == null)
            {
                throw new BLLArgumentException("userDTO is null", new NullReferenceException());
            }

            return this.userDal.Add(user);
        }

        public bool RegistUser(UserDTO user, string login, string password, Roles role)
        {
            if (user == null)
            {
                throw new BLLArgumentException("userDTO is null", new NullReferenceException());
            }

            if (login.Length < 1)
            {
                throw new BLLTooShortException("login");
            }

            if (password.Length < 5)
            {
                throw new BLLTooShortException("pass");
            }

            if (this.GetByLogin(login) != null)
            {
                throw new BLLAlreadyExistsException("login");
            }

            byte[] hash = null;
            using (var sha = SHA1.Create())
            {
                hash = sha.ComputeHash(Helper.GetBytes(password));
            }

            user.UserLogin = new UserLogin(login, hash);

            this.userDal.SetRole(user.Id, (byte)role);
            return this.userDal.Add(user);
        }

        public bool Delete(Guid id)
        {
            try
            {
                return this.userDal.Delete(id);
            }
            catch
            {
                // LOG
            }

            return false;
        }

        public IEnumerable<UserDTO> GetAll()
        {
            return this.userDal.GetAll().ToArray();
        }

        public UserDTO GetById(Guid id)
        {
            return this.userDal.GetById(id);
        }

        public bool Update(UserDTO user)
        {
            return this.userDal.Update(user);
        }

        public UserDTO GetByLogin(string login)
        {
            return this.userDal.GetByLogin(login);
        }

        public bool LogIn(string login, string passowrd)
        {
            if (login.Equals(string.Empty) || passowrd.Equals(string.Empty))
            {
                return false;
            }

            var user = this.GetByLogin(login);
            if (user==null || user.UserLogin == null)
            {
                return false;
            }

            byte[] hash = null;
            using (var sha = SHA1.Create())
            {
                hash = sha.ComputeHash(Helper.GetBytes(passowrd));
            }

            if (user.UserLogin.Check(login, hash))
            {
                return true;
            }

            return false;
        }

        public bool LogOut()
        {
            return true;
        }

        public IEnumerable<Roles> GetRoles(Guid userId)
        {
            var roles = new List<Roles>();
            foreach (var item in this.userDal.GetRoles(userId))
            {
                try
                {
                    roles.Add((Roles)Enum.Parse(typeof(Roles), item));
                }
                catch (Exception ex)
                {
                    throw new BLLCastException(string.Format("Couldn't cast {0} to {1}", item, typeof(Roles)), ex);
                }
            }

            return roles; 
        }

        public bool SetRole(Guid userId, Roles role)
        {
            return this.userDal.SetRole(userId, (byte)role);
        }

        public bool RemoveRole(Guid userId, Roles role)
        {
            return this.userDal.RemoveRole(userId, (byte)role);
        }
    }
}