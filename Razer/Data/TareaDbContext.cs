using Microsoft.EntityFrameworkCore;
using Razer.Models;
namespace Razer.Data
{
    public class TareaDbContext : DbContext
    {
        public TareaDbContext(DbContextOptions<TareaDbContext>options): base(options) 
        {
        }
        public DbSet<Tarea> Tareas { get; set; }
        protected TareaDbContext() 
        {
        }
    }
}
