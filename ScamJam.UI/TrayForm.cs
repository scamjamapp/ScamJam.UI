using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ScamJam.UI
{
    public partial class TrayForm : AntdUI.BorderlessForm
    {
        public TrayForm()
        {
            InitializeComponent();
        }

        

        #region Overridden Members

        protected override void OnLoad(EventArgs e)
        {
            this.Location = new Point(Screen.PrimaryScreen.WorkingArea.Right - this.Width, Screen.PrimaryScreen.WorkingArea.Bottom - this.Height);

            base.OnLoad(e);
        }

        #endregion

        private SettingsForm _settings;
        private SettingsForm Settings
        {
            get { return _settings; }
            set { _settings = value; }
        }


        internal void ShowSettings()
        {
            if (Utilities.GetOpenFormInstance<TrayForm>() is not null)
            {
                Dispose();
            }
            if (Utilities.GetOpenFormInstance<SettingsForm>() is null)
            {
                using (Settings = new SettingsForm())
                    Settings.ShowDialog();
            }
            else
            {
                var s = Utilities.GetOpenFormInstance<SettingsForm>();
                if (s is not null)
                {
                    s.Activate();
                }
            }
        }

        private void trayForm_settingsButton_Click(object sender, EventArgs e)
        {
            ShowSettings();
        }
    }
}
