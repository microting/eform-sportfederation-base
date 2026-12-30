// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormSportFederationBase.Infrastructure.Data
{
    using eFormApi.BasePn.Abstractions;
    using eFormApi.BasePn.Infrastructure.Database.Entities;
    using Entities;
    using Microsoft.EntityFrameworkCore;

    public class SportFederationPnDbContext : DbContext, IPluginDbContext
    {
        public SportFederationPnDbContext() { }

        public SportFederationPnDbContext(DbContextOptions<SportFederationPnDbContext> options) : base(options)
        {
        }

        public DbSet<Address> Addresses { get; set; }
        public DbSet<AddressVersion> AddressVersions { get; set; }

        public DbSet<DebitBankAccount> DebitBankAccounts { get; set; }
        public DbSet<DebitBankAccountVersion> DebitBankAccountVersions { get; set; }

        public DbSet<Federation> Federations { get; set; }
        public DbSet<FederationVersion> FederationVersions { get; set; }

        // common tables
        public DbSet<PluginConfigurationValue> PluginConfigurationValues { get; set; }
        public DbSet<PluginConfigurationValueVersion> PluginConfigurationValueVersions { get; set; }
        public DbSet<PluginPermission> PluginPermissions { get; set; }
        public DbSet<PluginGroupPermission> PluginGroupPermissions { get; set; }
        public DbSet<PluginGroupPermissionVersion> PluginGroupPermissionVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Federation relationships
            modelBuilder.Entity<Federation>()
                .HasOne(f => f.ContactAddress)
                .WithMany()
                .HasForeignKey(f => f.ContactAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Federation>()
                .HasOne(f => f.BillingAddress)
                .WithMany()
                .HasForeignKey(f => f.BillingAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Federation>()
                .HasOne(f => f.DebitBankAccount)
                .WithMany()
                .HasForeignKey(f => f.DebitBankAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
