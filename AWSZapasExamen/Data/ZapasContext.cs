using AWSZapasExamen.Models;
using Microsoft.EntityFrameworkCore;

namespace AWSZapasExamen.Data
{
    public class ZapasContext : DbContext
    {
        public ZapasContext(DbContextOptions<ZapasContext> opt) : base(opt)
        {

        }

        public DbSet<Zapatilla> Zapatillas { get; set; }
    }
}
