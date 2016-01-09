namespace SanktPetersburg.WinFormPourrie
{
    partial class ChooseDrawPile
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
            this.label1 = new System.Windows.Forms.Label();
            this.CraftsmenButton = new System.Windows.Forms.Button();
            this.BuildingsButton = new System.Windows.Forms.Button();
            this.NoblesButton = new System.Windows.Forms.Button();
            this.UpgradesButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Which card do you want to draw?";
            // 
            // CraftsmenButton
            // 
            this.CraftsmenButton.Location = new System.Drawing.Point(11, 47);
            this.CraftsmenButton.Name = "CraftsmenButton";
            this.CraftsmenButton.Size = new System.Drawing.Size(107, 34);
            this.CraftsmenButton.TabIndex = 2;
            this.CraftsmenButton.Text = "Craftsmen (#)";
            this.CraftsmenButton.UseVisualStyleBackColor = true;
            this.CraftsmenButton.Click += new System.EventHandler(this.CraftsmenButton_Click);
            // 
            // BuildingsButton
            // 
            this.BuildingsButton.Location = new System.Drawing.Point(124, 47);
            this.BuildingsButton.Name = "BuildingsButton";
            this.BuildingsButton.Size = new System.Drawing.Size(107, 34);
            this.BuildingsButton.TabIndex = 3;
            this.BuildingsButton.Text = "Buildings (#)";
            this.BuildingsButton.UseVisualStyleBackColor = true;
            this.BuildingsButton.Click += new System.EventHandler(this.BuildingsButton_Click);
            // 
            // NoblesButton
            // 
            this.NoblesButton.Location = new System.Drawing.Point(237, 47);
            this.NoblesButton.Name = "NoblesButton";
            this.NoblesButton.Size = new System.Drawing.Size(107, 34);
            this.NoblesButton.TabIndex = 4;
            this.NoblesButton.Text = "Nobles (#)";
            this.NoblesButton.UseVisualStyleBackColor = true;
            this.NoblesButton.Click += new System.EventHandler(this.NoblesButton_Click);
            // 
            // UpgradesButton
            // 
            this.UpgradesButton.Location = new System.Drawing.Point(350, 47);
            this.UpgradesButton.Name = "UpgradesButton";
            this.UpgradesButton.Size = new System.Drawing.Size(107, 34);
            this.UpgradesButton.TabIndex = 5;
            this.UpgradesButton.Text = "Upgrades (#)";
            this.UpgradesButton.UseVisualStyleBackColor = true;
            this.UpgradesButton.Click += new System.EventHandler(this.UpgradesButton_Click);
            // 
            // ChooseDrawPile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(474, 97);
            this.Controls.Add(this.UpgradesButton);
            this.Controls.Add(this.NoblesButton);
            this.Controls.Add(this.BuildingsButton);
            this.Controls.Add(this.CraftsmenButton);
            this.Controls.Add(this.label1);
            this.Name = "ChooseDrawPile";
            this.Text = "ChooseDrawPile";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CraftsmenButton;
        private System.Windows.Forms.Button BuildingsButton;
        private System.Windows.Forms.Button NoblesButton;
        private System.Windows.Forms.Button UpgradesButton;
    }
}