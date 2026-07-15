using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
 
        internal interface IUserRepository
        {
            Task<User> GetByUsernameAsync(string username);
            Task<int> AddAsync(User user);
        }
    }

