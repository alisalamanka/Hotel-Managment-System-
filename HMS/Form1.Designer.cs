namespace HMS
{
    partial class Form1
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
            this.gunaDoughnutDataset1 = new Guna.Charts.WinForms.GunaDoughnutDataset();
            this.ucRoomsStatistics1 = new HMS.Dashboard.Controls.UCRoomsStatistics();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // gunaDoughnutDataset1
            // 
            //this.gunaDoughnutDataset1.Label = "Doughnut1";
            // 
            // ucRoomsStatistics1
            // 
            this.ucRoomsStatistics1.BackColor = System.Drawing.Color.Transparent;
            this.ucRoomsStatistics1.Location = new System.Drawing.Point(218, 171);
            this.ucRoomsStatistics1.Name = "ucRoomsStatistics1";
            this.ucRoomsStatistics1.Size = new System.Drawing.Size(829, 382);
            this.ucRoomsStatistics1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            //this.pictureBox1.Image = global::HMS.Properties.Resources.StayKpiIcon;
            this.pictureBox1.Location = new System.Drawing.Point(328, 57);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1368, 1061);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.ucRoomsStatistics1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.Charts.WinForms.GunaDoughnutDataset gunaDoughnutDataset1;
        private Dashboard.Controls.UCRoomsStatistics ucRoomsStatistics1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}