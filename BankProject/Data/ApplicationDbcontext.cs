using FurShield.Data;
using FurShield.Models;
using FurShield.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Contacts> Contacts { get; set; }
    public DbSet<Message> Messages { get; set; }

    public DbSet<Pet> Pets { get; set; }
    public DbSet<PetImage> PetImages { get; set; }

    public DbSet<PetHealthRecord> PetHealthRecords { get; set; }

    public DbSet<Illness> Illnesses { get; set; }
    public DbSet<Allergy> Allergies { get; set; }
    public DbSet<Vaccination> Vaccinations { get; set; }
    public DbSet<TreatmentHistory> TreatmentHistories { get; set; }

    public DbSet<PetDocument> PetDocuments { get; set; }
    public DbSet<PetInsurance> PetInsurances { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<AdoptablePet> AdoptablePets { get; set; }
    public DbSet<AdoptionInterest> AdoptionInterests { get; set; }
    public DbSet<PetCareLog> PetCareLogs { get; set; }
    public DbSet<CareArticle> CareArticles { get; set; }
    public DbSet<TreatmentLabResult> LabResults { get; set; }
    public DbSet<PetComment> PetComments { get; set; }
    public DbSet<DoctorReview> DoctorReviews { get; set; }
    public DbSet<ProductReview> ProductReviews { get; set; }
    public DbSet<CartItem> CartItems { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Contacts
        modelBuilder.Entity<Contacts>()
            .HasOne(c => c.Owner)
            .WithMany()
            .HasForeignKey(c => c.OwnerUserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Contacts>()
            .HasOne(c => c.Contact)
            .WithMany()
            .HasForeignKey(c => c.ContactUserId)
            .OnDelete(DeleteBehavior.NoAction);

        // Messages
        modelBuilder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Receiver)
            .WithMany()
            .HasForeignKey(m => m.ReceiverId)
            .OnDelete(DeleteBehavior.NoAction);

        // Appointments
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Veterinarian)
            .WithMany()
            .HasForeignKey(a => a.VeterinarianId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Pet)
            .WithMany()
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.NoAction);

        // TreatmentHistory (FIX for cascade issue)
        modelBuilder.Entity<TreatmentHistory>()
            .HasOne(th => th.Pet)
            .WithMany()
            .HasForeignKey(th => th.PetId)
            .OnDelete(DeleteBehavior.NoAction); // prevent cascade delete

        modelBuilder.Entity<TreatmentHistory>()
            .HasOne(th => th.Veterinarian)
            .WithMany()
            .HasForeignKey(th => th.VeterinarianId)
            .OnDelete(DeleteBehavior.NoAction); // prevent cascade delete
    }
}
