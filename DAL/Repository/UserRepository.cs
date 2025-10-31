using DAL;
using DAL.Entities;
using System.Linq;

namespace DAL.Repository
{
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(QLTaiChinhContext context) : base(context) { }

        public User Login(string username, string password)
        {
            return _dbSet.FirstOrDefault(u => u.Username == username && u.Password == password);
        }
    }
}
