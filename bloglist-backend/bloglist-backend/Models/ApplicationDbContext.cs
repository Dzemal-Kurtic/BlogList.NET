using Microsoft.EntityFrameworkCore;

namespace bloglist_backend.Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Blog>()
                .HasMany(x => x.Tags)
                .WithMany(y => y.Blogs);

            modelBuilder.Entity<Tag>()
                .HasIndex(x => x.Name)
                .IsUnique();

            modelBuilder.Entity<Tag>()
                .Property(x => x.Name)
                .HasMaxLength(50);

            modelBuilder.Entity<Comment>()
                .HasOne(x => x.Blog)
                .WithMany(y => y.Comments)
                .HasForeignKey(x => x.BlogId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
