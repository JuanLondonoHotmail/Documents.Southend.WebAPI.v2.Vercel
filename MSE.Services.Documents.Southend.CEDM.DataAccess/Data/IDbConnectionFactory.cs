namespace MSE.Services.Documents.Southend.CEDM.DataAccess.Data
{
    using System.Data.SqlClient;

    public interface IDbConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
