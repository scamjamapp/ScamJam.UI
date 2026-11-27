namespace ScamJam.UI
{
    partial class NetworkProtectionUserControl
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
            networkProtection_Subtitle = new AntdUI.Label();
            networkProtection_Title = new AntdUI.Label();
            networkProtection_CategoriesSelectMultiple = new AntdUI.SelectMultiple();
            networkProtection_NetAllowListEditableTable = new AntdUI.EditableTable();
            SuspendLayout();
            // 
            // networkProtection_Subtitle
            // 
            networkProtection_Subtitle.Font = new Font("Segoe UI Variable Display Semib", 10F, FontStyle.Bold);
            networkProtection_Subtitle.Location = new Point(37, 160);
            networkProtection_Subtitle.Margin = new Padding(6);
            networkProtection_Subtitle.Name = "networkProtection_Subtitle";
            networkProtection_Subtitle.Size = new Size(742, 41);
            networkProtection_Subtitle.TabIndex = 10;
            networkProtection_Subtitle.Text = "Choose the network requests ScamJam should block.";
            networkProtection_Subtitle.TextAlign = ContentAlignment.TopLeft;
            // 
            // networkProtection_Title
            // 
            networkProtection_Title.Font = new Font("Segoe UI Variable Display Semib", 16.125F, FontStyle.Bold);
            networkProtection_Title.Location = new Point(37, 23);
            networkProtection_Title.Margin = new Padding(6);
            networkProtection_Title.Name = "networkProtection_Title";
            networkProtection_Title.Size = new Size(565, 124);
            networkProtection_Title.TabIndex = 9;
            networkProtection_Title.Text = "Network Protection";
            // 
            // networkProtection_CategoriesSelectMultiple
            // 
            networkProtection_CategoriesSelectMultiple.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            networkProtection_CategoriesSelectMultiple.Items.AddRange(new object[] { "Block remote access services", "Block scams/malware", "Block popups", "Block dynamic DNS", "Block DNS rebinding", "Block suspicious top level domains", "Block newly registered domains" });
            networkProtection_CategoriesSelectMultiple.Location = new Point(37, 318);
            networkProtection_CategoriesSelectMultiple.Margin = new Padding(6);
            networkProtection_CategoriesSelectMultiple.Name = "networkProtection_CategoriesSelectMultiple";
            networkProtection_CategoriesSelectMultiple.Size = new Size(466, 75);
            networkProtection_CategoriesSelectMultiple.TabIndex = 11;
            networkProtection_CategoriesSelectMultiple.Text = "Select categories...";
            // 
            // networkProtection_NetAllowListEditableTable
            // 
            networkProtection_NetAllowListEditableTable.Gap = 12;
            networkProtection_NetAllowListEditableTable.Location = new Point(515, 343);
            networkProtection_NetAllowListEditableTable.Margin = new Padding(6);
            networkProtection_NetAllowListEditableTable.Name = "networkProtection_NetAllowListEditableTable";
            networkProtection_NetAllowListEditableTable.Size = new Size(645, 462);
            networkProtection_NetAllowListEditableTable.TabIndex = 12;
            networkProtection_NetAllowListEditableTable.Text = "editableTable1";
            // 
            // NetworkProtectionUserControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(networkProtection_NetAllowListEditableTable);
            Controls.Add(networkProtection_CategoriesSelectMultiple);
            Controls.Add(networkProtection_Subtitle);
            Controls.Add(networkProtection_Title);
            Margin = new Padding(6);
            Name = "NetworkProtectionUserControl";
            Size = new Size(1173, 811);
            Tag = "";
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Label networkProtection_Subtitle;
        private AntdUI.Label networkProtection_Title;
        private AntdUI.SelectMultiple networkProtection_CategoriesSelectMultiple;
        private AntdUI.EditableTable networkProtection_NetAllowListEditableTable;
    }
}
