// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormSportFederationBase.Infrastructure.Data.Factories
{
    using System;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class SportFederationPnContextFactory : IDesignTimeDbContextFactory<SportFederationPnDbContext>
    {
        public SportFederationPnDbContext CreateDbContext(string[] args)
        {
            const string defaultCs = "Server = localhost; port = 3306; Database = sport-federation-pn; user = root; password = secretpassword;Convert Zero Datetime = true;";
            var optionsBuilder = new DbContextOptionsBuilder<SportFederationPnDbContext>();

            optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                new Version(10, 8, 0)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
            });
            //optionsBuilder.UseLazyLoadingProxies(true);

            return new SportFederationPnDbContext(optionsBuilder.Options);
            // dotnet ef migrations add InitialCreate --project Microting.eFormSportFederationBase --startup-project DBMigrator
        }
    }
}
