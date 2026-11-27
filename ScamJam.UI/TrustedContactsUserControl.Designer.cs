namespace ScamJam.UI
{
    partial class TrustedContactsUserControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            trustedContacts_EmailDropdown = new AntdUI.Dropdown();
            trustedContacts_ContactsEditableTable = new AntdUI.EditableTable();
            trustedContacts_EmailSignoutButton = new AntdUI.Button();
            trustedContacts_Title = new AntdUI.Label();
            trustedContacts_Subtitle = new AntdUI.Label();
            SuspendLayout();
            // 
            // trustedContacts_EmailDropdown
            // 
            trustedContacts_EmailDropdown.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trustedContacts_EmailDropdown.Items.AddRange(new object[] { "Gmail", "iCloud", "Outlook.com" });
            trustedContacts_EmailDropdown.Location = new Point(37, 318);
            trustedContacts_EmailDropdown.Margin = new Padding(6);
            trustedContacts_EmailDropdown.Name = "trustedContacts_EmailDropdown";
            trustedContacts_EmailDropdown.Size = new Size(340, 75);
            trustedContacts_EmailDropdown.TabIndex = 4;
            trustedContacts_EmailDropdown.Text = "Choose your email provider...";
            // 
            // trustedContacts_ContactsEditableTable
            // 
            trustedContacts_ContactsEditableTable.Gap = 12;
            trustedContacts_ContactsEditableTable.Location = new Point(578, 318);
            trustedContacts_ContactsEditableTable.Margin = new Padding(6);
            trustedContacts_ContactsEditableTable.Name = "trustedContacts_ContactsEditableTable";
            trustedContacts_ContactsEditableTable.Size = new Size(587, 540);
            trustedContacts_ContactsEditableTable.TabIndex = 5;
            trustedContacts_ContactsEditableTable.Text = "editableTable1";
            // 
            // trustedContacts_EmailSignoutButton
            // 
            trustedContacts_EmailSignoutButton.Enabled = false;
            trustedContacts_EmailSignoutButton.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trustedContacts_EmailSignoutButton.Location = new Point(37, 665);
            trustedContacts_EmailSignoutButton.Margin = new Padding(6);
            trustedContacts_EmailSignoutButton.Name = "trustedContacts_EmailSignoutButton";
            trustedContacts_EmailSignoutButton.Size = new Size(340, 98);
            trustedContacts_EmailSignoutButton.TabIndex = 6;
            trustedContacts_EmailSignoutButton.Text = "Sign out of email";
            // 
            // trustedContacts_Title
            // 
            trustedContacts_Title.Font = new Font("Segoe UI Variable Display Semib", 16.125F, FontStyle.Bold);
            trustedContacts_Title.Location = new Point(37, 23);
            trustedContacts_Title.Margin = new Padding(6);
            trustedContacts_Title.Name = "trustedContacts_Title";
            trustedContacts_Title.Size = new Size(340, 124);
            trustedContacts_Title.TabIndex = 7;
            trustedContacts_Title.Text = "Trusted Contacts";
            // 
            // trustedContacts_Subtitle
            // 
            trustedContacts_Subtitle.Font = new Font("Segoe UI Variable Display Semib", 10F, FontStyle.Bold);
            trustedContacts_Subtitle.Location = new Point(37, 160);
            trustedContacts_Subtitle.Margin = new Padding(6);
            trustedContacts_Subtitle.Name = "trustedContacts_Subtitle";
            trustedContacts_Subtitle.Size = new Size(921, 108);
            trustedContacts_Subtitle.TabIndex = 8;
            trustedContacts_Subtitle.Text = "Configure ScamJam to send email alerts to trusted contacts\r\nwhen you are at risk of being scammed";
            trustedContacts_Subtitle.TextAlign = ContentAlignment.TopLeft;
            // 
            // TrustedContactsUserControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(trustedContacts_Subtitle);
            Controls.Add(trustedContacts_Title);
            Controls.Add(trustedContacts_EmailSignoutButton);
            Controls.Add(trustedContacts_ContactsEditableTable);
            Controls.Add(trustedContacts_EmailDropdown);
            Margin = new Padding(6);
            Name = "TrustedContactsUserControl";
            Size = new Size(1173, 811);
            Tag = "";
            ResumeLayout(false);
        }

        #endregion


        private AntdUI.Dropdown trustedContacts_EmailDropdown;
        private AntdUI.EditableTable trustedContacts_ContactsEditableTable;
        private AntdUI.Button trustedContacts_EmailSignoutButton;
        private AntdUI.Label trustedContacts_Title;
        private AntdUI.Label trustedContacts_Subtitle;
    }
}
