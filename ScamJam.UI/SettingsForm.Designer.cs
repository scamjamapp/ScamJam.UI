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
            AntdUI.MenuItem menuItem1 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem2 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem3 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem4 = new AntdUI.MenuItem();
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
            settingsForm_PageHeader.Margin = new Padding(2, 1, 2, 1);
            settingsForm_PageHeader.MaximizeBox = false;
            settingsForm_PageHeader.Name = "settingsForm_PageHeader";
            settingsForm_PageHeader.ShowButton = true;
            settingsForm_PageHeader.Size = new Size(858, 30);
            settingsForm_PageHeader.SubText = "Settings";
            settingsForm_PageHeader.TabIndex = 0;
            settingsForm_PageHeader.Text = "ScamJam";
            // 
            // settingsForm_Menu
            // 
            settingsForm_Menu.Dock = DockStyle.Left;
            settingsForm_Menu.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            settingsForm_Menu.Gap = 14;
            menuItem1.IconSvg = "UserOutlined";
            menuItem1.Name = "trustedContacts";
            menuItem1.Text = "Trusted Contacts";
            menuItem2.IconSvg = "GlobalOutlined";
            menuItem2.Name = "networkProtection";
            menuItem2.Text = "Network Protection";
            menuItem3.IconSvg = "SafetyOutlined";
            menuItem3.Name = "scamProtection";
            menuItem3.Text = "Scam Protection";
            menuItem4.IconSvg = "InfoCircleOutlined";
            menuItem4.Name = "aboutScamJam";
            menuItem4.Text = "About ScamJam";
            settingsForm_Menu.Items.Add(menuItem1);
            settingsForm_Menu.Items.Add(menuItem2);
            settingsForm_Menu.Items.Add(menuItem3);
            settingsForm_Menu.Items.Add(menuItem4);
            settingsForm_Menu.Location = new Point(0, 30);
            settingsForm_Menu.Margin = new Padding(2, 1, 2, 1);
            settingsForm_Menu.Name = "settingsForm_Menu";
            settingsForm_Menu.Size = new Size(219, 401);
            settingsForm_Menu.TabIndex = 2;
            settingsForm_Menu.Text = "menu1";
            settingsForm_Menu.SelectChanged += settingsForm_Menu_SelectChanged;
            // 
            // settingsForm_FillPanel
            // 
            settingsForm_FillPanel.Dock = DockStyle.Fill;
            settingsForm_FillPanel.Location = new Point(219, 30);
            settingsForm_FillPanel.Name = "settingsForm_FillPanel";
            settingsForm_FillPanel.Size = new Size(639, 401);
            settingsForm_FillPanel.TabIndex = 3;
            settingsForm_FillPanel.Text = "panel1";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(858, 431);
            Controls.Add(settingsForm_FillPanel);
            Controls.Add(settingsForm_Menu);
            Controls.Add(settingsForm_PageHeader);
            Margin = new Padding(2, 1, 2, 1);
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