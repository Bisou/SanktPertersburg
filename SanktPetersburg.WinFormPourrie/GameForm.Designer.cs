namespace SanktPetersburg.WinFormPourrie
{
    partial class GameForm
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
            this.GameDescriptionLabel = new System.Windows.Forms.Label();
            this.NoblesDrawPileButton = new System.Windows.Forms.Button();
            this.Card1Button = new System.Windows.Forms.Button();
            this.Card2Button = new System.Windows.Forms.Button();
            this.Card3Button = new System.Windows.Forms.Button();
            this.Card4Button = new System.Windows.Forms.Button();
            this.Card5Button = new System.Windows.Forms.Button();
            this.Card6Button = new System.Windows.Forms.Button();
            this.Card7Button = new System.Windows.Forms.Button();
            this.Card8Button = new System.Windows.Forms.Button();
            this.PassButton = new System.Windows.Forms.Button();
            this.DrawButton = new System.Windows.Forms.Button();
            this.BuyButton = new System.Windows.Forms.RadioButton();
            this.TakeButton = new System.Windows.Forms.RadioButton();
            this.PlayerDescription = new System.Windows.Forms.Button();
            this.CardInHand1Button = new System.Windows.Forms.Button();
            this.CardInHand2Button = new System.Windows.Forms.Button();
            this.CardInHand3Button = new System.Windows.Forms.Button();
            this.CardInHand4Button = new System.Windows.Forms.Button();
            this.UpgradesDrawPileButton = new System.Windows.Forms.Button();
            this.BuildingsDrawPileButton = new System.Windows.Forms.Button();
            this.CraftsmenDrawPileButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // GameDescriptionLabel
            // 
            this.GameDescriptionLabel.AutoSize = true;
            this.GameDescriptionLabel.Location = new System.Drawing.Point(12, 9);
            this.GameDescriptionLabel.Name = "GameDescriptionLabel";
            this.GameDescriptionLabel.Size = new System.Drawing.Size(91, 13);
            this.GameDescriptionLabel.TabIndex = 2;
            this.GameDescriptionLabel.Text = "Game Description";
            // 
            // NoblesDrawPileButton
            // 
            this.NoblesDrawPileButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.NoblesDrawPileButton.Enabled = false;
            this.NoblesDrawPileButton.Location = new System.Drawing.Point(239, 52);
            this.NoblesDrawPileButton.Name = "NoblesDrawPileButton";
            this.NoblesDrawPileButton.Size = new System.Drawing.Size(106, 70);
            this.NoblesDrawPileButton.TabIndex = 4;
            this.NoblesDrawPileButton.Text = "Nobles (#)";
            this.NoblesDrawPileButton.UseVisualStyleBackColor = true;
            // 
            // Card1Button
            // 
            this.Card1Button.Location = new System.Drawing.Point(15, 151);
            this.Card1Button.Name = "Card1Button";
            this.Card1Button.Size = new System.Drawing.Size(134, 81);
            this.Card1Button.TabIndex = 6;
            this.Card1Button.Text = "Card 1";
            this.Card1Button.UseVisualStyleBackColor = true;
            this.Card1Button.Click += new System.EventHandler(this.Card1Button_Click);
            // 
            // Card2Button
            // 
            this.Card2Button.Location = new System.Drawing.Point(155, 151);
            this.Card2Button.Name = "Card2Button";
            this.Card2Button.Size = new System.Drawing.Size(134, 81);
            this.Card2Button.TabIndex = 7;
            this.Card2Button.Text = "Card 2";
            this.Card2Button.UseVisualStyleBackColor = true;
            this.Card2Button.Click += new System.EventHandler(this.Card2Button_Click);
            // 
            // Card3Button
            // 
            this.Card3Button.Location = new System.Drawing.Point(295, 151);
            this.Card3Button.Name = "Card3Button";
            this.Card3Button.Size = new System.Drawing.Size(133, 81);
            this.Card3Button.TabIndex = 8;
            this.Card3Button.Text = "Card 3";
            this.Card3Button.UseVisualStyleBackColor = true;
            this.Card3Button.Click += new System.EventHandler(this.Card3Button_Click);
            // 
            // Card4Button
            // 
            this.Card4Button.Location = new System.Drawing.Point(434, 151);
            this.Card4Button.Name = "Card4Button";
            this.Card4Button.Size = new System.Drawing.Size(134, 81);
            this.Card4Button.TabIndex = 9;
            this.Card4Button.Text = "Card 4";
            this.Card4Button.UseVisualStyleBackColor = true;
            this.Card4Button.Click += new System.EventHandler(this.Card4Button_Click);
            // 
            // Card5Button
            // 
            this.Card5Button.Location = new System.Drawing.Point(15, 234);
            this.Card5Button.Name = "Card5Button";
            this.Card5Button.Size = new System.Drawing.Size(134, 81);
            this.Card5Button.TabIndex = 10;
            this.Card5Button.Text = "Card 5";
            this.Card5Button.UseVisualStyleBackColor = true;
            this.Card5Button.Click += new System.EventHandler(this.Card5Button_Click);
            // 
            // Card6Button
            // 
            this.Card6Button.Location = new System.Drawing.Point(155, 234);
            this.Card6Button.Name = "Card6Button";
            this.Card6Button.Size = new System.Drawing.Size(133, 81);
            this.Card6Button.TabIndex = 11;
            this.Card6Button.Text = "Card 6";
            this.Card6Button.UseVisualStyleBackColor = true;
            this.Card6Button.Click += new System.EventHandler(this.Card6Button_Click);
            // 
            // Card7Button
            // 
            this.Card7Button.Location = new System.Drawing.Point(295, 234);
            this.Card7Button.Name = "Card7Button";
            this.Card7Button.Size = new System.Drawing.Size(133, 81);
            this.Card7Button.TabIndex = 12;
            this.Card7Button.Text = "Card 7";
            this.Card7Button.UseVisualStyleBackColor = true;
            this.Card7Button.Click += new System.EventHandler(this.Card7Button_Click);
            // 
            // Card8Button
            // 
            this.Card8Button.Location = new System.Drawing.Point(434, 234);
            this.Card8Button.Name = "Card8Button";
            this.Card8Button.Size = new System.Drawing.Size(134, 81);
            this.Card8Button.TabIndex = 13;
            this.Card8Button.Text = "Card 8";
            this.Card8Button.UseVisualStyleBackColor = true;
            this.Card8Button.Click += new System.EventHandler(this.Card8Button_Click);
            // 
            // PassButton
            // 
            this.PassButton.Location = new System.Drawing.Point(583, 217);
            this.PassButton.Name = "PassButton";
            this.PassButton.Size = new System.Drawing.Size(105, 42);
            this.PassButton.TabIndex = 14;
            this.PassButton.Text = "Pass";
            this.PassButton.UseVisualStyleBackColor = true;
            this.PassButton.Click += new System.EventHandler(this.PassButton_Click);
            // 
            // DrawButton
            // 
            this.DrawButton.Location = new System.Drawing.Point(583, 265);
            this.DrawButton.Name = "DrawButton";
            this.DrawButton.Size = new System.Drawing.Size(105, 42);
            this.DrawButton.TabIndex = 15;
            this.DrawButton.Text = "Draw (Observatory)";
            this.DrawButton.UseVisualStyleBackColor = true;
            this.DrawButton.Visible = false;
            this.DrawButton.Click += new System.EventHandler(this.DrawButton_Click);
            // 
            // BuyButton
            // 
            this.BuyButton.AutoSize = true;
            this.BuyButton.Checked = true;
            this.BuyButton.Location = new System.Drawing.Point(582, 155);
            this.BuyButton.Name = "BuyButton";
            this.BuyButton.Size = new System.Drawing.Size(43, 17);
            this.BuyButton.TabIndex = 16;
            this.BuyButton.TabStop = true;
            this.BuyButton.Text = "Buy";
            this.BuyButton.UseVisualStyleBackColor = true;
            this.BuyButton.Click += new System.EventHandler(this.BuyButton_Click);
            // 
            // TakeButton
            // 
            this.TakeButton.AutoSize = true;
            this.TakeButton.Location = new System.Drawing.Point(582, 178);
            this.TakeButton.Name = "TakeButton";
            this.TakeButton.Size = new System.Drawing.Size(88, 17);
            this.TakeButton.TabIndex = 17;
            this.TakeButton.Text = "Take in hand";
            this.TakeButton.UseVisualStyleBackColor = true;
            this.TakeButton.Click += new System.EventHandler(this.TakeButton_Click);
            // 
            // PlayerDescription
            // 
            this.PlayerDescription.Location = new System.Drawing.Point(12, 321);
            this.PlayerDescription.Name = "PlayerDescription";
            this.PlayerDescription.Size = new System.Drawing.Size(556, 62);
            this.PlayerDescription.TabIndex = 18;
            this.PlayerDescription.Text = "Current User Description";
            this.PlayerDescription.UseVisualStyleBackColor = true;
            this.PlayerDescription.Click += new System.EventHandler(this.PlayerDescription_Click);
            // 
            // CardInHand1Button
            // 
            this.CardInHand1Button.Location = new System.Drawing.Point(15, 389);
            this.CardInHand1Button.Name = "CardInHand1Button";
            this.CardInHand1Button.Size = new System.Drawing.Size(134, 81);
            this.CardInHand1Button.TabIndex = 19;
            this.CardInHand1Button.Text = "Card in Hand 1";
            this.CardInHand1Button.UseVisualStyleBackColor = true;
            this.CardInHand1Button.Click += new System.EventHandler(this.CardInHand1Button_Click);
            // 
            // CardInHand2Button
            // 
            this.CardInHand2Button.Location = new System.Drawing.Point(154, 389);
            this.CardInHand2Button.Name = "CardInHand2Button";
            this.CardInHand2Button.Size = new System.Drawing.Size(134, 81);
            this.CardInHand2Button.TabIndex = 20;
            this.CardInHand2Button.Text = "Card in Hand 2";
            this.CardInHand2Button.UseVisualStyleBackColor = true;
            this.CardInHand2Button.Click += new System.EventHandler(this.CardInHand2Button_Click);
            // 
            // CardInHand3Button
            // 
            this.CardInHand3Button.Location = new System.Drawing.Point(294, 389);
            this.CardInHand3Button.Name = "CardInHand3Button";
            this.CardInHand3Button.Size = new System.Drawing.Size(134, 81);
            this.CardInHand3Button.TabIndex = 21;
            this.CardInHand3Button.Text = "Card in Hand 3";
            this.CardInHand3Button.UseVisualStyleBackColor = true;
            this.CardInHand3Button.Click += new System.EventHandler(this.CardInHand3Button_Click);
            // 
            // CardInHand4Button
            // 
            this.CardInHand4Button.Location = new System.Drawing.Point(434, 389);
            this.CardInHand4Button.Name = "CardInHand4Button";
            this.CardInHand4Button.Size = new System.Drawing.Size(134, 81);
            this.CardInHand4Button.TabIndex = 22;
            this.CardInHand4Button.Text = "Card in Hand 4";
            this.CardInHand4Button.UseVisualStyleBackColor = true;
            this.CardInHand4Button.Click += new System.EventHandler(this.CardInHand4Button_Click);
            // 
            // UpgradesDrawPileButton
            // 
            this.UpgradesDrawPileButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.UpgradesDrawPileButton.Enabled = false;
            this.UpgradesDrawPileButton.Location = new System.Drawing.Point(351, 52);
            this.UpgradesDrawPileButton.Name = "UpgradesDrawPileButton";
            this.UpgradesDrawPileButton.Size = new System.Drawing.Size(106, 70);
            this.UpgradesDrawPileButton.TabIndex = 23;
            this.UpgradesDrawPileButton.Text = "Upgrades (#)";
            this.UpgradesDrawPileButton.UseVisualStyleBackColor = true;
            // 
            // BuildingsDrawPileButton
            // 
            this.BuildingsDrawPileButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BuildingsDrawPileButton.Enabled = false;
            this.BuildingsDrawPileButton.Location = new System.Drawing.Point(127, 52);
            this.BuildingsDrawPileButton.Name = "BuildingsDrawPileButton";
            this.BuildingsDrawPileButton.Size = new System.Drawing.Size(106, 70);
            this.BuildingsDrawPileButton.TabIndex = 5;
            this.BuildingsDrawPileButton.Text = "Buildings (#)";
            this.BuildingsDrawPileButton.UseVisualStyleBackColor = true;
            // 
            // CraftsmenDrawPileButton
            // 
            this.CraftsmenDrawPileButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CraftsmenDrawPileButton.Enabled = false;
            this.CraftsmenDrawPileButton.Location = new System.Drawing.Point(15, 52);
            this.CraftsmenDrawPileButton.Name = "CraftsmenDrawPileButton";
            this.CraftsmenDrawPileButton.Size = new System.Drawing.Size(106, 70);
            this.CraftsmenDrawPileButton.TabIndex = 3;
            this.CraftsmenDrawPileButton.Text = "Craftsmen (#)";
            this.CraftsmenDrawPileButton.UseVisualStyleBackColor = true;
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(727, 482);
            this.Controls.Add(this.UpgradesDrawPileButton);
            this.Controls.Add(this.CardInHand4Button);
            this.Controls.Add(this.CardInHand3Button);
            this.Controls.Add(this.CardInHand2Button);
            this.Controls.Add(this.CardInHand1Button);
            this.Controls.Add(this.PlayerDescription);
            this.Controls.Add(this.TakeButton);
            this.Controls.Add(this.BuyButton);
            this.Controls.Add(this.DrawButton);
            this.Controls.Add(this.PassButton);
            this.Controls.Add(this.Card8Button);
            this.Controls.Add(this.Card7Button);
            this.Controls.Add(this.Card6Button);
            this.Controls.Add(this.Card5Button);
            this.Controls.Add(this.Card4Button);
            this.Controls.Add(this.Card3Button);
            this.Controls.Add(this.Card2Button);
            this.Controls.Add(this.Card1Button);
            this.Controls.Add(this.BuildingsDrawPileButton);
            this.Controls.Add(this.NoblesDrawPileButton);
            this.Controls.Add(this.CraftsmenDrawPileButton);
            this.Controls.Add(this.GameDescriptionLabel);
            this.Name = "GameForm";
            this.Text = "SanktPetersburg V1";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.GameForm_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label GameDescriptionLabel;
        private System.Windows.Forms.Button CraftsmenDrawPileButton;
        private System.Windows.Forms.Button NoblesDrawPileButton;
        private System.Windows.Forms.Button BuildingsDrawPileButton;
        private System.Windows.Forms.Button Card1Button;
        private System.Windows.Forms.Button Card2Button;
        private System.Windows.Forms.Button Card3Button;
        private System.Windows.Forms.Button Card4Button;
        private System.Windows.Forms.Button Card5Button;
        private System.Windows.Forms.Button Card6Button;
        private System.Windows.Forms.Button Card7Button;
        private System.Windows.Forms.Button Card8Button;
        private System.Windows.Forms.Button PassButton;
        private System.Windows.Forms.Button DrawButton;
        private System.Windows.Forms.RadioButton BuyButton;
        private System.Windows.Forms.RadioButton TakeButton;
        private System.Windows.Forms.Button PlayerDescription;
        private System.Windows.Forms.Button CardInHand1Button;
        private System.Windows.Forms.Button CardInHand2Button;
        private System.Windows.Forms.Button CardInHand3Button;
        private System.Windows.Forms.Button CardInHand4Button;
        private System.Windows.Forms.Button UpgradesDrawPileButton;
    }
}

