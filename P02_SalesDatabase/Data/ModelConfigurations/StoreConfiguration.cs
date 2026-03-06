using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data.ModelConfigurations;

internal class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder
            .Property(x => x.Name)
            .HasMaxLength(80)
            .IsUnicode();
    }
}