namespace ScamJam.UI
{
    partial class TrayForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            trayForm_Title = new AntdUI.Label();
            trayForm_PrimarySwitch = new AntdUI.Switch();
            trayForm_ScamJamStatus = new AntdUI.Label();
            trayForm_settingsButton = new AntdUI.Button();
            SuspendLayout();
            // 
            // trayForm_Title
            // 
            trayForm_Title.Font = new Font("Goldman", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trayForm_Title.Location = new Point(108, 134);
            trayForm_Title.Margin = new Padding(4, 2, 4, 2);
            trayForm_Title.Name = "trayForm_Title";
            trayForm_Title.Size = new Size(496, 156);
            trayForm_Title.TabIndex = 0;
            trayForm_Title.Text = "ScamJam";
            trayForm_Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // trayForm_PrimarySwitch
            // 
            trayForm_PrimarySwitch.Location = new Point(206, 352);
            trayForm_PrimarySwitch.Margin = new Padding(4, 2, 4, 2);
            trayForm_PrimarySwitch.Name = "trayForm_PrimarySwitch";
            trayForm_PrimarySwitch.Size = new Size(303, 177);
            trayForm_PrimarySwitch.TabIndex = 1;
            trayForm_PrimarySwitch.Text = "switch1";
            // 
            // trayForm_ScamJamStatus
            // 
            trayForm_ScamJamStatus.Font = new Font("Segoe UI Variable Display Semib", 14F, FontStyle.Bold);
            trayForm_ScamJamStatus.Location = new Point(11, 580);
            trayForm_ScamJamStatus.Margin = new Padding(4, 2, 4, 2);
            trayForm_ScamJamStatus.Name = "trayForm_ScamJamStatus";
            trayForm_ScamJamStatus.Size = new Size(691, 252);
            trayForm_ScamJamStatus.TabIndex = 2;
            trayForm_ScamJamStatus.Text = "ScamJam is disabled";
            trayForm_ScamJamStatus.TextAlign = ContentAlignment.TopCenter;
            // 
            // trayForm_settingsButton
            // 
            trayForm_settingsButton.Font = new Font("Segoe UI Variable Display Semib", 11F, FontStyle.Bold);
            trayForm_settingsButton.Location = new Point(206, 864);
            trayForm_settingsButton.Margin = new Padding(4, 2, 4, 2);
            trayForm_settingsButton.Name = "trayForm_settingsButton";
            trayForm_settingsButton.Size = new Size(303, 105);
            trayForm_settingsButton.TabIndex = 3;
            trayForm_settingsButton.Text = "Open settings";
            trayForm_settingsButton.Click += trayForm_settingsButton_Click;
            // 
            // TrayForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(713, 1007);
            Controls.Add(trayForm_settingsButton);
            Controls.Add(trayForm_ScamJamStatus);
            Controls.Add(trayForm_PrimarySwitch);
            Controls.Add(trayForm_Title);
            Dark = true;
            Margin = new Padding(4, 2, 4, 2);
            Mode = AntdUI.TAMode.Dark;
            Name = "TrayForm";
            Resizable = false;
            ShowInTaskbar = false;
            Text = "ScamJam";
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Label trayForm_Title;
        private AntdUI.Switch trayForm_PrimarySwitch;
        private AntdUI.Label trayForm_ScamJamStatus;
        private AntdUI.Button trayForm_settingsButton;
    }
}