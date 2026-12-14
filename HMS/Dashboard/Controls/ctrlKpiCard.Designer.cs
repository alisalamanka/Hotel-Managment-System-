namespace HMS.Dashboard.Controls
{
    partial class ctrlKpiCard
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
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.PBKPI = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBKPI)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2CustomGradientPanel1.BorderRadius = 20;
            this.guna2CustomGradientPanel1.Controls.Add(this.lblTitle);
            this.guna2CustomGradientPanel1.Controls.Add(this.lblValue);
            this.guna2CustomGradientPanel1.Controls.Add(this.PBKPI);
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.Gainsboro;
            this.guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.Gainsboro;
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(7, 12);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(265, 176);
            this.guna2CustomGradientPanel1.TabIndex = 3;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(77, 133);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(43, 22);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "????";
            this.lblTitle.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblValue
            // 
            this.lblValue.BackColor = System.Drawing.Color.Transparent;
            this.lblValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValue.Location = new System.Drawing.Point(103, 71);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(67, 33);
            this.lblValue.TabIndex = 4;
            this.lblValue.Text = "????";
            // 
            // PBKPI
            // 
            this.PBKPI.BackColor = System.Drawing.Color.Transparent;
            this.PBKPI.BorderRadius = 15;
            this.PBKPI.FillColor = System.Drawing.Color.Gainsboro;
            this.PBKPI.ImageRotate = 0F;
            this.PBKPI.Location = new System.Drawing.Point(9, 8);
            this.PBKPI.Name = "PBKPI";
            this.PBKPI.Size = new System.Drawing.Size(70, 44);
            this.PBKPI.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PBKPI.TabIndex = 3;
            this.PBKPI.TabStop = false;
            // 
            // ctrlKpiCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ctrlKpiCard";
            this.Size = new System.Drawing.Size(289, 198);
            this.Load += new System.EventHandler(this.ctrlKpiCard_Load);
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBKPI)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblValue;
        private Guna.UI2.WinForms.Guna2PictureBox PBKPI;
    }
}
