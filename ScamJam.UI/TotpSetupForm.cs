using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ScamJam.UI
{
    public partial class TotpSetupForm : AntdUI.Window
    {
        public TotpSetupForm()
        {
            InitializeComponent();

            SetQRCode();
        }

        private void SetQRCode()
        {
            byte[] qrCode = Array.Empty<byte>();
            try
            {
                qrCode = Totp.SetTotpSecret();
            }
            catch (Exception ex) 
            {
                Totp.HandleTotpError(true, ex);
                return;
            }

            using (var ms = new MemoryStream(qrCode))
            {
                totpSetupForm_QRimage3d1.Image = Image.FromStream(ms);

                if (totpSetupForm_QRimage3d1.Image is null)
                {
                    Totp.HandleTotpError(true, new ArgumentNullException("totpSetupForm_QRimage3d1.Image is null"));
                    return;
                }
            }
        }
            
        private void totpSetupForm_CancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void totpSetupForm_ApplyButton_Click(object sender, EventArgs e)
        {
            string userCode = totpSetupForm_TotpCodeInput.Text;

            bool totpResult;

            try
            {
                totpResult = Totp.ValidateTotpCode(userCode);
            }
            catch (ArgumentException ex) 
            {
                Totp.HandleTotpError(true, ex);
                return;
            }
            
            if (totpResult == false)
            {
                Totp.HandleTotpValidationFail();
                return;
            }  
            else
            {
                Close();
            }

        }

        private void TotpSetupForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            bool totpEnabled = Properties.Settings.Default.totpEnabled;

            if (totpEnabled == false)
            {
                Totp.ClearSecret("ScamJamTotpKey");
            }
        }
    }
}
