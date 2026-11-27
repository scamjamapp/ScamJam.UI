namespace ScamJam.UI
{
    partial class SettingsForm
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
            AntdUI.MenuItem menuItem5 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem6 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem7 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem8 = new AntdUI.MenuItem();
            settingsForm_PageHeader = new AntdUI.PageHeader();
            settingsForm_Menu = new AntdUI.Menu();
            settingsForm_FillPanel = new AntdUI.Panel();
            SuspendLayout();
            // 
            // settingsForm_PageHeader
            // 
            settingsForm_PageHeader.Dock = DockStyle.Top;
            settingsForm_PageHeader.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            settingsForm_PageHeader.Icon = Properties.Resources.IconNeutralPng;
            settingsForm_PageHeader.Location = new Point(0, 0);
            settingsForm_PageHeader.Margin = new Padding(4, 2, 4, 2);
            settingsForm_PageHeader.Name = "settingsForm_PageHeader";
            settingsForm_PageHeader.ShowButton = true;
            settingsForm_PageHeader.Size = new Size(1580, 64);
            settingsForm_PageHeader.SubText = "Settings";
            settingsForm_PageHeader.TabIndex = 0;
            settingsForm_PageHeader.Text = "ScamJam";
            // 
            // settingsForm_Menu
            // 
            settingsForm_Menu.Dock = DockStyle.Left;
            settingsForm_Menu.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            settingsForm_Menu.Gap = 14;
            menuItem5.IconSvg = "UserOutlined";
            menuItem5.Text = "Trusted Contacts";
            menuItem6.IconSvg = "GlobalOutlined";
            menuItem6.Text = "Network Protection";
            menuItem7.IconSvg = "SafetyOutlined";
            menuItem7.Text = "Scam Protection";
            menuItem8.IconSvg = "InfoCircleOutlined";
            menuItem8.Text = "About ScamJam";
            settingsForm_Menu.Items.Add(menuItem5);
            settingsForm_Menu.Items.Add(menuItem6);
            settingsForm_Menu.Items.Add(menuItem7);
            settingsForm_Menu.Items.Add(menuItem8);
            settingsForm_Menu.Location = new Point(0, 64);
            settingsForm_Menu.Margin = new Padding(4, 2, 4, 2);
            settingsForm_Menu.Name = "settingsForm_Menu";
            settingsForm_Menu.Size = new Size(407, 811);
            settingsForm_Menu.TabIndex = 2;
            settingsForm_Menu.Text = "menu1";
            settingsForm_Menu.SelectChanged += settingsForm_Menu_SelectChanged;
            // 
            // settingsForm_FillPanel
            // 
            settingsForm_FillPanel.Dock = DockStyle.Fill;
            settingsForm_FillPanel.Location = new Point(407, 64);
            settingsForm_FillPanel.Margin = new Padding(6);
            settingsForm_FillPanel.Name = "settingsForm_FillPanel";
            settingsForm_FillPanel.Size = new Size(1173, 811);
            settingsForm_FillPanel.TabIndex = 3;
            settingsForm_FillPanel.Text = "panel1";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1580, 875);
            Controls.Add(settingsForm_FillPanel);
            Controls.Add(settingsForm_Menu);
            Controls.Add(settingsForm_PageHeader);
            Margin = new Padding(4, 2, 4, 2);
            Name = "SettingsForm";
            Resizable = false;
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader settingsForm_PageHeader;
        private AntdUI.Menu settingsForm_Menu;
        private AntdUI.Panel settingsForm_FillPanel;
    }
}