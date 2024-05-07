using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        User Update(User user);
        User GetById(int id);
    }
}
