
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {
        public DbSet<Agreement> AgreementRows => Set<Agreement>();
        public DbSet<Debtor> DebtorRows => Set<Debtor>();
        public DbSet<SalesPerson> SalesPersonRows => Set<SalesPerson>();
        public DbSet<RefAssetMaster> RefAssetMasterRows => Set<RefAssetMaster>();
        public DbSet<AgreementAsset> AgreementAssetRows => Set<AgreementAsset>();
        public DbSet<InstallmentSchedule> InstSchdlRows => Set<InstallmentSchedule>();
        public DbSet<PayHistH> PayHistHRows => Set<PayHistH>();
        public DbSet<PayHistD> PayHistDRows => Set<PayHistD>();
        public DbSet<ColActivity> ColActivityRows => Set<ColActivity>();
        public DbSet<BussinessDt> BusinessDateRows => Set<BussinessDt>();
        public DbSet<MasterSequence> MasterSequenceRows => Set<MasterSequence>();
        public DbSet<GeneralSetting> GeneralSettingRows => Set<GeneralSetting>();

        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();

            modelBuilder.Entity<Agreement>()
                .HasOne(a => a.Debtor).WithMany(d => d.Agreements)
                .HasForeignKey(a => a.DebtorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Agreement_DEBTOR");

            modelBuilder.Entity<Agreement>()
                .HasOne(a => a.SalesPerson).WithMany(s => s.Agreements)
                .HasForeignKey(a => a.SalesPersonId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Agreement_SALES_PERSON");

            modelBuilder.Entity<AgreementAsset>()
                .HasOne(a => a.Agreement).WithMany(a => a.AgreementAssetItems)
                .HasForeignKey(a => a.AgreementId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Agreement_ASSET_Agreement");

            modelBuilder.Entity<AgreementAsset>()
                .HasOne(a => a.RefAssetMaster).WithMany(m => m.AgreementAssetItems)
                .HasForeignKey(a => a.RefAssetMasterId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Agreement_ASSET_REF_ASSET_MASTER");

            modelBuilder.Entity<InstallmentSchedule>()
                .HasOne(i => i.Agreement).WithMany(a => a.InstSchdlItems)
                .HasForeignKey(i => i.AgrmntId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_INST_SCHDL_Agreement");

            modelBuilder.Entity<PayHistH>()
                .HasOne(h => h.Agreement).WithMany(a => a.PayHistHItems)
                .HasForeignKey(h => h.AgrmntId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PAY_HIST_H_Agreement");

            modelBuilder.Entity<PayHistD>()
                .HasOne(d => d.PayHistH).WithMany(h => h.PayHistDItems)
                .HasForeignKey(d => d.PayHistHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PAY_HIST_D_PAY_HIST_H");

            modelBuilder.Entity<ColActivity>()
                .HasOne(c => c.Agreement).WithMany(a => a.ColActivityItems)
                .HasForeignKey(c => c.AgrmntId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_COL_ACTIVITY_Agreement");
        }
    }
}
