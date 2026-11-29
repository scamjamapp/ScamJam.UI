namespace ScamJam.UI
{
    partial class ScamProtectionUserControl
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
            scamProtection_Subtitle = new AntdUI.Label();
            scamProtection_Title = new AntdUI.Label();
            scamProtection_ExecAllowListEditableTable = new AntdUI.EditableTable();
            scamProtection_AllowSystemToolsButton = new AntdUI.Button();
            scamProtection_safetyCodeButton = new AntdUI.Button();
            SuspendLayout();
            // 
            // scamProtection_Subtitle
            // 
            scamProtection_Subtitle.Font = new Font("Segoe UI Variable Text Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            scamProtection_Subtitle.Location = new Point(37, 160);
            scamProtection_Subtitle.Margin = new Padding(6, 6, 6, 6);
            scamProtection_Subtitle.Name = "scamProtection_Subtitle";
            scamProtection_Subtitle.Size = new Size(641, 41);
            scamProtection_Subtitle.TabIndex = 10;
            scamProtection_Subtitle.Text = "Choose which software ScamJam should block.";
            scamProtection_Subtitle.TextAlign = ContentAlignment.TopLeft;
            // 
            // scamProtection_Title
            // 
            scamProtection_Title.Font = new Font("Segoe UI Variable Display Semib", 16.125F, FontStyle.Bold);
            scamProtection_Title.Location = new Point(37, 23);
            scamProtection_Title.Margin = new Padding(6, 6, 6, 6);
            scamProtection_Title.Name = "scamProtection_Title";
            scamProtection_Title.Size = new Size(342, 124);
            scamProtection_Title.TabIndex = 9;
            scamProtection_Title.Text = "Scam Protection";
            // 
            // scamProtection_ExecAllowListEditableTable
            // 
            scamProtection_ExecAllowListEditableTable.Gap = 12;
            scamProtection_ExecAllowListEditableTable.Location = new Point(6, 235);
            scamProtection_ExecAllowListEditableTable.Margin = new Padding(6, 6, 6, 6);
            scamProtection_ExecAllowListEditableTable.Name = "scamProtection_ExecAllowListEditableTable";
            scamProtection_ExecAllowListEditableTable.Size = new Size(1176, 386);
            scamProtection_ExecAllowListEditableTable.TabIndex = 11;
            scamProtection_ExecAllowListEditableTable.Text = "editableTable1";
            // 
            // scamProtection_AllowSystemToolsButton
            // 
            scamProtection_AllowSystemToolsButton.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            scamProtection_AllowSystemToolsButton.Location = new Point(37, 659);
            scamProtection_AllowSystemToolsButton.Margin = new Padding(6, 6, 6, 6);
            scamProtection_AllowSystemToolsButton.Name = "scamProtection_AllowSystemToolsButton";
            scamProtection_AllowSystemToolsButton.Size = new Size(427, 98);
            scamProtection_AllowSystemToolsButton.TabIndex = 12;
            scamProtection_AllowSystemToolsButton.Text = "Temporarily allow system tools";
            // 
            // scamProtection_safetyCodeButton
            // 
            scamProtection_safetyCodeButton.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            scamProtection_safetyCodeButton.Location = new Point(475, 659);
            scamProtection_safetyCodeButton.Margin = new Padding(6, 6, 6, 6);
            scamProtection_safetyCodeButton.Name = "scamProtection_safetyCodeButton";
            scamProtection_safetyCodeButton.Size = new Size(303, 98);
            scamProtection_safetyCodeButton.TabIndex = 13;
            scamProtection_safetyCodeButton.Tag = "";
            scamProtection_safetyCodeButton.Text = "Enable safety code";
            scamProtection_safetyCodeButton.Click += scamProtection_safetyCodeButton_Click;
            // 
            // ScamProtectionUserControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(scamProtection_safetyCodeButton);
            Controls.Add(scamProtection_AllowSystemToolsButton);
            Controls.Add(scamProtection_ExecAllowListEditableTable);
            Controls.Add(scamProtection_Subtitle);
            Controls.Add(scamProtection_Title);
            Margin = new Padding(6, 6, 6, 6);
            Name = "ScamProtectionUserControl";
            Size = new Size(1174, 811);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Label scamProtection_Subtitle;
        private AntdUI.Label scamProtection_Title;
        private AntdUI.EditableTable scamProtection_ExecAllowListEditableTable;
        private AntdUI.Button scamProtection_AllowSystemToolsButton;
        private AntdUI.Button scamProtection_safetyCodeButton;
    }
}
