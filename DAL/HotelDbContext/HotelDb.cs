using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using DomainModel;
using Microsoft.EntityFrameworkCore;

namespace DAL.HotelDbContext
{
    public partial class HotelDb : DbContext
    {
        public HotelDb(DbContextOptions<HotelDb> options) : base(options) { }
        public virtual DbSet<booking> booking { get; set; }
        public virtual DbSet<bookingaddservice> bookingaddservice { get; set; }
        public virtual DbSet<addservice> addservice { get; set; }
        public virtual DbSet<room> room { get; set; }
        public virtual DbSet<room_type> room_type { get; set; }
        public virtual DbSet<status> status { get; set; }
        public DbSet<SPResult> BookingsGeyByPeriod { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");
            modelBuilder.Entity<booking>().ToTable("booking");
            modelBuilder.Entity<booking>()
                .Property(e => e.total_price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<booking>()
                .HasOne(e => e.status)
                .WithMany(e => e.booking)
                .HasForeignKey(e => e.status_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<bookingaddservice>().ToTable("bookingaddservice");
            modelBuilder.Entity<bookingaddservice>()
                .Property(e => e.Id)
                .ValueGeneratedNever();

            modelBuilder.Entity<bookingaddservice>()
                .HasOne(e => e.booking)
                .WithMany(e => e.bookingaddservice)
                .HasForeignKey(e => e.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<bookingaddservice>()
                .HasOne(e => e.addservice)
                .WithMany(e => e.bookingaddservice)
                .HasForeignKey(e => e.AddServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<addservice>().ToTable("addservice")
                .Property(e => e.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<status>().ToTable("status");

            modelBuilder.Entity<room>().ToTable("room")
                .Property(e => e.price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<room>()
                .HasMany(e => e.booking)
                .WithOne(e => e.room)
                .HasForeignKey(e => e.room_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<room_type>().ToTable("room_type")
                .Property(e => e.price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<room_type>()
                .HasMany(e => e.room)
                .WithOne(e => e.room_type)
                .HasForeignKey(e => e.room_type_id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
