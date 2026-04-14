using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RelationShipEfCore
{
    public static class Program
    {
        public static void Main()
        {
            var profiles = new List<Profile>()
            {
                new Profile() { UserId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", Location = new Locations() { Address = "123 Main St", BuildingNumber = "A1", PostalCode = "12345" } },
                new Profile() { UserId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", Location = new Locations() { Address = "123 Main St", BuildingNumber = "A1", PostalCode = "12345" } },
                new Profile() { UserId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", Location = new Locations() { Address = "123 Main St", BuildingNumber = "A1", PostalCode = "12345" } },
                new Profile() { UserId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", Location = new Locations() { Address = "123 Main St", BuildingNumber = "A1", PostalCode = "12345" } },

            };

            foreach (var profile in profiles)
            {
                Console.WriteLine();
                Console.WriteLine(profile.FirstName + profile.LastName);
                Console.WriteLine(profile.Location.Address);
                Console.WriteLine(profile.Location.BuildingNumber);
                Console.WriteLine(profile.Location.PostalCode);
            }
        }
    }

    public class Profile
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public Locations Location { get; set; } = new Locations();
    }

    public class Locations
    {
        public string Address { get; set; } = string.Empty;
        public string BuildingNumber { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;  
    }

    public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
    {
        public void Configure(EntityTypeBuilder<Profile> builder)
        {
            builder.HasKey(p => p.UserId);

            builder.Property(x => x.FirstName)
                .HasMaxLength(120)
                .IsRequired();

            builder.Property(x => x.LastName)
                .HasMaxLength(120)
                .IsRequired();

            builder.OwnsOne(x => x.Location, loc =>
            {
                loc.Property(x => x.Address)
                    .HasMaxLength(200)
                    .IsRequired();
                loc.Property(x => x.BuildingNumber)
                    .HasMaxLength(20)
                    .IsRequired();
                loc.Property(x => x.PostalCode)
                    .HasMaxLength(20)
                    .IsRequired();
            });
        }
    }
}

