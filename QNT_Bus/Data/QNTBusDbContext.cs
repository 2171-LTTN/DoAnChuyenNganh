using Microsoft.EntityFrameworkCore;
using QNT_Bus.Models;

namespace QNT_Bus.Data
{
    public class QNTBusDbContext : DbContext
    {
        public QNTBusDbContext(DbContextOptions<QNTBusDbContext> options) : base(options)
        {
        }

        // Users & Authentication
        public DbSet<Role> Roles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeRole> EmployeeRoles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        // Customer & Membership
        public DbSet<MemberTier> MemberTiers { get; set; }
        public DbSet<CustomerPoint> CustomerPoints { get; set; }
        public DbSet<PointHistory> PointHistory { get; set; }

        // Locations & Routes
        public DbSet<Province> Provinces { get; set; }
        public DbSet<Station> Stations { get; set; }
        public DbSet<Models.Route> Routes { get; set; }

        // Buses
        public DbSet<BusType> BusTypes { get; set; }
        public DbSet<Bus> Buses { get; set; }
        public DbSet<SeatLayout> SeatLayouts { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }

        // Drivers & Staff
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Assistant> Assistants { get; set; }

        // Trips
        public DbSet<Trip> Trips { get; set; }
        public DbSet<TripSchedule> TripSchedules { get; set; }

        // Promotions
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<PromotionUsage> PromotionUsages { get; set; }

        // Bookings & Payments
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<TicketDetail> TicketDetails { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Invoice> Invoices { get; set; }

        // Reviews & Support
        public DbSet<TripReview> TripReviews { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }

        // Notifications
        public DbSet<Notification> Notifications { get; set; }

        // System
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and indexes
            ConfigureUserRelationships(modelBuilder);
            ConfigureBookingRelationships(modelBuilder);
            ConfigureTripRelationships(modelBuilder);
        }

        private void ConfigureUserRelationships(ModelBuilder modelBuilder)
        {
            // User -> Bookings (one-to-many)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .HasPrincipalKey(u => u.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Employee -> Bookings (CancelledBy)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.CancelledByEmployee)
                .WithMany()
                .HasForeignKey(b => b.CancelledBy)
                .HasPrincipalKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Employee -> EmployeeRoles (many-to-many)
            modelBuilder.Entity<EmployeeRole>()
                .HasKey(er => er.EmployeeRoleId);
            
            modelBuilder.Entity<EmployeeRole>()
                .HasOne(er => er.Employee)
                .WithMany(e => e.EmployeeRoles)
                .HasForeignKey(er => er.EmployeeId)
                .HasPrincipalKey(e => e.EmployeeId);

            modelBuilder.Entity<EmployeeRole>()
                .HasOne(er => er.Role)
                .WithMany(r => r.EmployeeRoles)
                .HasForeignKey(er => er.RoleId)
                .HasPrincipalKey(r => r.RoleId);
        }

        private void ConfigureBookingRelationships(ModelBuilder modelBuilder)
        {
            // Booking -> TicketDetails (one-to-many)
            modelBuilder.Entity<TicketDetail>()
                .HasOne(td => td.Booking)
                .WithMany(b => b.TicketDetails)
                .HasForeignKey(td => td.BookingId)
                .HasPrincipalKey(b => b.BookingId);

            // Booking -> Transactions (one-to-many)
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Booking)
                .WithMany(b => b.Transactions)
                .HasForeignKey(t => t.BookingId)
                .HasPrincipalKey(b => b.BookingId);

            // Booking -> Promotion
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Promotion)
                .WithMany()
                .HasForeignKey(b => b.PromotionId)
                .HasPrincipalKey(p => p.PromotionId)
                .OnDelete(DeleteBehavior.SetNull);
        }

        private void ConfigureTripRelationships(ModelBuilder modelBuilder)
        {
            // Trip -> TripSchedule (one-to-many)
            modelBuilder.Entity<TripSchedule>()
                .HasOne(ts => ts.Trip)
                .WithMany(t => t.TripSchedules)
                .HasForeignKey(ts => ts.TripId)
                .HasPrincipalKey(t => t.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking -> TripSchedule
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.TripSchedule)
                .WithMany()
                .HasForeignKey(b => b.ScheduleId)
                .HasPrincipalKey(ts => ts.ScheduleId);

            // Booking -> Trip
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Trip)
                .WithMany()
                .HasForeignKey(b => b.TripId)
                .HasPrincipalKey(t => t.TripId);

            // Trip -> Route
            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Route)
                .WithMany()
                .HasForeignKey(t => t.RouteId)
                .HasPrincipalKey(r => r.RouteId);

            // Trip -> Bus
            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Bus)
                .WithMany()
                .HasForeignKey(t => t.BusId)
                .HasPrincipalKey(b => b.BusId);

            // Trip -> Driver
            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Driver)
                .WithMany()
                .HasForeignKey(t => t.DriverId)
                .HasPrincipalKey(d => d.DriverId);

            // Trip -> Assistant
            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Assistant)
                .WithMany()
                .HasForeignKey(t => t.AssistantId)
                .HasPrincipalKey(a => a.AssistantId)
                .OnDelete(DeleteBehavior.SetNull);

            // Route -> Stations
            modelBuilder.Entity<Models.Route>()
                .HasOne(r => r.OriginStation)
                .WithMany()
                .HasForeignKey(r => r.OriginStationId)
                .HasPrincipalKey(s => s.StationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Models.Route>()
                .HasOne(r => r.DestinationStation)
                .WithMany()
                .HasForeignKey(r => r.DestinationStationId)
                .HasPrincipalKey(s => s.StationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Station -> Province
            modelBuilder.Entity<Station>()
                .HasOne(s => s.Province)
                .WithMany()
                .HasForeignKey(s => s.ProvinceId)
                .HasPrincipalKey(p => p.ProvinceId);

            // Bus -> BusType
            modelBuilder.Entity<Bus>()
                .HasOne(b => b.BusType)
                .WithMany()
                .HasForeignKey(b => b.BusTypeId)
                .HasPrincipalKey(bt => bt.BusTypeId);

            // SeatLayout -> Bus
            modelBuilder.Entity<SeatLayout>()
                .HasOne(sl => sl.Bus)
                .WithMany()
                .HasForeignKey(sl => sl.BusId)
                .HasPrincipalKey(b => b.BusId)
                .OnDelete(DeleteBehavior.Cascade);

            // TicketDetail -> SeatLayout
            modelBuilder.Entity<TicketDetail>()
                .HasOne(td => td.SeatLayout)
                .WithMany()
                .HasForeignKey(td => td.SeatId)
                .HasPrincipalKey(sl => sl.SeatLayoutId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

