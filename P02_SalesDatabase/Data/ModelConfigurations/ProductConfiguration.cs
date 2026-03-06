using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data.ModelConfigurations;

internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder
            .Property(x => x.Name)
            .HasMaxLength(50)
            .IsUnicode();

        builder
            .Property(x => x.Description)
            .HasMaxLength(255);

        builder
            .Property(p => p.Price)
            .HasPrecision(18, 2);
    }
}