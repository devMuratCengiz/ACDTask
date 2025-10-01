using ACDTask.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACDTask.DAL.Abstract.UserRepositories
{
    public interface IUserRepository
    {
        User GetUser(string username, string password);
    }
}
