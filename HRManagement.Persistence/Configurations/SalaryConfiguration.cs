using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HRManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRManagement.Persistence.Configurations
{
    public class SalaryConfiguration : IEntityTypeConfiguration<Salary>
    {
        public void Configure(EntityTypeBuilder<Salary> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.BasicSalary)
                .HasColumnType("decimal(18,2)");

            builder.Property(s => s.Allowances)
                .HasColumnType("decimal(18,2)");

            builder.Property(s => s.Deductions)
                .HasColumnType("decimal(18,2)");

            builder.Property(s => s.NetSalary)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(s => s.Employee)
                .WithMany(e => e.Salaries)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(s => new { s.EmployeeId, s.Month, s.Year })
                .IsUnique();

            builder.HasQueryFilter(s => !s.IsDeleted);
        }
    }
}
