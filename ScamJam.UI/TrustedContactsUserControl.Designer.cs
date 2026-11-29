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
            trustedContacts_EmailDropdown.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trustedContacts_EmailDropdown.Items.AddRange(new object[] { "Gmail", "iCloud", "Outlook.com" });
            trustedContacts_EmailDropdown.Location = new Point(20, 149);
            trustedContacts_EmailDropdown.Name = "trustedContacts_EmailDropdown";
            trustedContacts_EmailDropdown.Size = new Size(183, 35);
            trustedContacts_EmailDropdown.TabIndex = 4;
            trustedContacts_EmailDropdown.Text = "Choose your email provider...";
            // 
            // trustedContacts_ContactsEditableTable
            // 
            trustedContacts_ContactsEditableTable.Gap = 12;
            trustedContacts_ContactsEditableTable.Location = new Point(311, 149);
            trustedContacts_ContactsEditableTable.Name = "trustedContacts_ContactsEditableTable";
            trustedContacts_ContactsEditableTable.Size = new Size(316, 253);
            trustedContacts_ContactsEditableTable.TabIndex = 5;
            trustedContacts_ContactsEditableTable.Text = "editableTable1";
            // 
            // trustedContacts_EmailSignoutButton
            // 
            trustedContacts_EmailSignoutButton.Enabled = false;
            trustedContacts_EmailSignoutButton.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            trustedContacts_EmailSignoutButton.Location = new Point(20, 312);
            trustedContacts_EmailSignoutButton.Name = "trustedContacts_EmailSignoutButton";
            trustedContacts_EmailSignoutButton.Size = new Size(183, 46);
            trustedContacts_EmailSignoutButton.TabIndex = 6;
            trustedContacts_EmailSignoutButton.Text = "Sign out of email";
            // 
            // trustedContacts_Title
            // 
            trustedContacts_Title.Font = new Font("Segoe UI Variable Display Semib", 16.125F, FontStyle.Bold);
            trustedContacts_Title.Location = new Point(20, 11);
            trustedContacts_Title.Name = "trustedContacts_Title";
            trustedContacts_Title.Size = new Size(183, 58);
            trustedContacts_Title.TabIndex = 7;
            trustedContacts_Title.Text = "Trusted Contacts";
            // 
            // trustedContacts_Subtitle
            // 
            trustedContacts_Subtitle.Font = new Font("Segoe UI Variable Text Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            trustedContacts_Subtitle.Location = new Point(20, 75);
            trustedContacts_Subtitle.Name = "trustedContacts_Subtitle";
            trustedContacts_Subtitle.Size = new Size(496, 51);
            trustedContacts_Subtitle.TabIndex = 8;
            trustedContacts_Subtitle.Text = "Configure ScamJam to send email alerts to trusted contacts\r\nwhen you are at risk of being scammed";
            trustedContacts_Subtitle.TextAlign = ContentAlignment.TopLeft;
            // 
            // TrustedContactsUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(trustedContacts_Subtitle);
            Controls.Add(trustedContacts_Title);
            Controls.Add(trustedContacts_EmailSignoutButton);
            Controls.Add(trustedContacts_ContactsEditableTable);
            Controls.Add(trustedContacts_EmailDropdown);
            Name = "TrustedContactsUserControl";
            Size = new Size(632, 380);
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
