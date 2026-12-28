using BL;
using Microsoft.EntityFrameworkCore;


namespace Infastructure
{
    public class BLogDbContext : DbContext
    {
        public BLogDbContext(DbContextOptionsBuilder<BLogDbContext> optionsBuilder) : base(optionsBuilder.Options)
        {
            
        }
            
        public DbSet<Post> Posts { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            BuildTag(modelBuilder);
            BuildPost(modelBuilder);
            base.OnModelCreating(modelBuilder);
        }

        private  void BuildPost(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Post>(action =>
            {
                action.HasKey(p => p.Id);
                action.Property(p => p.Title).IsRequired().HasMaxLength(200);
                action.Property(p => p.Slug).IsRequired().HasMaxLength(256);
                action.HasIndex(p => p.Slug).IsUnique();
                action.Property(p => p.Summary).IsRequired().HasMaxLength(500);
                action.Property(p => p.Content).IsRequired();
                action.Property(p => p.IsPublished).IsRequired();
                action.Property(p => p.Created).IsRequired();
                action.Property(p => p.Updated).IsRequired();
                action.HasMany(p => p.Tags)
                .WithMany(p => p.Posts);
            });
        }

        private void BuildTag(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tag>(action =>
            {
                action.HasKey(t => t.Id);
                action.Property(t => t.Name).IsRequired().HasMaxLength(100);
                action.Property(t => t.Slug).IsRequired().HasMaxLength(256);
                action.HasIndex(t => t.Slug).IsUnique();
                action.HasMany(t => t.Posts)
                .WithMany(t => t.Tags);
            });
        }
    }


}
