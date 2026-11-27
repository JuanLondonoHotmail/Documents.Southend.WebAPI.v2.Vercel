using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;

namespace MSE.Services.Documents.Southend.Security;

public static class ImpersonateUser
{
    private const int Logon32LogonInteractive = 2;
    private const int Logon32ProviderDefault = 0;

    [DllImport("advapi32.dll", EntryPoint = "LogonUserW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool LogonUser(
        string userName,
        string domain,
        string password,
        int logonType,
        int logonProvider,
        out SafeAccessTokenHandle token);

    public static bool TryRunAs<T>(string userName, string domain, string password, Func<T> action, out T result)
    {
        result = default;
        if (!OperatingSystem.IsWindows() || !LogonUser(
                userName,
                domain,
                password,
                Logon32LogonInteractive,
                Logon32ProviderDefault,
                out var token))
        {
            return false;
        }

        using (token)
        {
            result = WindowsIdentity.RunImpersonated(token, action);
            return true;
        }
    }
}
