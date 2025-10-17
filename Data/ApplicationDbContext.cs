using CandidateSelection.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CandidateSelection.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<CandidateData> CandidateDatas { get; set; }
        public DbSet<SocialNetwork> SocialNetworks { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Check> Checks { get; set; }
        public DbSet<CheckEvent> CheckEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CandidateData>()
                .HasMany(cd => cd.SocialNetworks)
                .WithOne(sn => sn.CandidateData)
                .HasForeignKey(sn => sn.CandidateDataId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Check>()
                .HasMany(c => c.Events)
                .WithOne(e => e.Check)
                .HasForeignKey(e => e.CheckId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
