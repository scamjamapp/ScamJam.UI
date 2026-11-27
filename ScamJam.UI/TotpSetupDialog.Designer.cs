namespace ScamJam.UI
{
    partial class TotpSetupDialog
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
            safetyCodeExplainLabel = new Label();
            qrCodeBox = new PictureBox();
            codeBox = new TextBox();
            verifyCodeLabel = new Label();
            whatIsAuthLinkLabel = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)qrCodeBox).BeginInit();
            SuspendLayout();
            // 
            // safetyCodeExplainLabel
            // 
            safetyCodeExplainLabel.AutoSize = true;
            safetyCodeExplainLabel.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            safetyCodeExplainLabel.Location = new Point(33, 11);
            safetyCodeExplainLabel.Name = "safetyCodeExplainLabel";
            safetyCodeExplainLabel.Size = new Size(444, 16);
            safetyCodeExplainLabel.TabIndex = 0;
            safetyCodeExplainLabel.Text = "Scan the QR code with an authenticator app, then verify the generated code below.";
            // 
            // qrCodeBox
            // 
            qrCodeBox.Location = new Point(28, 59);
            qrCodeBox.Name = "qrCodeBox";
            qrCodeBox.Size = new Size(455, 265);
            qrCodeBox.TabIndex = 1;
            qrCodeBox.TabStop = false;
            // 
            // codeBox
            // 
            codeBox.Location = new Point(227, 345);
            codeBox.Name = "codeBox";
            codeBox.Size = new Size(107, 23);
            codeBox.TabIndex = 3;
            // 
            // verifyCodeLabel
            // 
            verifyCodeLabel.AutoSize = true;
            verifyCodeLabel.Location = new Point(150, 348);
            verifyCodeLabel.Name = "verifyCodeLabel";
            verifyCodeLabel.Size = new Size(69, 16);
            verifyCodeLabel.TabIndex = 4;
            verifyCodeLabel.Text = "Verify Code:";
            // 
            // whatIsAuthLinkLabel
            // 
            whatIsAuthLinkLabel.AutoSize = true;
            whatIsAuthLinkLabel.Location = new Point(173, 34);
            whatIsAuthLinkLabel.Name = "whatIsAuthLinkLabel";
            whatIsAuthLinkLabel.Size = new Size(165, 16);
            whatIsAuthLinkLabel.TabIndex = 5;
            whatIsAuthLinkLabel.TabStop = true;
            whatIsAuthLinkLabel.Text = "What is an authenticator app?";
            // 
            // TotpSetupDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 394);
            Controls.Add(whatIsAuthLinkLabel);
            Controls.Add(verifyCodeLabel);
            Controls.Add(codeBox);
            Controls.Add(qrCodeBox);
            Controls.Add(safetyCodeExplainLabel);
            Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "TotpSetupDialog";
            Text = "Setup Safety Code";
            ((System.ComponentModel.ISupportInitialize)qrCodeBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label safetyCodeExplainLabel;
        private PictureBox qrCodeBox;
        private Label label1;
        private TextBox codeBox;
        private Label verifyCodeLabel;
        private LinkLabel whatIsAuthLinkLabel;
    }
}