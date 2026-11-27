using MSE.Services.Documents.Southend.CEDPortal.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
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

            if (FileName != string.Empty)
            {
                ImpersonateUser userFileMgmtAccount = new ImpersonateUser();

                string FileManagerAccount = ConfigurationManager.AppSettings["FileManagerAccount"];
                string FileManagerPassword = ConfigurationManager.AppSettings["FileManagerPassword"];
                string FileManagerDomain = ConfigurationManager.AppSettings["FileManagerDomain"];

                bool success = userFileMgmtAccount.impersonateValidUser(FileManagerAccount, FileManagerDomain, FileManagerPassword);

                if (success)
                {
                    if (File.Exists(FileName))
                    {
                        FileInfo oFile = new FileInfo(FileName);
                        using (FileStream fsSource = oFile.OpenRead())
                        {
                            byte[] bytes = new byte[fsSource.Length];

                            int numBytesToRead = (int)fsSource.Length;
                            int numBytesRead = 0;

                            while (numBytesToRead > 0)
                            {
                                // Read may return anything from 0 to numBytesToRead.
                                int n = fsSource.Read(bytes, numBytesRead, numBytesToRead);

                                // Break when the end of the file is reached.
                                if (n == 0)
                                    break;

                                numBytesRead += n;
                                numBytesToRead -= n;
                            }

                            if (document.FileExtension.ToUpper().Contains("PDF"))
                            {
                                retVal = bytes;
                            }
                            else
                            {
                                retVal = bytes;// MakePDF(FileName, document.FileExtension);
                            }
                            fsSource.Dispose();
                        }
                    }
                    else
                    {
                        throw new FileNotFoundException("Could not find the file specified. " + FileName, FileName);
                    }
                }
                else
                {
                    throw new Exception("Could not retrieve the file - user impersonation failed");
                }

                userFileMgmtAccount.undoImpersonation();
            }
            else
            {
                throw new IOException("File information was not given to be able to retrieve this file");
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
