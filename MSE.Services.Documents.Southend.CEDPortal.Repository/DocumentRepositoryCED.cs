using MSE.Services.Documents.Southend.CEDPortal.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using MSE.Services.Documents.Southend.CEDPortal.Data;
using MSE.Services.Documents.Southend.Security;
using MSE.Services.Documents.Southend.Common.Model;

namespace MSE.Services.Documents.Southend.CEDPortal.Repository
{
    /// <summary>
    /// CED Document Repository for communication between the system and database.
    /// </summary>
    public class DocumentRepositoryCED: IDisposable
    {
        private readonly DbContext _context;

        public DocumentRepositoryCED()
        {
            _context = new CEDDocuments();
            _context.Configuration.AutoDetectChangesEnabled = false;
        }

        public ICollection<tblSpecialtyAlia> SpecialityAlias()
        {
            return _context.Set<tblSpecialtyAlia>().AsNoTracking().ToList();
        }

        public ICollection<tblStaffAlias> StaffAlias()
        {
            return _context.Set<tblStaffAlias>().AsNoTracking().ToList();
        }

        public ICollection<tblRecordTypeApplication> RecordTypeApplication()
        {
            return _context.Set<tblRecordTypeApplication>().AsNoTracking().ToList();
        }

        public ICollection<tblRecord> SearchByUnitNumber(string unitNumber)
        {
            return _context.Set<tblRecord>().AsNoTracking().Where(r => r.PatientUnitNumber == unitNumber && r.Deleted == false).ToList();
        }

        public ICollection<tblRecord> SearchByUnitNumberAndRecordType(string unitNumber, int[] recordTypes)
        {
            return _context.Set<tblRecord>().AsNoTracking().Where(r => r.PatientUnitNumber == unitNumber && recordTypes.Contains(r.RecordType) && r.Deleted == false).ToList();
        }

        public DocumentData GetDocumentById(int id, int index)
        {
            long identifier = long.Parse(id.ToString());

            var documentRecord = _context.Set<tblDocument>().AsNoTracking().Where(r => r.RecordID == identifier).OrderBy(d => d.DocumentID).Skip(index).Take(1).FirstOrDefault();

            return GetFileContent(documentRecord);
        }

        /// <summary>
        /// Gets DocumentData for document
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        private static DocumentData GetFileContent(tblDocument document)
        {
            byte[] retVal = null;

            if (!document.FilePath.EndsWith("\\"))
                document.FilePath += "\\";

            string FileName = document.FilePath + document.FileName;

            if (document.FileShareID.HasValue)
            {
                string sharePath = document.FileShare.FileSharePath;
                FileName = sharePath + FileName;
            }

            if (string.IsNullOrEmpty(FileName))
                throw new IOException("File information was not given to be able to retrieve this file.");

            string fileManagerAccount = Environment.GetEnvironmentVariable("FileManagerAccount");
            string fileManagerPassword = Environment.GetEnvironmentVariable("FileManagerPassword");
            string fileManagerDomain = Environment.GetEnvironmentVariable("FileManagerDomain");

            if (!File.Exists(FileName))
                throw new FileNotFoundException("Could not find the file specified.", FileName);

            if (string.IsNullOrWhiteSpace(fileManagerAccount)
                || !ImpersonateUser.TryRunAs(
                    fileManagerAccount,
                    fileManagerDomain,
                    fileManagerPassword,
                    () => File.ReadAllBytes(FileName),
                    out retVal))
            {
                throw new InvalidOperationException("Could not retrieve the file with the configured file-manager account.");
            }

            return new DocumentData()
            {
                fileData = Convert.ToBase64String(retVal),
                fileExtension = document.FileExtension,
                fileName = document.FileName,
                fileDeleted = document.Deleted
            };

        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
