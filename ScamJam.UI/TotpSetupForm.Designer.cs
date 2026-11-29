namespace ScamJam.UI
{
    partial class TotpSetupForm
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
            AntdUI.HyperlinkLabel.LinkAppearance linkAppearance3 = new AntdUI.HyperlinkLabel.LinkAppearance();
            AntdUI.HyperlinkLabel.LinkAppearance linkAppearance4 = new AntdUI.HyperlinkLabel.LinkAppearance();
            totpSetupForm_PageHeader = new AntdUI.PageHeader();
            totpSetupForm_Divider = new AntdUI.Divider();
            totpSetupForm_QRimage3d1 = new AntdUI.Image3D();
            totpSetupForm_StepOneLabel = new AntdUI.Label();
            totpSetupForm_TotpExplainerHyperlinkLabel = new AntdUI.HyperlinkLabel();
            totpSetupForm_StepTwoLabel = new AntdUI.Label();
            totpSetupForm_CancelButton = new AntdUI.Button();
            totpSetupForm_TotpCodeInput = new AntdUI.Input();
            totpSetupForm_ApplyButton = new AntdUI.Button();
            SuspendLayout();
            // 
            // totpSetupForm_PageHeader
            // 
            totpSetupForm_PageHeader.Location = new Point(0, 0);
            totpSetupForm_PageHeader.Margin = new Padding(6);
            totpSetupForm_PageHeader.MaximizeBox = false;
            totpSetupForm_PageHeader.Name = "totpSetupForm_PageHeader";
            totpSetupForm_PageHeader.ShowButton = true;
            totpSetupForm_PageHeader.Size = new Size(1486, 64);
            totpSetupForm_PageHeader.SubText = "Enable";
            totpSetupForm_PageHeader.TabIndex = 0;
            totpSetupForm_PageHeader.Text = "Safety Code";
            // 
            // totpSetupForm_Divider
            // 
            totpSetupForm_Divider.Location = new Point(713, 77);
            totpSetupForm_Divider.Margin = new Padding(6);
            totpSetupForm_Divider.Name = "totpSetupForm_Divider";
            totpSetupForm_Divider.Size = new Size(59, 858);
            totpSetupForm_Divider.TabIndex = 1;
            totpSetupForm_Divider.Vertical = true;
            // 
            // totpSetupForm_QRimage3d1
            // 
            totpSetupForm_QRimage3d1.Location = new Point(186, 403);
            totpSetupForm_QRimage3d1.Margin = new Padding(6);
            totpSetupForm_QRimage3d1.Name = "totpSetupForm_QRimage3d1";
            totpSetupForm_QRimage3d1.Size = new Size(350, 350);
            totpSetupForm_QRimage3d1.TabIndex = 2;
            totpSetupForm_QRimage3d1.Text = "image3d1";
            // 
            // totpSetupForm_StepOneLabel
            // 
            totpSetupForm_StepOneLabel.Font = new Font("Segoe UI Variable Text Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totpSetupForm_StepOneLabel.Location = new Point(22, 154);
            totpSetupForm_StepOneLabel.Margin = new Padding(6);
            totpSetupForm_StepOneLabel.Name = "totpSetupForm_StepOneLabel";
            totpSetupForm_StepOneLabel.Size = new Size(680, 107);
            totpSetupForm_StepOneLabel.TabIndex = 3;
            totpSetupForm_StepOneLabel.Text = "1. Scan the QR code below with your authenticator app.";
            totpSetupForm_StepOneLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // totpSetupForm_TotpExplainerHyperlinkLabel
            // 
            totpSetupForm_TotpExplainerHyperlinkLabel.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totpSetupForm_TotpExplainerHyperlinkLabel.HoverStyle = linkAppearance3;
            totpSetupForm_TotpExplainerHyperlinkLabel.Location = new Point(212, 299);
            totpSetupForm_TotpExplainerHyperlinkLabel.Margin = new Padding(6);
            totpSetupForm_TotpExplainerHyperlinkLabel.Name = "totpSetupForm_TotpExplainerHyperlinkLabel";
            totpSetupForm_TotpExplainerHyperlinkLabel.NormalStyle = linkAppearance4;
            totpSetupForm_TotpExplainerHyperlinkLabel.Size = new Size(345, 49);
            totpSetupForm_TotpExplainerHyperlinkLabel.TabIndex = 4;
            totpSetupForm_TotpExplainerHyperlinkLabel.Text = "What's an authenticator app?";
            // 
            // totpSetupForm_StepTwoLabel
            // 
            totpSetupForm_StepTwoLabel.Font = new Font("Segoe UI Variable Text Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totpSetupForm_StepTwoLabel.Location = new Point(784, 154);
            totpSetupForm_StepTwoLabel.Margin = new Padding(6);
            totpSetupForm_StepTwoLabel.Name = "totpSetupForm_StepTwoLabel";
            totpSetupForm_StepTwoLabel.Size = new Size(680, 107);
            totpSetupForm_StepTwoLabel.TabIndex = 5;
            totpSetupForm_StepTwoLabel.Text = "2. Enter the code generated by your app below.";
            totpSetupForm_StepTwoLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // totpSetupForm_CancelButton
            // 
            totpSetupForm_CancelButton.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totpSetupForm_CancelButton.Location = new Point(1207, 773);
            totpSetupForm_CancelButton.Margin = new Padding(6);
            totpSetupForm_CancelButton.Name = "totpSetupForm_CancelButton";
            totpSetupForm_CancelButton.Size = new Size(241, 92);
            totpSetupForm_CancelButton.TabIndex = 6;
            totpSetupForm_CancelButton.Text = "Cancel";
            totpSetupForm_CancelButton.Click += totpSetupForm_CancelButton_Click;
            // 
            // totpSetupForm_TotpCodeInput
            // 
            totpSetupForm_TotpCodeInput.Location = new Point(981, 444);
            totpSetupForm_TotpCodeInput.Margin = new Padding(6);
            totpSetupForm_TotpCodeInput.Name = "totpSetupForm_TotpCodeInput";
            totpSetupForm_TotpCodeInput.Size = new Size(286, 92);
            totpSetupForm_TotpCodeInput.TabIndex = 7;
            // 
            // totpSetupForm_ApplyButton
            // 
            totpSetupForm_ApplyButton.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totpSetupForm_ApplyButton.Location = new Point(954, 773);
            totpSetupForm_ApplyButton.Margin = new Padding(6);
            totpSetupForm_ApplyButton.Name = "totpSetupForm_ApplyButton";
            totpSetupForm_ApplyButton.Size = new Size(241, 92);
            totpSetupForm_ApplyButton.TabIndex = 8;
            totpSetupForm_ApplyButton.Text = "Submit";
            totpSetupForm_ApplyButton.Click += totpSetupForm_ApplyButton_Click;
            // 
            // TotpSetupForm
            // 
            AcceptButton = totpSetupForm_ApplyButton;
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = totpSetupForm_CancelButton;
            ClientSize = new Size(1463, 880);
            Controls.Add(totpSetupForm_ApplyButton);
            Controls.Add(totpSetupForm_TotpCodeInput);
            Controls.Add(totpSetupForm_CancelButton);
            Controls.Add(totpSetupForm_StepTwoLabel);
            Controls.Add(totpSetupForm_TotpExplainerHyperlinkLabel);
            Controls.Add(totpSetupForm_StepOneLabel);
            Controls.Add(totpSetupForm_QRimage3d1);
            Controls.Add(totpSetupForm_Divider);
            Controls.Add(totpSetupForm_PageHeader);
            Margin = new Padding(6);
            Name = "TotpSetupForm";
            Resizable = false;
            Text = "TotpSetupForm";
            FormClosing += TotpSetupForm_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader totpSetupForm_PageHeader;
        private AntdUI.Divider totpSetupForm_Divider;
        private AntdUI.Image3D totpSetupForm_QRimage3d1;
        private AntdUI.Label totpSetupForm_StepOneLabel;
        private AntdUI.HyperlinkLabel totpSetupForm_TotpExplainerHyperlinkLabel;
        private AntdUI.Label totpSetupForm_StepTwoLabel;
        private AntdUI.Button totpSetupForm_CancelButton;
        private AntdUI.Input totpSetupForm_TotpCodeInput;
        private AntdUI.Button totpSetupForm_ApplyButton;
    }
}