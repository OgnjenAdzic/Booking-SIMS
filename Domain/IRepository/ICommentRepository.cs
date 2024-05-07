using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.IRepository
{
    public interface ICommentRepository
    {
        List<Comment> GetAll();
        Comment Save(Comment comment);
        int NextId();
        void Delete(Comment comment);
        Comment Update(Comment comment);
        List<Comment> GetByUser(User user);
    }
}
