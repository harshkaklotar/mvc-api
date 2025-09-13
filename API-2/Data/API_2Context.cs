using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using API_2.Models;

namespace API_2.Data
{
    public class API_2Context : DbContext
    {
        public API_2Context (DbContextOptions<API_2Context> options)
            : base(options)
        {
        }

        public DbSet<API_2.Models.User> User { get; set; } = default!;
    }
}
