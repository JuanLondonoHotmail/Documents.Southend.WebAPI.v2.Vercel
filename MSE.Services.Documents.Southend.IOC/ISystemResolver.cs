namespace MSE.Services.Documents.Southend.IOC
{
    /// <summary>
    /// Resolve the current system i.e. which hospital the requests are coming from.
    /// </summary>
    public interface ISystemResolver
    {
        string GetSystemName();
    }
}
