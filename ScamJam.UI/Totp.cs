using AdysTech.CredentialManager;
using OtpNet;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace ScamJam.UI
{
    internal static class Totp
    {
     
        internal static TotpState IsTotpSecretPresent()
        {

            try
            {
                CredentialLocker.GetToken("ScamJamTotp");
                return TotpState.Present;
            }
            catch (ArgumentNullException)
            {
                return TotpState.NotPresent;
            }
            catch (CredentialAPIException)
            {
                return TotpState.Invalid;
            }
        }

        internal static byte[] SetTotpSecret()
        {
            var totpState = IsTotpSecretPresent();
            if (totpState == TotpState.NotPresent)
            {
                byte[] key = KeyGeneration.GenerateRandomKey(20);
                string keyAsBase32 =Base32Encoding.ToString(key);

                try
                {
                    CredentialLocker.StoreToken("scamjam", keyAsBase32);
                }
                catch
                {
                    throw;
                }

                string issuer = "CSP";
                string otpAuthUri =
                    $"otpauth://totp/{issuer}:{keyAsBase32}" +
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

        internal static byte[] QrCodeGenerator(string otpAuthUri)
        {
            QRCodeGenerator codeGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData =
                codeGenerator.CreateQrCode(
                    otpAuthUri,
                    QRCodeGenerator.ECCLevel.Q
                );
            PngByteQRCode qrCode =
                new PngByteQRCode(qrCodeData);
            byte[] qrCodeBytes =
                qrCode.GetGraphic(20);
            string path =
                Path.GetFullPath("totp-qr.png");
            File.WriteAllBytes(path, qrCodeBytes);
            Console.WriteLine(
                $"QR code generated at: {path}"
            );
            return qrCodeBytes;
        }

        internal static void ClearTotpSecret()
        {
            CredentialLocker.RemoveToken("ScamJamTotp");
        }

        internal static void HandleTotpInvalidState()
        {
            
            
                //TODO: alert Trusted Contacts here
                const string message = "An error occured in Safety Code. This could be due to tampering. Safety Code has been disabled.";
                const string caption = "Safety Code Error";
                var result = MessageBox.Show(message, caption,
                                             MessageBoxButtons.OK,
                                             MessageBoxIcon.Error);


            CredentialLocker.RemoveToken("ScamJamTotp");

        }

        internal enum TotpState
        {
            Present,
            NotPresent,
            Invalid
        }
    }
}

