using Microsoft.EntityFrameworkCore;
using PapaiNoel.Data.Entities;

namespace PapaiNoel.Data
{
    public class PapaiNoelDbContext : DbContext
    {
        public PapaiNoelDbContext(DbContextOptions<PapaiNoelDbContext> options) : base(options)
        {
        }

        public DbSet<CartinhaEntity> Cartinhas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var b = modelBuilder.Entity<CartinhaEntity>();
            b.ToTable("Cartinhas");
            b.HasKey(x => x.Id);

            b.Property(x => x.Nome).IsRequired().HasMaxLength(255);
            b.Property(x => x.Rua).IsRequired().HasMaxLength(255);
            b.Property(x => x.Numero).IsRequired().HasMaxLength(50);
            b.Property(x => x.Bairro).IsRequired().HasMaxLength(100);
            b.Property(x => x.Cidade).IsRequired().HasMaxLength(100);
            b.Property(x => x.Estado).IsRequired().HasMaxLength(50);
            b.Property(x => x.Cep).IsRequired().HasMaxLength(20);
            b.Property(x => x.Idade).IsRequired();
            b.Property(x => x.TextoCarta).IsRequired().HasMaxLength(500);
        }

        internal async Task SaveChangesAsync()
        {
            await base.SaveChangesAsync();
        }
    }
}