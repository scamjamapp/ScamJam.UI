using AdysTech.CredentialManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ScamJam.UI
{
    public partial class ScamProtectionUserControl : UserControl
    {

        private Totp.SecretState _totpState; //TODO: This should not be shared through the whole class
        private Totp.SecretState TotpState
        {
            get {  return _totpState; }
            set { _totpState = value; }
        }

        private TotpSetupForm? _totpSetup;
        private TotpSetupForm? TotpSetup
        {
            get { return _totpSetup; }
            set { _totpSetup = value; }
        }

        public ScamProtectionUserControl()
        {
            InitializeComponent();
            SetSafetyCodeButtonText();
        }

        private void SetSafetyCodeButtonText()
        {
            if (!Properties.Settings.Default.totpEnabled)
            {
                scamProtection_safetyCodeButton.Text = "Enable safety code";
            }
            else if (Properties.Settings.Default.totpEnabled)
            {
                scamProtection_safetyCodeButton.Text = "Disable safety code";
            }

        }

        private void scamProtection_safetyCodeButton_Click(object sender, EventArgs e)
        {
            try
            {
                TotpState = Totp.IsSecretPresent("ScamJamTotpKey");
            }
            catch (CredentialAPIException ex)
            {
                Totp.HandleTotpError(false, ex);
                return;
            }
            

            if (!Properties.Settings.Default.totpEnabled)
            {

                if (Utilities.GetOpenFormInstance<TotpSetupForm>() is null)
                {
                    TotpSetup = new TotpSetupForm();
                    TotpSetup.Show();
                    TotpSetup.Activate();
                }
                else
                {
                    TotpSetup = (TotpSetupForm?)Utilities.GetOpenFormInstance<TotpSetupForm>();
                    if (TotpSetup != null)
                    {
                        TotpSetup.Activate();
                    }
                    else
                    {
                        return; //They can find it themselves.
                    }
                }

                TotpSetup.FormClosed += (sender, e) =>
                {
                    SetSafetyCodeButtonText();
                };
            }
            else if (Properties.Settings.Default.totpEnabled)
            {
                //Code to disable safety code
                Console.WriteLine("Code to disable safety code goes here");
                return;
            }
            }
        }
    }
