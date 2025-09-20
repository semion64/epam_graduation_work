namespace Interfaces
{
    using System;
    using System.Collections.Generic;
    using Entities;

    public interface IUserDAL
    {
        bool Add(UserDTO user);

        bool Update(UserDTO user);

        bool Delete(Guid id);

        IEnumerable<UserDTO> GetAll();

        UserDTO GetById(Guid id);

        UserDTO GetByLogin(string login);

        IEnumerable<string> GetRoles(Guid userId);

        bool SetRole(Guid userId, byte role);

        bool RemoveRole(Guid userId, byte role);
    }
}