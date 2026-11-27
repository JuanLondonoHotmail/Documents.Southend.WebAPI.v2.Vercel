using MSB.ACPM.Document.Data.Context;
using MSB.ACPM.Document.Data.Models;
using MSE.Services.Documents.Southend.Common.Model;
using MSE.Services.Documents.Southend.Converters;
using MSE.Services.Documents.Southend.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;

namespace MSE.Services.Documents.Southend.CEDM.Repository
{
    public class DocumentRepositoryCEDM : IDisposable
    {
        private readonly DbContext _context;
        private readonly IDocumentConverterAPI _documentConverter;

        public DocumentRepositoryCEDM(IDocumentConverterAPI documentConverter)
        {
            _context = new CEDMContext();
            _context.Configuration.AutoDetectChangesEnabled = false;
            _documentConverter = documentConverter;
        }

        public ICollection<tbl_CEDM_Document> SearchByUnitNumber(string unitNumber)
        {
            return _context.Set<tbl_CEDM_Document>().AsNoTracking().Where(d => d.HospitalNumber == unitNumber).ToList();
        }

        public ICollection<tbl_CEDM_Document> SearchByUnitNumberAndRecordType(string unitNumber, string[] recordTypes)
        {
            return _context.Set<tbl_CEDM_Document>().AsNoTracking().Where(d => d.HospitalNumber == unitNumber && recordTypes.Contains(d.DocumentType)).ToList();
        }

        public DocumentData GetDocumentById(int id, int index)
        {
            long identifier = long.Parse(id.ToString());

            var documentRecord = _context.Set<tbl_CEDM_Document>().AsNoTracking().Where(r => r.DocumentReferenceID == identifier).FirstOrDefault();

            return GetFileContent(documentRecord);
        }

        /// <summary>
        /// Gets DocumentData from CEDM File Share
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        private DocumentData GetFileContent(tbl_CEDM_Document document)
        {
            byte[] retVal = null;

            if (!document.SharePath.EndsWith("\\"))
                document.SharePath += "\\";

            string FileName = ConfigurationManager.AppSettings["CEDM_FileShare"] + document.SharePath + document.Filename;

            string FileExtension = document.Filename.Split('.').LastOrDefault().ToUpper();

            if (FileName != string.Empty)
            {
                string FileManagerAccount = ConfigurationManager.AppSettings["FileManagerAccount"];
                string FileManagerPassword = ConfigurationManager.AppSettings["FileManagerPassword"];
                string FileManagerDomain = ConfigurationManager.AppSettings["FileManagerDomain"];

                bool isImpersonationRequired = !string.IsNullOrWhiteSpace(FileManagerAccount);
                bool isDocumentAccessConfigured = !isImpersonationRequired;
                ImpersonateUser userFileMgmtAccount = new ImpersonateUser();

                if (isImpersonationRequired)
                {
                    isDocumentAccessConfigured = userFileMgmtAccount.impersonateValidUser(FileManagerAccount, FileManagerDomain, FileManagerPassword);
                }

                if (isDocumentAccessConfigured)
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


                            if (FileExtension.ToUpper().Contains("PDF"))
                            {
                                retVal = bytes;
                            }
                            else
                            {
                                var result = _documentConverter.DocumentToPDF(bytes, FileExtension);
                                if (result.Key)
                                {
                                    retVal = result.Value;
                                }
                                else
                                {
                                    throw new Exception("Could not convert document to PDF");
                                }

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

                if (isImpersonationRequired)
                {
                    userFileMgmtAccount.undoImpersonation();
                }
            }
            else
            {
                throw new IOException("File information was not given to be able to retrieve this file");
            }

            return new DocumentData()
            {
                fileData = Convert.ToBase64String(retVal),
                fileExtension = FileExtension,
                fileName = document.Filename,
                fileDeleted = false //Had to hardcode as CEDM has no deleted flag in Database.
            };

        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
