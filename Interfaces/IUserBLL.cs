namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Entities;

    public interface IUserBLL
    {
        bool Add(UserDTO user);

        bool Update(UserDTO user);

        bool Delete(Guid id);

        IEnumerable<UserDTO> GetAll();

        UserDTO GetById(Guid id);

        UserDTO GetByLogin(string login);

        bool RegistUser(UserDTO user, string login, string password, Roles role);

        bool LogIn(string user, string passowrd);

        bool LogOut();

        IEnumerable<Roles> GetRoles(Guid userId);

        bool SetRole(Guid userId, Roles role);

        bool RemoveRole(Guid userId, Roles role);
    }
}
