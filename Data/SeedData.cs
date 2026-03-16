using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Lab3_WorkshopRSVP.Models;
using System;
using System.Linq;

namespace Lab3_WorkshopRSVP.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            context.Database.Migrate();

            if (context.Rsvps.Any())
            {
                return;
            }

            context.Rsvps.AddRange(
                new Rsvp
                {
                    FullName = "John Smith",
                    EmailAddress = "john@example.com",
                    PhoneNumber = "780-111-1111",
                    WorkshopTitle = "ASP.NET Core Basics",
                    NeedsAccommodation = false
                },
                new Rsvp
                {
                    FullName = "Sarah Lee",
                    EmailAddress = "sarah@example.com",
                    PhoneNumber = "780-222-2222",
                    WorkshopTitle = "Entity Framework Core",
                    NeedsAccommodation = true
                },
                new Rsvp
                {
                    FullName = "Michael Brown",
                    EmailAddress = "michael@example.com",
                    PhoneNumber = "780-333-3333",
                    WorkshopTitle = "Azure Deployment",
                    NeedsAccommodation = false
                }
            );

            context.SaveChanges();
        }
    }
}
