namespace MSE.Services.Documents.Southend.CEDPortal.Data
{
    using Models;
    using System;
    using System.Data.Entity;

    /// <summary>
    /// CED Database Context for access to the CED Document Store
    /// </summary>
    public partial class CEDContext : DbContext
    {
        public CEDContext()
            : base(Environment.GetEnvironmentVariable("ConnectionStrings__CEDContext") ?? throw new InvalidOperationException("Set the ConnectionStrings__CEDContext environment variable."))
        {
            Database.SetInitializer<CEDContext>(null);
        }

        


        public virtual DbSet<TermsAndConditions> TermsAndConditions { get; set; }
        public virtual DbSet<ServiceProvider> ServiceProviders { get; set; }
        public virtual DbSet<ReportedDocument> ReportedDocuments { get; set; }



        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            modelBuilder.Entity<ServiceProvider>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<ServiceProvider>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<ServiceProvider>()
                .Property(e => e.Note)
                .IsUnicode(false);

            modelBuilder.Entity<ReportedDocument>()
               .Property(e => e.PatientUnitNumber)
               .IsUnicode(false);

            modelBuilder.Entity<ReportedDocument>()
               .Property(e => e.HospitalCode)
               .IsUnicode(false);

            modelBuilder.Entity<ReportedDocument>()
               .Property(e => e.DocumentProvider)
               .IsUnicode(false);
        }
    }
}
