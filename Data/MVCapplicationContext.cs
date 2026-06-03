using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVCapplication.Models;

namespace MVCapplication.Data
{
    public class MVCapplicationContext : DbContext
    {
        public MVCapplicationContext (DbContextOptions<MVCapplicationContext> options)
            : base(options)
        {
        }

        public DbSet<MVCapplication.Models.Movie> Movie { get; set; }
    }
}
