using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelAgency.Entities;

namespace TravelAgency.Repositories.EntityConfigurations;

public class TourCityConfiguration : IEntityTypeConfiguration<TourCity>
{
    public void Configure(EntityTypeBuilder<TourCity> builder)
    {

        builder.HasKey(tc => new { tc.CityId, tc.TourId });

        builder.HasOne(tc => tc.City).WithMany(c => c.TourCities);

        builder.HasOne(tc => tc.Tour).WithMany(t => t.TourCities);
    }
}