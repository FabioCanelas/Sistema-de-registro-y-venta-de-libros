using System.Data.Entity;
using System.Collections.Generic;

namespace A3.Models
{
    public class LibroContext : DbContext
    {
        public LibroContext() : base("DefaultConnection")
        {
            // ✅ CAMBIAR: Solo crear si no existe, no recrear constantemente
            Database.SetInitializer(new CreateDatabaseIfNotExists<LibroContext>());
        }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Venta> Ventas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Venta>()
                .HasRequired(v => v.Libro)
                .WithMany(l => l.Ventas)
                .HasForeignKey(v => v.LibroId);

            base.OnModelCreating(modelBuilder);
        }
    }
}