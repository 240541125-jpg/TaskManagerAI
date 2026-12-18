using System.IO;
using Microsoft.EntityFrameworkCore;

namespace TaskManagerAI
{
    public class AppDbContext : DbContext
    {
        public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
        public DbSet<Proje> Projeler => Set<Proje>();
        public DbSet<Gorev> Gorevler => Set<Gorev>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var yol = Path.Combine(AppContext.BaseDirectory, "taskmanager.db");
            options.UseSqlite($"Data Source={yol}");
        }
    }
}