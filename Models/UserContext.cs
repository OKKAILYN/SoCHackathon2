using Microsoft.EntityFrameworkCore;
using SoCHackathon.Models;

namespace SoCHackathon2.Models
{
    public class UserContext: DbContext
    {
        public UserContext(DbContextOptions<UserContext> options)
            : base(options) { }

        public DbSet<User> tblUser { get; set; }

    }

}
