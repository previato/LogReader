using System;
using System.IO;
using Microsoft.EntityFrameworkCore;

namespace LogReader.Data
{
    internal sealed class LogReaderDbContext : DbContext
    {
        public DbSet<DirectoryServiceMapping> DirectoryServiceMappings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LogReader");
            Directory.CreateDirectory(appDataDir);
            var dbPath = Path.Combine(appDataDir, "logreader.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DirectoryServiceMapping>(entity =>
            {
                entity.HasIndex(e => e.DirectoryPath).IsUnique();
            });
        }
    }
}
