using ACDTask.Business.Abstract.UserServices;
using ACDTask.DAL.Abstract.UserRepositories;
using ACDTask.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACDTask.Business.Concrete.UserServices
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User TGetUser(string username, string password)
        {
            return _userRepository.GetUser(username, password);
        }
    }
}
