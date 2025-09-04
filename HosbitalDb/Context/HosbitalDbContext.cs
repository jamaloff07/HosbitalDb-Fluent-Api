using HosbitalDb.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace HosbitalDb.Context
{
    public class HosbitalDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-T2E5K7I;Initial Catalog=HosbitalDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
            base.OnConfiguring(optionsBuilder);

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Appointment>(a =>
            {
                a.ToTable("Appointments");
                a.HasKey(a => a.Id);

                a.Property(a => a.Status)
                      .HasMaxLength(50);

                a.HasOne(a => a.Patient)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(a => a.PatientId);

                a.HasOne(a => a.Doctor)
                      .WithMany(d => d.Appointments)
                      .HasForeignKey(a => a.DoctorId);
            });

            modelBuilder.Entity<Doctor>(d =>
            {
                d.ToTable("Doctors");
                d.HasKey(d => d.Id);

                d.Property(d => d.Name)
                 .HasMaxLength(50)
                 .IsRequired();

                d.Property(d => d.Surname)
                 .HasMaxLength(50)
                 .IsRequired();

                d.Property(d => d.PhoneNumber)
                 .IsRequired();

                d.Property(d => d.Email)
                .IsRequired();

            });


            modelBuilder.Entity<P_Card>(pc =>
           {
               pc.ToTable("P_Cards");
               pc.HasKey(pc => pc.Id);

               pc.Property(pc => pc.BloodType)
                 .IsRequired();

               pc.Property(pc => pc.CardType)
                 .IsRequired();

               pc.Property(pc => pc.CardName)
                 .HasMaxLength(50)
                 .IsRequired();

               pc.Property(pc => pc.CardNumber)
                 .IsRequired();


               pc.HasOne(pc=>pc.Patient)
                 .WithOne(p=>p.P_Card)
                 .HasForeignKey<P_Card>(pc => pc.PatientId);
           });

            modelBuilder.Entity<Patient>(p => 
            {
                p.ToTable("Patients");
                p.HasKey(d => d.Id);

                p.Property(d => d.Name)
                 .HasMaxLength(50)
                 .IsRequired();

                p.Property(d => d.Surname)
                 .HasMaxLength(50)
                 .IsRequired();

                p.Property(d => d.PhoneNumber)
                 .IsRequired();

                p.Property(d => d.Email)
                .IsRequired();


            });
        }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<P_Card> P_Cards { get; set; }
        public DbSet<Patient> Patients { get; set; }


    }
}
