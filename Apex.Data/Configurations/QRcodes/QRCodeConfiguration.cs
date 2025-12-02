using Apex.Core.Domain.QRcodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apex.Data.Configurations.QRcodes
{
    public class QRCodeConfiguration : IEntityTypeConfiguration<QRCode>
    {
        public void Configure(EntityTypeBuilder<QRCode> builder)
        {
            builder.HasKey(q => q.Id);

            builder.Property(q => q.Code)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(q => q.BatchNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(q => q.Code).IsUnique();
            builder.HasIndex(q => q.BatchNumber).IsUnique();

            builder.HasOne(q => q.Product)
                .WithMany()
                .HasForeignKey(q => q.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
