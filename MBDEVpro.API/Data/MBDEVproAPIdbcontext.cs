using MBDEVpro.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace MBDEVpro.API.Data
{
    public class MBDEVproAPIdbcontext : IdentityDbContext<IdentityUser>
    {
        //public MBDEVproAPIdbcontext(DbContextOptions<MBDEVproAPIdbcontext> options) : base(options)
        //{
        //}

        public MBDEVproAPIdbcontext(DbContextOptions options) : base(options)
        {
        }

        //public DbSet<UserRole> UserRoles { get; set; }
        //public DbSet<Register> Registers { get; set; }
    }




}
