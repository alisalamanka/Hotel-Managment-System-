namespace HMS.Dashboard
{
    partial class FrmDashboard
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
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.GBglobalOverview = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2GroupBox2 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.ucRoomsStatistics1 = new HMS.Dashboard.Controls.UCRoomsStatistics();
            this.UCroomsKpi = new HMS.Dashboard.Controls.ctrlKpiCard();
            this.UCreservationsKPI = new HMS.Dashboard.Controls.ctrlKpiCard();
            this.UCstaysKPI = new HMS.Dashboard.Controls.ctrlKpiCard();
            this.UCGuestsKPI = new HMS.Dashboard.Controls.ctrlKpiCard();
            this.UCrevenuKPI = new HMS.Dashboard.Controls.ctrlKpiCard();
            this.UCOutstandingKpi = new HMS.Dashboard.Controls.ctrlKpiCard();
            this.GBglobalOverview.SuspendLayout();
            this.guna2GroupBox1.SuspendLayout();
            this.guna2GroupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.Red;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(540, 21);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(170, 39);
            this.guna2HtmlLabel1.TabIndex = 0;
            this.guna2HtmlLabel1.Text = "Dashboard";
            // 
            // GBglobalOverview
            // 
            this.GBglobalOverview.BorderColor = System.Drawing.Color.Transparent;
            this.GBglobalOverview.BorderRadius = 17;
            this.GBglobalOverview.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.GBglobalOverview.Controls.Add(this.UCGuestsKPI);
            this.GBglobalOverview.Controls.Add(this.UCstaysKPI);
            this.GBglobalOverview.Controls.Add(this.UCreservationsKPI);
            this.GBglobalOverview.Controls.Add(this.UCroomsKpi);
            this.GBglobalOverview.CustomBorderColor = System.Drawing.Color.Transparent;
            this.GBglobalOverview.FillColor = System.Drawing.Color.WhiteSmoke;
            this.GBglobalOverview.Font = new System.Drawing.Font("SimSun", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GBglobalOverview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.GBglobalOverview.Location = new System.Drawing.Point(18, 95);
            this.GBglobalOverview.Name = "GBglobalOverview";
            this.GBglobalOverview.Size = new System.Drawing.Size(1277, 270);
            this.GBglobalOverview.TabIndex = 1;
            this.GBglobalOverview.Text = "General Statistics";
            // 
            // guna2GroupBox1
            // 
            this.guna2GroupBox1.BorderColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox1.BorderRadius = 17;
            this.guna2GroupBox1.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.guna2GroupBox1.Controls.Add(this.ucRoomsStatistics1);
            this.guna2GroupBox1.CustomBorderColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox1.FillColor = System.Drawing.Color.WhiteSmoke;
            this.guna2GroupBox1.Font = new System.Drawing.Font("SimSun", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.guna2GroupBox1.Location = new System.Drawing.Point(18, 377);
            this.guna2GroupBox1.Name = "guna2GroupBox1";
            this.guna2GroupBox1.Size = new System.Drawing.Size(1277, 338);
            this.guna2GroupBox1.TabIndex = 2;
            this.guna2GroupBox1.Text = "Room Status Distribution";
            // 
            // guna2GroupBox2
            // 
            this.guna2GroupBox2.BorderColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox2.BorderRadius = 17;
            this.guna2GroupBox2.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.guna2GroupBox2.Controls.Add(this.UCOutstandingKpi);
            this.guna2GroupBox2.Controls.Add(this.UCrevenuKPI);
            this.guna2GroupBox2.CustomBorderColor = System.Drawing.Color.Transparent;
            this.guna2GroupBox2.FillColor = System.Drawing.Color.WhiteSmoke;
            this.guna2GroupBox2.Font = new System.Drawing.Font("SimSun", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2GroupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.guna2GroupBox2.Location = new System.Drawing.Point(18, 751);
            this.guna2GroupBox2.Name = "guna2GroupBox2";
            this.guna2GroupBox2.Size = new System.Drawing.Size(1277, 270);
            this.guna2GroupBox2.TabIndex = 3;
            this.guna2GroupBox2.Text = "General Statistics";
            // 
            // ucRoomsStatistics1
            // 
            this.ucRoomsStatistics1.BackColor = System.Drawing.Color.Transparent;
            this.ucRoomsStatistics1.Font = new System.Drawing.Font("SimSun", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucRoomsStatistics1.Location = new System.Drawing.Point(350, 56);
            this.ucRoomsStatistics1.Margin = new System.Windows.Forms.Padding(6);
            this.ucRoomsStatistics1.Name = "ucRoomsStatistics1";
            this.ucRoomsStatistics1.Size = new System.Drawing.Size(501, 264);
            this.ucRoomsStatistics1.TabIndex = 0;
            // 
            // UCroomsKpi
            // 
            this.UCroomsKpi.BackColor = System.Drawing.Color.Transparent;
            this.UCroomsKpi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UCroomsKpi.KpiImage = null;
            this.UCroomsKpi.Location = new System.Drawing.Point(19, 45);
            this.UCroomsKpi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UCroomsKpi.Name = "UCroomsKpi";
            this.UCroomsKpi.Size = new System.Drawing.Size(289, 198);
            this.UCroomsKpi.TabIndex = 0;
            this.UCroomsKpi.Title = null;
            this.UCroomsKpi.Value = null;
            // 
            // UCreservationsKPI
            // 
            this.UCreservationsKPI.BackColor = System.Drawing.Color.Transparent;
            this.UCreservationsKPI.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UCreservationsKPI.KpiImage = null;
            this.UCreservationsKPI.Location = new System.Drawing.Point(316, 45);
            this.UCreservationsKPI.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UCreservationsKPI.Name = "UCreservationsKPI";
            this.UCreservationsKPI.Size = new System.Drawing.Size(289, 198);
            this.UCreservationsKPI.TabIndex = 1;
            this.UCreservationsKPI.Title = null;
            this.UCreservationsKPI.Value = null;
            // 
            // UCstaysKPI
            // 
            this.UCstaysKPI.BackColor = System.Drawing.Color.Transparent;
            this.UCstaysKPI.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UCstaysKPI.KpiImage = null;
            this.UCstaysKPI.Location = new System.Drawing.Point(614, 45);
            this.UCstaysKPI.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UCstaysKPI.Name = "UCstaysKPI";
            this.UCstaysKPI.Size = new System.Drawing.Size(289, 198);
            this.UCstaysKPI.TabIndex = 2;
            this.UCstaysKPI.Title = null;
            this.UCstaysKPI.Value = null;
            // 
            // UCGuestsKPI
            // 
            this.UCGuestsKPI.BackColor = System.Drawing.Color.Transparent;
            this.UCGuestsKPI.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UCGuestsKPI.KpiImage = null;
            this.UCGuestsKPI.Location = new System.Drawing.Point(921, 45);
            this.UCGuestsKPI.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UCGuestsKPI.Name = "UCGuestsKPI";
            this.UCGuestsKPI.Size = new System.Drawing.Size(289, 198);
            this.UCGuestsKPI.TabIndex = 3;
            this.UCGuestsKPI.Title = null;
            this.UCGuestsKPI.Value = null;
            // 
            // UCrevenuKPI
            // 
            this.UCrevenuKPI.BackColor = System.Drawing.Color.Transparent;
            this.UCrevenuKPI.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UCrevenuKPI.KpiImage = null;
            this.UCrevenuKPI.Location = new System.Drawing.Point(170, 45);
            this.UCrevenuKPI.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UCrevenuKPI.Name = "UCrevenuKPI";
            this.UCrevenuKPI.Size = new System.Drawing.Size(289, 198);
            this.UCrevenuKPI.TabIndex = 4;
            this.UCrevenuKPI.Title = null;
            this.UCrevenuKPI.Value = null;
            // 
            // UCOutstandingKpi
            // 
            this.UCOutstandingKpi.BackColor = System.Drawing.Color.Transparent;
            this.UCOutstandingKpi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UCOutstandingKpi.KpiImage = null;
            this.UCOutstandingKpi.Location = new System.Drawing.Point(820, 45);
            this.UCOutstandingKpi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.UCOutstandingKpi.Name = "UCOutstandingKpi";
            this.UCOutstandingKpi.Size = new System.Drawing.Size(289, 198);
            this.UCOutstandingKpi.TabIndex = 5;
            this.UCOutstandingKpi.Title = null;
            this.UCOutstandingKpi.Value = null;
            // 
            // FrmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1325, 1061);
            this.Controls.Add(this.guna2GroupBox2);
            this.Controls.Add(this.guna2GroupBox1);
            this.Controls.Add(this.GBglobalOverview);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmDashboard";
            this.Text = "FrmDashboard";
            this.Load += new System.EventHandler(this.FrmDashboard_Load);
            this.GBglobalOverview.ResumeLayout(false);
            this.guna2GroupBox1.ResumeLayout(false);
            this.guna2GroupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2GroupBox GBglobalOverview;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
        private Controls.UCRoomsStatistics ucRoomsStatistics1;
        private Controls.ctrlKpiCard UCGuestsKPI;
        private Controls.ctrlKpiCard UCstaysKPI;
        private Controls.ctrlKpiCard UCreservationsKPI;
        private Controls.ctrlKpiCard UCroomsKpi;
        private Controls.ctrlKpiCard UCrevenuKPI;
        private Controls.ctrlKpiCard UCOutstandingKpi;
    }
}