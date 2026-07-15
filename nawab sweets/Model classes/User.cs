using System;

namespace nawab_sweets.Model_classes
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public Role Role { get; set; }
        public User() {}

        public User( string username, string passwordHash, Role role)
        {
          
            Username = username;
            PasswordHash = passwordHash;
            Role = role;
        }
    }
    public enum Role
    {
        Admin,
        Manager
    }
}
