using Microsoft.EntityFrameworkCore;
using OnionL1.Domain.Entities;
using OnionL1.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionL1.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {


        }

        public DbSet<User> Users { get; set; }  

        public DbSet<Property>  Properties { get; set; }    

        public DbSet<PropertyImage> Images { get; set; }        

        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<Payment> Payments { get; set; }    

        public DbSet<ContactMessage> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========== USER CONFIGURATION ==========
            modelBuilder.Entity<User>(entity =>
            {
                // Email unique olmalı (2 kullanıcı aynı email'e sahip olamaz)
                entity.HasIndex(e => e.Email)
                    .IsUnique();

                // Email zorunlu ve max 255 karakter
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                // FirstName ve LastName zorunlu
                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(100);

                // PasswordHash zorunlu
                entity.Property(e => e.PasswordHash)
                    .IsRequired();

                // PhoneNumber opsiyonel
                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(20);

                // Role için default değer
                entity.Property(e => e.Role)
                    .HasDefaultValue(Domain.Enums.UserRole.User);

                // Soft delete için global filter
                // IsDeleted=false olanları getir (silinen kayıtları gösterme)
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ========== PROPERTY CONFIGURATION ==========
            modelBuilder.Entity<Property>(entity =>
            {
                // Title zorunlu
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                // Description zorunlu
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(5000);

                // Price için precision (toplam 18 basamak, 2 ondalık)
                // Örnek: 9999999999999999.99
                entity.Property(e => e.Price)
                    .HasPrecision(18, 2);

                // Area için precision
                entity.Property(e => e.Area)
                    .HasPrecision(10, 2);

                // Latitude/Longitude için precision
                entity.Property(e => e.Latitude)
                    .HasPrecision(10, 7); // Örnek: 41.0082376

                entity.Property(e => e.Longitude)
                    .HasPrecision(10, 7);

                // City, District zorunlu
                entity.Property(e => e.City)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.District)
                    .IsRequired()
                    .HasMaxLength(100);

                // Address zorunlu
                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(500);

                // User ile ilişki (1 User → N Property)
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Properties)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict); // User silinirse Property silinmesin

                // İndeksler (performans için)
                entity.HasIndex(e => e.Type);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.City);
                entity.HasIndex(e => e.Price);
                entity.HasIndex(e => e.IsFeatured);
                entity.HasIndex(e => e.IsPublished);

                // Soft delete filter
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ========== PROPERTY IMAGE CONFIGURATION ==========
            modelBuilder.Entity<PropertyImage>(entity =>
            {
                // ImageUrl zorunlu
                entity.Property(e => e.ImageUrl)
                    .IsRequired()
                    .HasMaxLength(500);

                // Property ile ilişki (1 Property → N PropertyImage)
                entity.HasOne(e => e.Property)
                    .WithMany(p => p.Images)
                    .HasForeignKey(e => e.PropertyId)
                    .OnDelete(DeleteBehavior.Cascade); // Property silinirse resimleri de silinsin

                // DisplayOrder için indeks
                entity.HasIndex(e => e.DisplayOrder);

                // Soft delete filter
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ========== FAVORITE CONFIGURATION ==========
            modelBuilder.Entity<Favorite>(entity =>
            {
                // Composite unique index: Bir kullanıcı aynı mülkü 2 kez favorilere ekleyemez
                entity.HasIndex(e => new { e.UserId, e.PropertyId })
                    .IsUnique();

                // User ile ilişki
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Favorites)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade); // User silinirse favorileri de silinsin

                // Property ile ilişki
                entity.HasOne(e => e.Property)
                    .WithMany(p => p.Favorites)
                    .HasForeignKey(e => e.PropertyId)
                    .OnDelete(DeleteBehavior.Cascade); // Property silinirse favorilerden de silinsin

                // Soft delete filter
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ========== PAYMENT CONFIGURATION ==========
            modelBuilder.Entity<Payment>(entity =>
            {
                // Amount için precision
                entity.Property(e => e.Amount)
                    .HasPrecision(18, 2);

                // PaymentMethod zorunlu
                entity.Property(e => e.PaymentMethod)
                    .IsRequired()
                    .HasMaxLength(50);

                // Currency default değeri
                entity.Property(e => e.Currency)
                    .HasDefaultValue("TRY")
                    .HasMaxLength(3);

                // User ile ilişki
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Payments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Property ile ilişki (opsiyonel)
                entity.HasOne(e => e.Property)
                    .WithMany(p => p.Payments)
                    .HasForeignKey(e => e.PropertyId)
                    .OnDelete(DeleteBehavior.SetNull); // Property silinirse PaymentId=null olsun

                // İndeksler
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.TransactionId);

                // Soft delete filter
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            // ========== CONTACT MESSAGE CONFIGURATION ==========
            modelBuilder.Entity<ContactMessage>(entity =>
            {
                // Name, Email, Subject, Message zorunlu
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Subject)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Message)
                    .IsRequired()
                    .HasMaxLength(2000);

                // User ile ilişki (opsiyonel)
                entity.HasOne(e => e.User)
                    .WithMany(u => u.ContactMessages)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Property ile ilişki (opsiyonel)
                entity.HasOne(e => e.Property)
                    .WithMany(p => p.ContactMessages)
                    .HasForeignKey(e => e.PropertyId)
                    .OnDelete(DeleteBehavior.SetNull);

                // İndeksler
                entity.HasIndex(e => e.IsRead);
                entity.HasIndex(e => e.IsReplied);

                // Soft delete filter
            });
        }

        // ============================================================
        // SaveChangesAsync Override: Otomatik timestamp güncelleme
        // ============================================================

        /// <summary>
        /// SaveChanges override - Her kayıt işleminde otomatik olarak çalışır
        /// CreatedAt ve UpdatedAt değerlerini otomatik set eder
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Değişen entity'leri bul
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                // Yeni eklenen kayıtlar için
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                }

                // Güncellenen kayıtlar için
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }

                // Silinen kayıtlar için (Soft delete)
                if (entry.State == EntityState.Deleted)
                {
                    // Fiziksel olarak silme, sadece flag'i değiştir
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}




       
   
