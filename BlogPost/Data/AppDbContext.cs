using BlogPost.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogPost.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(//Data Seeding for Category Table
                new Category { Id = 1, Name = "Technology" },
                new Category { Id = 2, Name = "Health" },
                new Category { Id = 3, Name = "Life Style" }
                );
            modelBuilder.Entity<Post>().HasData(
                new Post { 
                Id = 1,
                Title = "Tech Post 1",
                Author = "Junai W.K",
                Content = "This is the content for Tech Post 1",
                PublishDate = new DateTime(2023,1,1),//static date
                CategoryId = 1,
                FeatureImagePath = "/images/tech1.jpg"
                },
                new Post
                {
                    Id = 2,
                    Title = "Health Post 1",
                    Author = "Junai W.K",
                    Content = "This is the content for Health Post 1",
                    PublishDate = new DateTime(2023, 2, 1),//static date
                    CategoryId = 2,
                    FeatureImagePath = "/images/health1.jpg"
                },
                new Post
                {
                    Id = 3,
                    Title = "Life Style Post 1",
                    Author = "Junai W.K",
                    Content = "This is the content for Life Style Post 1",
                    PublishDate = new DateTime(2023, 3, 1),
                    CategoryId = 3,
                    FeatureImagePath = "/images/lifestyle1.jpg"
                }

                );
        }
    }
}
