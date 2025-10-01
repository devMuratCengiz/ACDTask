using ACDTask.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACDTask.Business.Abstract.UserServices
{
    public interface IUserService
    {
        User TGetUser(string username, string password);
    }
}
