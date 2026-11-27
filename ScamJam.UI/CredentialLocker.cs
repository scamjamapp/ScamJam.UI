using AdysTech.CredentialManager;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ScamJam.UI
{
    internal static class CredentialLocker
    {
        private const string Prefix = "ScamJam:";

        internal static void StoreToken(string key, string token, string user = "token")
        {
            var cred = new NetworkCredential(user, token);
            CredentialManager.SaveCredentials($"{Prefix}{key}", cred,
                persistence: Persistence.LocalMachine);
        }

        internal static string? GetToken(string key)
        {
            return CredentialManager.GetCredentials($"{Prefix}{key}")?.Password;
        }

        internal static void RemoveToken(string key)
        {
            try { CredentialManager.RemoveCredentials($"{Prefix}{key}"); }
            catch (CredentialAPIException) { /* not found — already removed */ }
        }
    }
}
