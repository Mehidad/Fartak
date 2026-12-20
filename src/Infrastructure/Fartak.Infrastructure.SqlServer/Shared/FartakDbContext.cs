using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Framework;
using Fartak.Domain.Role;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fartak.Infrastructure.SqlServer.Shared
{
    public sealed class FartakDbContext : DbContext, IApplicationDbContext
    {
        private readonly IMediator _mediator;


        public FartakDbContext(
            DbContextOptions<FartakDbContext> options,
            IMediator? mediator = null)
            : base(options)
        {
            _mediator = mediator;
        }

        // ---------- Identity ----------
        public DbSet<Fartak.Domain.User.User> Users => Set<Fartak.Domain.User.User>();
        public DbSet<Fartak.Domain.FarmerProfile.FarmerProfile> FarmerProfiles => Set<Fartak.Domain.FarmerProfile.FarmerProfile>();
        public DbSet<Fartak.Domain.ExpertProfile.ExpertProfile> ExpertProfiles => Set<Fartak.Domain.ExpertProfile.ExpertProfile>();
          public DbSet<Fartak.Domain.Role.Role> Roles => Set<Fartak.Domain.Role.Role>();
      
        // ---------- Case ----------
        public DbSet<Fartak.Domain.Case.Case> Cases => Set<Fartak.Domain.Case.Case>();
        public DbSet<Fartak.Domain.CaseStatus.CaseStatus> CaseStatuses => Set<Fartak.Domain.CaseStatus.CaseStatus>();
        public DbSet<Fartak.Domain.CaseRecommendation.CaseRecommendation> CaseRecommendations => Set<Fartak.Domain.CaseRecommendation.CaseRecommendation>();
        public DbSet<Fartak.Domain.FieldVisit.FieldVisit> FieldVisits => Set<Fartak.Domain.FieldVisit.FieldVisit>();
        public DbSet<Fartak.Domain.VisitSchedule.VisitSchedule> VisitSchedules => Set<Fartak.Domain.VisitSchedule.VisitSchedule>();
        public DbSet<Fartak.Domain.Checklist.ChecklistTemplate> ChecklistTemplates => Set<Fartak.Domain.Checklist.ChecklistTemplate>();

        // ---------- Catalog / Region / Unit / Lookup / Plot ----------
        public DbSet<Fartak.Domain.Catalog.CatalogItem> CatalogItems => Set<Fartak.Domain.Catalog.CatalogItem>();
        public DbSet<Fartak.Domain.Catalog.Crop> Crops => Set<Fartak.Domain.Catalog.Crop>();
        public DbSet<Fartak.Domain.Region.Region> Regions => Set<Fartak.Domain.Region.Region>();
        public DbSet<Fartak.Domain.Unit.Unit> Units => Set<Fartak.Domain.Unit.Unit>();
        public DbSet<Fartak.Domain.Lookup.Lookup> Lookups => Set<Fartak.Domain.Lookup.Lookup>();
        public DbSet<Fartak.Domain.Plot.Plot> Plots => Set<Fartak.Domain.Plot.Plot>();

        // ---------- Planning / Procurement / Delivery ----------
        public DbSet<Fartak.Domain.PlanVersion.PlanVersion> PlanVersions => Set<Fartak.Domain.PlanVersion.PlanVersion>();
        public DbSet<Fartak.Domain.ProcurementBatch.ProcurementBatch> ProcurementBatches => Set<Fartak.Domain.ProcurementBatch.ProcurementBatch>();
        public DbSet<Fartak.Domain.Supplier.Supplier> Suppliers => Set<Fartak.Domain.Supplier.Supplier>();
        public DbSet<Fartak.Domain.SupplierInvoice.SupplierInvoice> SupplierInvoices => Set<Fartak.Domain.SupplierInvoice.SupplierInvoice>();
        public DbSet<Fartak.Domain.Delivery.Delivery> Deliveries => Set<Fartak.Domain.Delivery.Delivery>();

        // ---------- Cost / Contract / Finance ----------
        public DbSet<Fartak.Domain.CostCategory.CostCategory> CostCategories => Set<Fartak.Domain.CostCategory.CostCategory>();
        public DbSet<Fartak.Domain.CostEntry.CostEntry> CostEntries => Set<Fartak.Domain.CostEntry.CostEntry>();
        public DbSet<Fartak.Domain.Contract.Contract> Contracts => Set<Fartak.Domain.Contract.Contract>();
        public DbSet<Fartak.Domain.Payment.Payment> Payments => Set<Fartak.Domain.Payment.Payment>();
        public DbSet<Fartak.Domain.EscrowAccount.EscrowAccount> EscrowAccounts => Set<Fartak.Domain.EscrowAccount.EscrowAccount>();

        // ---------- Phase-2: Insurance / Harvest / Sale / Settlement ----------
        public DbSet<Fartak.Domain.InsurancePolicy.InsurancePolicy> InsurancePolicies => Set<Fartak.Domain.InsurancePolicy.InsurancePolicy>();
        public DbSet<Fartak.Domain.CoopMembership.CoopMembership> CoopMemberships => Set<Fartak.Domain.CoopMembership.CoopMembership>();
        public DbSet<Fartak.Domain.HarvestRecord.HarvestRecord> HarvestRecords => Set<Fartak.Domain.HarvestRecord.HarvestRecord>();
        public DbSet<Fartak.Domain.Sale.Sale> Sales => Set<Fartak.Domain.Sale.Sale>();
        public DbSet<Fartak.Domain.Settlement.Settlement> Settlements => Set<Fartak.Domain.Settlement.Settlement>();

        // ---------- Misc ----------
        public DbSet<Fartak.Domain.Notification.Notification> Notifications => Set<Fartak.Domain.Notification.Notification>();
        public DbSet<Fartak.Domain.Reminder.Reminder> Reminders => Set<Fartak.Domain.Reminder.Reminder>();
        public DbSet<Fartak.Domain.Attachment.Attachment> Attachments => Set<Fartak.Domain.Attachment.Attachment>();
        public DbSet<Fartak.Domain.AppSetting.AppSetting> AppSettings => Set<Fartak.Domain.AppSetting.AppSetting>();
        public DbSet<Fartak.Domain.TrackingSequence.TrackingSequence> TrackingSequences => Set<Fartak.Domain.TrackingSequence.TrackingSequence>();

        // ---------- SupplyRequest (فرم درخواست نهاده) ----------
        public DbSet<Fartak.Domain.SupplyRequest.SupplyRequest> SupplyRequests => Set<Fartak.Domain.SupplyRequest.SupplyRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(FartakDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(
    CancellationToken cancellationToken = default)
        {
            var domainEvents = ChangeTracker
                .Entries<IHasDomainEvents>()
                .SelectMany(x => x.Entity.DomainEvents)
                .ToList();

            if (_mediator is not null)
            {
                foreach (var domainEvent in domainEvents)
                {
                    await _mediator.Publish(
                        domainEvent,
                        cancellationToken);
                }

                foreach (var entry in ChangeTracker.Entries<IHasDomainEvents>())
                {
                    entry.Entity.ClearDomainEvents();
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
