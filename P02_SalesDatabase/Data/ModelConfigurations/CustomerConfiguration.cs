using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data.ModelConfigurations;

internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder
            .Property(x => x.Name)
            .HasMaxLength(100)
            .IsUnicode();

        builder
            .Property(x => x.Email)
            .HasMaxLength(80)
            .IsUnicode(false);
    }
}