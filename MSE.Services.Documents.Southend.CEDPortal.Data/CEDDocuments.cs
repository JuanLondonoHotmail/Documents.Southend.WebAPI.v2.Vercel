namespace MSE.Services.Documents.Southend.CEDPortal.Data
{
    using Models;
    using System;
    using System.Data.Entity;
    /// <summary>
    /// CED Document Context for access to CED Document Store
    /// </summary>
    public partial class CEDDocuments : DbContext
    {
        public CEDDocuments()
            : base(Environment.GetEnvironmentVariable("ConnectionStrings__CEDDocuments") ?? throw new InvalidOperationException("Set the ConnectionStrings__CEDDocuments environment variable."))
        {
            Database.SetInitializer<CEDDocuments>(null);
        }

        public virtual DbSet<tblDocument> tblDocuments { get; set; }
        public virtual DbSet<tblFileShare> tblFileShares { get; set; }
        public virtual DbSet<tblRecord> tblRecords { get; set; }
        public virtual DbSet<tblRecordType> tblRecordTypes { get; set; }
        public virtual DbSet<tblRecordTypeApplication> tblRecordTypeApplications { get; set; }
        public virtual DbSet<tblSpecialty> tblSpecialties { get; set; }
        public virtual DbSet<tblSpecialtyAlia> tblSpecialtyAlias { get; set; }
        public virtual DbSet<tblSpecialtyAliasType> tblSpecialtyAliasTypes { get; set; }
        public virtual DbSet<tblStaff> tblStaffs { get; set; }
        public virtual DbSet<tblStaffAlias> tblStaffAlias { get; set; }
        public virtual DbSet<tblStaffAliasType> tblStaffAliasTypes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tblDocument>()
                .Property(e => e.FileName)
                .IsUnicode(false);

            modelBuilder.Entity<tblDocument>()
                .Property(e => e.FilePath)
                .IsUnicode(false);

            modelBuilder.Entity<tblDocument>()
                .Property(e => e.FileExtension)
                .IsUnicode(false);

            modelBuilder.Entity<tblFileShare>()
                .Property(e => e.FileSharePath)
                .IsUnicode(false);

            modelBuilder.Entity<tblRecord>()
                .Property(e => e.PatientUnitNumber)
                .IsUnicode(false);

            modelBuilder.Entity<tblRecord>()
                .Property(e => e.NHSNumber)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<tblRecord>()
                .Property(e => e.NHSTraceStatus)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<tblRecord>()
                .Property(e => e.ExternalReferenceID)
                .IsUnicode(false);

            modelBuilder.Entity<tblRecord>()
                .Property(e => e.OriginalSpecialtyValue)
                .IsUnicode(false);

            modelBuilder.Entity<tblRecord>()
                .Property(e => e.OriginalStaffValue)
                .IsUnicode(false);

            modelBuilder.Entity<tblRecord>()
                .Property(e => e.OriginalSpecialtyValueAliasTypeCode)
                .IsUnicode(false);

            modelBuilder.Entity<tblRecord>()
                .Property(e => e.OriginalStaffValueAliasTypeCode)
                .IsUnicode(false);

            modelBuilder.Entity<tblRecordType>()
                .Property(e => e.RecordTypeName)
                .IsUnicode(false);

            modelBuilder.Entity<tblRecordType>()
                .HasMany(e => e.tblRecordTypeApplications)
                .WithRequired(e => e.tblRecordType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tblRecordTypeApplication>()
                .Property(e => e.ApplicationTypeValue)
                .IsUnicode(false);

            modelBuilder.Entity<tblSpecialty>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<tblSpecialty>()
                .HasMany(e => e.tblRecords)
                .WithRequired(e => e.tblSpecialty)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tblSpecialty>()
                .HasMany(e => e.tblSpecialtyAlias)
                .WithRequired(e => e.tblSpecialty)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tblSpecialtyAlia>()
                .Property(e => e.SpecialtyAliasValue)
                .IsUnicode(false);

            modelBuilder.Entity<tblSpecialtyAliasType>()
                .Property(e => e.SpecialtyAliasTypeCode)
                .IsUnicode(false);

            modelBuilder.Entity<tblSpecialtyAliasType>()
                .Property(e => e.SpecialtyAliasTypeDescription)
                .IsUnicode(false);

            modelBuilder.Entity<tblSpecialtyAliasType>()
                .HasMany(e => e.tblSpecialtyAlias)
                .WithRequired(e => e.tblSpecialtyAliasType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tblStaff>()
                .Property(e => e.ShortName)
                .IsUnicode(false);

            modelBuilder.Entity<tblStaff>()
                .Property(e => e.Surname)
                .IsUnicode(false);

            modelBuilder.Entity<tblStaff>()
                .Property(e => e.Forename)
                .IsUnicode(false);

            modelBuilder.Entity<tblStaff>()
                .HasMany(e => e.tblRecords)
                .WithRequired(e => e.tblStaff)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tblStaff>()
                .HasMany(e => e.tblStaffAlias)
                .WithRequired(e => e.tblStaff)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tblStaffAlias>()
                .Property(e => e.StaffAliasValue)
                .IsUnicode(false);

            modelBuilder.Entity<tblStaffAliasType>()
                .Property(e => e.StaffAliasTypeCode)
                .IsUnicode(false);

            modelBuilder.Entity<tblStaffAliasType>()
                .Property(e => e.StaffAliasTypeDescription)
                .IsUnicode(false);

            modelBuilder.Entity<tblStaffAliasType>()
                .HasMany(e => e.tblStaffAlias)
                .WithRequired(e => e.tblStaffAliasType)
                .WillCascadeOnDelete(false);
        }
    }
}
