using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ScamJam.UI
{
    public partial class SettingsForm : AntdUI.Window
    {
        public SettingsForm()
        {
            InitializeComponent();
            //SetSafetyCodeButtonText();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            this.Activate();
        }

        //TODO switch based off of tag instead of display text
        private void settingsForm_Menu_SelectChanged(object sender, AntdUI.MenuSelectEventArgs e)
        {
            UserControl? controlToDisplay = e.Value.Text switch
            {
                "Trusted Contacts" => new TrustedContactsUserControl(),
                "Network Protection" => new NetworkProtectionUserControl(),
                "Scam Protection" => new ScamProtectionUserControl(),
                "About ScamJam" => new AboutScamJamUserControl(),
                _ => null
            };
            if (controlToDisplay == null) return;

            foreach (Control c in settingsForm_FillPanel.Controls) c.Dispose();
            settingsForm_FillPanel.Controls.Clear();

            controlToDisplay.Dock = DockStyle.Fill;
            settingsForm_FillPanel.Controls.Add(controlToDisplay);
        }

        //private void SetSafetyCodeButtonText()
        //{
        //    var totpState = Totp.IsTotpSecretPresent();

        //    if (totpState == Totp.TotpState.NotPresent)
        //    {
        //        this.safetyCodeButton.Text = "Enable safety code";
        //    }
        //    else if (totpState == Totp.TotpState.NotPresent)
        //    {
        //        this.safetyCodeButton.Text = "Disable safety code";
        //    }
        //    else if (totpState == Totp.TotpState.Invalid)
        //    {
        //        Totp.HandleTotpInvalidState();
        //    }
        //}

        //private void safetyCodeButton_Click(object sender, EventArgs e)
        //{
        //    var totpState = Totp.IsTotpSecretPresent();

        //    if (totpState == Totp.TotpState.NotPresent)
        //    {
        //        var qrCode = Totp.SetTotpSecret();

        //    }
        //    else if (totpState == Totp.TotpState.NotPresent)
        //    {
        //        this.safetyCodeButton.Text = "Disable safety code";
        //    }

        //}
    }
}
