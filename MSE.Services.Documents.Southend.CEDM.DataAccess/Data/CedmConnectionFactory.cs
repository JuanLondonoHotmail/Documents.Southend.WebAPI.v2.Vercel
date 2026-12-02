namespace MSE.Services.Documents.Southend.CEDM.DataAccess.Data
{
    using System.Configuration;
    using System.Data.SqlClient;

    public sealed class CedmConnectionFactory : IDbConnectionFactory
    {
        private const string ConnectionStringName = "CEDM";

        public SqlConnection CreateConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringName];
            if (settings == null)
            {
                throw new ConfigurationErrorsException(
                    $"Connection string '{ConnectionStringName}' is not defined in the host application configuration.");
            }

            return new SqlConnection(settings.ConnectionString);
        }
    }
}
