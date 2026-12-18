
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {

        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 

        public DbSet<SalesPerson> SalesPerson { get; set; }
        public DbSet<RefAssetMaster> RefAssetMaster { get; set; }
        public DbSet<BusinessDate> BusinessDate { get; set; }
        public DbSet<MasterSequence> MasterSequence { get; set; }
        public DbSet<GeneralSetting> GeneralSetting { get; set; }
        public DbSet<Debtor> Debtor { get; set; }
        public DbSet<Agrmnt> Agrmnt { get; set; }
        public DbSet<AgrmntAsset> AgrmntAsset { get; set; }
        public DbSet<InstSchdl> InstSchdl { get; set; }
        public DbSet<PayHistH> PayHistH { get; set; }
        public DbSet<PayHistD> PayHistD { get; set; }
        public DbSet<ColActivity> ColActivity { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);

            modelBuilder.Entity<Agrmnt>()
                .HasOne(a => a.Debtor)
                .WithMany(d => d.Agrmnts)
                .HasForeignKey(a => a.DebtorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_AGRMNT_DEBTOR");

            modelBuilder.Entity<Agrmnt>()
                .HasOne(a => a.SalesPerson)
                .WithMany(s => s.Agrmnts)
                .HasForeignKey(a => a.SalesPersonId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_AGRMNT_SALES_PERSON");

            modelBuilder.Entity<AgrmntAsset>()
                .HasOne(x => x.Agrmnt)
                .WithMany(a => a.AgrmntAssets)
                .HasForeignKey(x => x.AgrmntId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_AGRMNT_ASSET_AGRMNT");

            modelBuilder.Entity<AgrmntAsset>()
                .HasOne(x => x.RefAssetMaster)
                .WithMany(r => r.AgrmntAssets)
                .HasForeignKey(x => x.RefAssetMasterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_AGRMNT_ASSET_REF_ASSET_MASTER");

            modelBuilder.Entity<InstSchdl>()
                .HasOne(x => x.Agrmnt)
                .WithMany(a => a.InstSchdls)
                .HasForeignKey(x => x.AgrmntId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_INST_SCHDL_AGRMNT");

            modelBuilder.Entity<PayHistH>()
                .HasOne(x => x.Agrmnt)
                .WithMany(a => a.PayHistHs)
                .HasForeignKey(x => x.AgrmntId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PAY_HIST_H_AGRMNT");

            modelBuilder.Entity<PayHistD>()
                .HasOne(x => x.PayHistH)
                .WithMany(h => h.PayHistDs)
                .HasForeignKey(x => x.PayHistHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PAY_HIST_D_PAY_HIST_H");

            modelBuilder.Entity<ColActivity>()
                .HasOne(x => x.Agrmnt)
                .WithMany(a => a.ColActivities)
                .HasForeignKey(x => x.AgrmntId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_COL_ACTIVITY_AGRMNT");
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
