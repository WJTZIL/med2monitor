namespace Med2Monitor
{
    partial class MainForm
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.warning = new System.Windows.Forms.Label();
            this.warning2 = new System.Windows.Forms.Label();
            this.adjust = new System.Windows.Forms.Button();
            this.githubSourceCode = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.titleLabel.ForeColor = System.Drawing.Color.Red;
            this.titleLabel.Location = new System.Drawing.Point(12, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(197, 37);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Med2Monitor";
            // 
            // warning
            // 
            this.warning.AutoSize = true;
            this.warning.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.warning.ForeColor = System.Drawing.Color.Red;
            this.warning.Location = new System.Drawing.Point(15, 46);
            this.warning.Name = "warning";
            this.warning.Size = new System.Drawing.Size(289, 21);
            this.warning.TabIndex = 2;
            this.warning.Text = "⚠️ Medvival II: Total War isn\'t running.";
            // 
            // warning2
            // 
            this.warning2.AutoSize = true;
            this.warning2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.warning2.ForeColor = System.Drawing.Color.Red;
            this.warning2.Location = new System.Drawing.Point(15, 67);
            this.warning2.Name = "warning2";
            this.warning2.Size = new System.Drawing.Size(286, 21);
            this.warning2.TabIndex = 3;
            this.warning2.Text = "⚠️ Secondary monitor isn\'t detected.";
            // 
            // adjust
            // 
            this.adjust.Location = new System.Drawing.Point(426, 475);
            this.adjust.Name = "adjust";
            this.adjust.Size = new System.Drawing.Size(75, 23);
            this.adjust.TabIndex = 4;
            this.adjust.Text = "Adjust";
            this.adjust.UseVisualStyleBackColor = true;
            this.adjust.Click += new System.EventHandler(this.adjust_Click);
            // 
            // githubSourceCode
            // 
            this.githubSourceCode.Location = new System.Drawing.Point(507, 475);
            this.githubSourceCode.Name = "githubSourceCode";
            this.githubSourceCode.Size = new System.Drawing.Size(85, 23);
            this.githubSourceCode.TabIndex = 1;
            this.githubSourceCode.Text = "Source Code";
            this.githubSourceCode.UseVisualStyleBackColor = true;
            this.githubSourceCode.Click += new System.EventHandler(this.githubSourceCode_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(604, 510);
            this.Controls.Add(this.adjust);
            this.Controls.Add(this.warning2);
            this.Controls.Add(this.warning);
            this.Controls.Add(this.githubSourceCode);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Med2Monitor";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label warning;
        private System.Windows.Forms.Label warning2;
        private System.Windows.Forms.Button adjust;
        private System.Windows.Forms.Button githubSourceCode;
    }
}