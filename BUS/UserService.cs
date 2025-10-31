using DAL;
using DAL.Entities;
using System;
using System.Linq;

namespace BUS
{
    public class UserService
    {
        private readonly QLTaiChinhContext _context = new QLTaiChinhContext();

        // Đăng nhập
        public bool Login(string username, string password)
        {
            return _context.Users.Any(u => u.Username == username && u.Password == password);
        }

        // Đăng ký tài khoản mới
        public bool Register(User user)
        {
            // Kiểm tra trùng tên đăng nhập
            if (_context.Users.Any(u => u.Username == user.Username))
                return false;

            // Nếu không có số điện thoại (vì form không dùng Phone), gán chuỗi rỗng
            if (string.IsNullOrEmpty(user.Phone))
                user.Phone = "";

            _context.Users.Add(user);
            _context.SaveChanges();
            return true;
        }

        // Lấy tên người dùng theo username
        public string GetName(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username)?.Name;
        }

        // Đổi mật khẩu (nếu bạn cần sau này)
        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == oldPassword);
            if (user == null) return false;

            user.Password = newPassword;
            _context.SaveChanges();
            return true;
        }
    }
}
