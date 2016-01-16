namespace SanktPetersburg.WinFormPourrie
{
    partial class DisplayCardsForm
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
            this.topDescription = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // topDescription
            // 
            this.topDescription.AutoSize = true;
            this.topDescription.Location = new System.Drawing.Point(12, 9);
            this.topDescription.Name = "topDescription";
            this.topDescription.Size = new System.Drawing.Size(35, 13);
            this.topDescription.TabIndex = 0;
            this.topDescription.Text = "label1";
            // 
            // DisplayCardsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(823, 326);
            this.Controls.Add(this.topDescription);
            this.Name = "DisplayCardsForm";
            this.Text = "DisplayCardsForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label topDescription;

    }
}