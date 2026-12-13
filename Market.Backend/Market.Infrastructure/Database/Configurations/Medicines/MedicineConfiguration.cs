using Market.Domain.Entities.Medicines;

namespace Market.Infrastructure.Database.Configurations.Medicines;

public sealed class MedicineConfiguration : IEntityTypeConfiguration<MedicineEntity>
{
    public void Configure(EntityTypeBuilder<MedicineEntity> builder)
    {
        builder.ToTable("Medicines");
        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(MedicineEntity.Constraints.NameMaxLength);
        builder
            .Property(x => x.AtcCode)
            .IsRequired()
            .HasMaxLength(MedicineEntity.Constraints.AtcCodeLength)
            .IsFixedLength();
        builder
            .Property(x => x.Form)
            .IsRequired()
            .HasMaxLength(MedicineEntity.Constraints.FormMaxLength);
        builder
            .Property(x => x.Manufacturer)
            .IsRequired()
            .HasMaxLength(MedicineEntity.Constraints.ManufacturerMaxLength);
        builder
            .HasIndex(x => x.AtcCode);
    }
}