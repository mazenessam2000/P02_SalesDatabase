using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data.ModelConfigurations;

internal class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {

        builder
            .Property(s => s.Date)
            .HasDefaultValueSql("GETDATE()");
    }
}