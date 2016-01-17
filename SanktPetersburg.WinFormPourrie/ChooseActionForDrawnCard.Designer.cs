namespace SanktPetersburg.WinFormPourrie
{
    partial class ChooseActionForDrawnCard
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
            this.CardDescriptionLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BuyButton = new System.Windows.Forms.Button();
            this.DiscardButton = new System.Windows.Forms.Button();
            this.TakeButton = new System.Windows.Forms.Button();
            this.DrawnCardButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // CardDescriptionLabel
            // 
            this.CardDescriptionLabel.AutoSize = true;
            this.CardDescriptionLabel.Location = new System.Drawing.Point(12, 9);
            this.CardDescriptionLabel.Name = "CardDescriptionLabel";
            this.CardDescriptionLabel.Size = new System.Drawing.Size(64, 13);
            this.CardDescriptionLabel.TabIndex = 2;
            this.CardDescriptionLabel.Text = "You drew a ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "What do you want to do with it?";
            // 
            // BuyButton
            // 
            this.BuyButton.Location = new System.Drawing.Point(15, 111);
            this.BuyButton.Name = "BuyButton";
            this.BuyButton.Size = new System.Drawing.Size(107, 34);
            this.BuyButton.TabIndex = 4;
            this.BuyButton.Text = "Buy";
            this.BuyButton.UseVisualStyleBackColor = true;
            this.BuyButton.Click += new System.EventHandler(this.BuyButton_Click);
            // 
            // DiscardButton
            // 
            this.DiscardButton.Location = new System.Drawing.Point(241, 111);
            this.DiscardButton.Name = "DiscardButton";
            this.DiscardButton.Size = new System.Drawing.Size(107, 34);
            this.DiscardButton.TabIndex = 5;
            this.DiscardButton.Text = "Discard";
            this.DiscardButton.UseVisualStyleBackColor = true;
            this.DiscardButton.Click += new System.EventHandler(this.DiscardButton_Click);
            // 
            // TakeButton
            // 
            this.TakeButton.Location = new System.Drawing.Point(128, 111);
            this.TakeButton.Name = "TakeButton";
            this.TakeButton.Size = new System.Drawing.Size(107, 34);
            this.TakeButton.TabIndex = 6;
            this.TakeButton.Text = "Take in hand";
            this.TakeButton.UseVisualStyleBackColor = true;
            this.TakeButton.Click += new System.EventHandler(this.TakeButton_Click);
            // 
            // DrawnCardButton
            // 
            this.DrawnCardButton.Location = new System.Drawing.Point(72, 0);
            this.DrawnCardButton.Name = "DrawnCardButton";
            this.DrawnCardButton.Size = new System.Drawing.Size(134, 81);
            this.DrawnCardButton.TabIndex = 7;
            this.DrawnCardButton.Text = "Card 1";
            this.DrawnCardButton.UseVisualStyleBackColor = true;
            // 
            // ChooseActionForDrawnCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(368, 153);
            this.Controls.Add(this.DrawnCardButton);
            this.Controls.Add(this.TakeButton);
            this.Controls.Add(this.DiscardButton);
            this.Controls.Add(this.BuyButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CardDescriptionLabel);
            this.Name = "ChooseActionForDrawnCard";
            this.Text = "ChooseActionForDrawnCard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label CardDescriptionLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BuyButton;
        private System.Windows.Forms.Button DiscardButton;
        private System.Windows.Forms.Button TakeButton;
        private System.Windows.Forms.Button DrawnCardButton;
    }
}