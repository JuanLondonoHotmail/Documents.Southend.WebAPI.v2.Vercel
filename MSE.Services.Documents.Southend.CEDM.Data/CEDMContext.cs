namespace MSB.ACPM.Document.Data.Context
{
    using Models;
    using System;
    using System.Data.Entity;

    public partial class CEDMContext : DbContext
    {
        public CEDMContext()
            : base(Environment.GetEnvironmentVariable("ConnectionStrings__CEDM") ?? throw new InvalidOperationException("Set the ConnectionStrings__CEDM environment variable."))
        {
            Database.SetInitializer<CEDMContext>(null);
        }

        public virtual DbSet<tbl_CEDM_Document> tbl_CEDM_Document { get; set; }
        public virtual DbSet<SpecialtyCode> SpecialtyCodes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.HospitalNumber)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.NHSNumber)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.PatientSurname)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.PatientForename)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.Gender)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.SeniorCons_WinID)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.Speciality_Clinic)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.DocumentType)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.LetterCreator_WinID)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.Author_WinID)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.SharePath)
                .IsUnicode(false);

            modelBuilder.Entity<tbl_CEDM_Document>()
                .Property(e => e.Filename)
                .IsUnicode(false);
            
            modelBuilder.Entity<SpecialtyCode>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<SpecialtyCode>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<SpecialtyCode>()
                .Property(e => e.ShortDescription)
                .IsUnicode(false);

            modelBuilder.Entity<SpecialtyCode>()
                .Property(e => e.RegionalSpecialtyCode)
                .IsUnicode(false);

            modelBuilder.Entity<SpecialtyCode>()
                .Property(e => e.NationalSpecialtyCode)
                .IsUnicode(false);
        }
    }
}
