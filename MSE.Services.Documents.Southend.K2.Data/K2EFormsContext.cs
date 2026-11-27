namespace MSB.EForms.K2.Data
{
    using System;
    using System.Data.Entity;

    public partial class K2EFormsContext : DbContext
    {
        public K2EFormsContext()
            : base(Environment.GetEnvironmentVariable("ConnectionStrings__K2EFormsContext") ?? throw new InvalidOperationException("Set the ConnectionStrings__K2EFormsContext environment variable."))
        {
        }

        public virtual DbSet<Form_Basic> Form_Basic { get; set; }
        public virtual DbSet<Gen_PatientRequest> Gen_PatientRequest { get; set; }
        public virtual DbSet<Gen_PDF> Gen_PDF { get; set; }
        public virtual DbSet<CEDFormView> CEDFormViews { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Form_Basic>()
                .Property(e => e.DisplayFormName)
                .IsUnicode(false);

            modelBuilder.Entity<Form_Basic>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<Form_Basic>()
                .Property(e => e.FormCode)
                .IsUnicode(false);

            modelBuilder.Entity<Form_Basic>()
                .Property(e => e.CEDSpecName)
                .IsUnicode(false);

            modelBuilder.Entity<Form_Basic>()
                .Property(e => e.CEDReqType)
                .IsUnicode(false);

            modelBuilder.Entity<Form_Basic>()
                .Property(e => e.OriginalFormName)
                .IsUnicode(false);

            modelBuilder.Entity<Form_Basic>()
                .Property(e => e.FormURL)
                .IsUnicode(false);

            modelBuilder.Entity<Form_Basic>()
                .Property(e => e.SpecAbrv)
                .IsUnicode(false);

            modelBuilder.Entity<Form_Basic>()
                .HasMany(e => e.Gen_PatientRequest)
                .WithRequired(e => e.Form_Basic)
                .HasForeignKey(e => e.FormID_FK)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Gen_PatientRequest>()
                .Property(e => e.ReferenceNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Gen_PatientRequest>()
                .Property(e => e.UnitNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Gen_PatientRequest>()
                .Property(e => e.SN)
                .IsUnicode(false);

            modelBuilder.Entity<Gen_PDF>()
                .Property(e => e.UnitNumber)
                .IsUnicode(false);

            modelBuilder.Entity<Gen_PDF>()
                .Property(e => e.FilePath)
                .IsUnicode(false);

            modelBuilder.Entity<Gen_PDF>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<Gen_PDF>()
                .Property(e => e.CreatedByDisplayName)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.DisplayFormName)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.CEDReqType)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.CEDSpecName)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.ReferenceNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.UnitNumber)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.RequestStage)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.RequestStatus)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.Urgency)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.CreatedByDisplayName)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.RequestComment)
                .IsUnicode(false);

            modelBuilder.Entity<CEDFormView>()
                .Property(e => e.SpecificFormURL)
                .IsUnicode(false);
        }
    }
}
