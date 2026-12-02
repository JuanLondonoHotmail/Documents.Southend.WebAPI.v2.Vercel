namespace MSE.Services.Documents.Southend.CEDM.DataAccess.Repositories
{
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Threading.Tasks;
    using Dapper;
    using MSB.ACPM.Document.Data.Models;
    using MSE.Services.Documents.Southend.CEDM.DataAccess.Data;

    public sealed class DocumentRepository : IDocumentRepository
    {
        private const string TableName = "tbl_CEDM_Document";
        private const string KeyColumn = "DocumentReferenceID";

        private static readonly string[] WritableColumns =
        {
            "HospitalNumber",
            "NHSNumber",
            "PatientSurname",
            "PatientForename",
            "DOB",
            "Gender",
            "SeniorCons_WinID",
            "Department",
            "Speciality_Clinic",
            "DateofCreation",
            "DocumentType",
            "ClinicDate",
            "DocumentXML",
            "LetterCreator_WinID",
            "Author_WinID",
            "SharePath",
            "Filename",
            "DictNotSig"
        };

        private static readonly string SelectSql =
            $"SELECT {KeyColumn}, {string.Join(", ", WritableColumns)} FROM {TableName}";

        private static readonly string InsertSql =
            $"INSERT INTO {TableName} ({string.Join(", ", WritableColumns)}) " +
            $"VALUES ({string.Join(", ", WritableColumns.Select(column => "@" + column))}); " +
            "SELECT CAST(SCOPE_IDENTITY() AS bigint);";

        private static readonly string UpdateSql =
            $"UPDATE {TableName} SET {string.Join(", ", WritableColumns.Select(column => column + " = @" + column))} " +
            $"WHERE {KeyColumn} = @{KeyColumn};";

        private readonly IDbConnectionFactory _connectionFactory;

        public DocumentRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<tbl_CEDM_Document> GetByIdAsync(long documentReferenceId)
        {
            using (SqlConnection connection = await OpenConnectionAsync())
            {
                return await connection.QuerySingleOrDefaultAsync<tbl_CEDM_Document>(
                    $"{SelectSql} WHERE {KeyColumn} = @DocumentReferenceId",
                    new { DocumentReferenceId = documentReferenceId });
            }
        }

        public async Task<IReadOnlyList<tbl_CEDM_Document>> GetByHospitalNumberAsync(string hospitalNumber)
        {
            using (SqlConnection connection = await OpenConnectionAsync())
            {
                IEnumerable<tbl_CEDM_Document> documents = await connection.QueryAsync<tbl_CEDM_Document>(
                    $"{SelectSql} WHERE HospitalNumber = @HospitalNumber ORDER BY DateofCreation DESC",
                    new { HospitalNumber = hospitalNumber });

                return documents.ToList();
            }
        }

        public async Task<long> InsertAsync(tbl_CEDM_Document document)
        {
            using (SqlConnection connection = await OpenConnectionAsync())
            {
                return await connection.ExecuteScalarAsync<long>(InsertSql, document);
            }
        }

        public async Task<bool> UpdateAsync(tbl_CEDM_Document document)
        {
            using (SqlConnection connection = await OpenConnectionAsync())
            {
                int rowsAffected = await connection.ExecuteAsync(UpdateSql, document);
                return rowsAffected > 0;
            }
        }

        private async Task<SqlConnection> OpenConnectionAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            try
            {
                await connection.OpenAsync();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
