using AdysTech.CredentialManager;
using OtpNet;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ScamJam.UI
{
    internal static class Totp
    {
     
        internal static SecretState IsSecretPresent(string secret)
        {

            try
            {
                var token = CredentialLocker.GetToken(secret);
                if (token is null)
                {
                    return SecretState.NotPresent;
                }
                else
                {
                    return SecretState.Present;
                }
            }
            catch (ArgumentNullException)
            {
                return SecretState.NotPresent;
            }
            catch (CredentialAPIException)
            {
                throw;
            }
        }

        internal static void ClearSecret(string secret)
        {
            CredentialLocker.RemoveToken(secret);
        }

        internal static byte[] SetTotpSecret()
        {

            SecretState totpState;

            try
            {
                totpState = IsSecretPresent("ScamJamTotpKey");
            }
            catch
            {
                throw;
            }

            if (totpState == SecretState.NotPresent)
            {
                byte[] key = KeyGeneration.GenerateRandomKey(20);
                string keyAsBase32 = Base32Encoding.ToString(key);

                try
                {
                    CredentialLocker.StoreToken("ScamJamTotpKey", keyAsBase32);
                }
                catch
                {
                    throw;
                }

                string issuer = "ScamJam";
                string otpAuthUri =
                    $"otpauth://totp/{issuer}:{Uri.EscapeDataString(Environment.UserName)}" +
                    $"?secret={keyAsBase32}" +
                    $"&issuer={issuer}";

                var qrCode = QrCodeGenerator(otpAuthUri);
                return qrCode;
            } 
            else
            {
                throw new InvalidOperationException("TOTP secret is already present.");
            }
        }

        internal static void InitLastTimeWindowSecret(long timeWindow) //Only call during first time totp setup.
        {
            SecretState lastTimeWindowState;

            try
            {
                lastTimeWindowState = IsSecretPresent("ScamJamLastTimeWindow");
            }
            catch
            {
                throw;
            }

            if (lastTimeWindowState == SecretState.Present)
            {
                ClearSecret("ScamJamLastTimeWindow");
            }

            CredentialLocker.StoreToken("ScamJamLastTimeWindow", timeWindow.ToString());

            Properties.Settings.Default.totpEnabled = true;
            Properties.Settings.Default.Save();
        }

        internal static void SetLastTimeWindowSecret(long timeWindow)
        {
            SecretState lastTimeWindowState;

            try
            {
                lastTimeWindowState = IsSecretPresent("ScamJamLastTimeWindow");
            }
            catch
            {
                throw;
            }

            if (lastTimeWindowState == SecretState.NotPresent)
            {
                throw new InvalidOperationException("lastTimeWindowState is missing");
            }

            var oldTimeWindow = CredentialLocker.GetToken("ScamJamLastTimeWindow");

            if (!long.TryParse(oldTimeWindow, out long oldTimeWindowAsLong))
            {
                throw new NullReferenceException("long.TryParse failed to parse oldTimeWindow");
            }

            if (timeWindow <= oldTimeWindowAsLong)
            {
                throw new InvalidOperationException("timeWindow is behind oldTimeWindow");
            }

            ClearSecret("ScamJamLastTimeWindow");

            CredentialLocker.StoreToken("ScamJamLastTimeWindow", timeWindow.ToString());

        }

        internal static bool ValidateTotpCode(string userCode)
        {

            SecretState totpState;

            try
            {
                totpState = IsSecretPresent("ScamJamTotpKey");
            }
            catch
            {
                throw;
            }
            

            if (totpState == SecretState.NotPresent)
            {
                throw new InvalidOperationException("Totp secret is missing");
            }
            else if (totpState == SecretState.Invalid)
            {
                throw new InvalidOperationException("Error accessing totp secret");
            }

            string? keyAsBase32 = CredentialLocker.GetToken("ScamJamTotpKey");
            byte[] key = Base32Encoding.ToBytes(keyAsBase32);

            var totp = new OtpNet.Totp(key);

            bool isValid = totp.VerifyTotp(userCode, out long timeStepMatched, VerificationWindow.RfcSpecifiedNetworkDelay);

            if (Properties.Settings.Default.totpEnabled)
            {
                try
                {
                    SetLastTimeWindowSecret(timeStepMatched);
                }
                catch
                {
                    throw;
                }
            }
            else
            {
                try
                {
                    InitLastTimeWindowSecret(timeStepMatched);
                }
                catch
                {
                    throw;
                }
            }

            return isValid;
        }

        internal static void HandleTotpError(bool isSetupError, Exception ex)
        {
            string message = "";
            if (isSetupError)
            {
                message = "An error occured during Safety Code setup: ";
            }
            else
            {
                message = "An error while loading Safety Code: ";
            }
            ClearSecret("ScamJamTotpKey");
            ScamJamModal.ShowErrorModal(message, ex);
        }

        internal static void HandleTotpValidationFail()
        {
            var message = "The validation code was incorrect.";
            ScamJamModal.ShowErrorModal(message);
        }

        internal enum SecretState //TODO: This can be a bool, no need to be a enum
        {
            Present,
            NotPresent,
            Invalid
        }

        internal static byte[] QrCodeGenerator(string otpAuthUri)
        {
            QRCodeGenerator codeGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData =
                codeGenerator.CreateQrCode(
                    otpAuthUri,
                    QRCodeGenerator.ECCLevel.Q
                );
            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrCodeBytes = qrCode.GetGraphic(20);
           
            return qrCodeBytes;
        }

    }
}

