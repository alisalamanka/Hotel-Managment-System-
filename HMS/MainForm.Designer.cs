namespace HMS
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.CMSadministrations = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMIpersons = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.guna2CustomGradientPanel2 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.guna2CustomGradientPanel3 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.guna2CustomGradientPanel4 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.PBuserpicture = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.btnSettings = new Guna.UI2.WinForms.Guna2Button();
            this.CMSsettings = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.TSMIshowcurrentUserInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMIchangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMIsignOut = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAdministrations = new Guna.UI2.WinForms.Guna2Button();
            this.btnServices = new Guna.UI2.WinForms.Guna2Button();
            this.btnOders = new Guna.UI2.WinForms.Guna2Button();
            this.btnStays = new Guna.UI2.WinForms.Guna2Button();
            this.btnRooms = new Guna.UI2.WinForms.Guna2Button();
            this.btnReservations = new Guna.UI2.WinForms.Guna2Button();
            this.btnGuests = new Guna.UI2.WinForms.Guna2Button();
            this.CMSGuests = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.TMSAdNewGuest = new System.Windows.Forms.ToolStripMenuItem();
            this.TSMIGuestList = new System.Windows.Forms.ToolStripMenuItem();
            this.btnDboard = new Guna.UI2.WinForms.Guna2Button();
            this.lbusername = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.btnDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.lblEmail = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblUserName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.PBuserImage = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btnPayments = new Guna.UI2.WinForms.Guna2Button();
            this.CMSadministrations.SuspendLayout();
            this.guna2CustomGradientPanel2.SuspendLayout();
            this.guna2CustomGradientPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.guna2CustomGradientPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBuserpicture)).BeginInit();
            this.CMSsettings.SuspendLayout();
            this.CMSGuests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBuserImage)).BeginInit();
            this.SuspendLayout();
            // 
            // CMSadministrations
            // 
            this.CMSadministrations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.CMSadministrations.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMSadministrations.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.CMSadministrations.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiUsers,
            this.TSMIpersons,
            this.tsmiEmployees});
            this.CMSadministrations.Name = "CMSadministrations";
            this.CMSadministrations.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.CMSadministrations.Size = new System.Drawing.Size(174, 112);
            // 
            // tsmiUsers
            // 
            this.tsmiUsers.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.tsmiUsers.ForeColor = System.Drawing.Color.White;
            this.tsmiUsers.Image = global::HMS.Properties.Resources.team;
            this.tsmiUsers.Name = "tsmiUsers";
            this.tsmiUsers.Size = new System.Drawing.Size(173, 36);
            this.tsmiUsers.Text = "Users";
            this.tsmiUsers.Click += new System.EventHandler(this.tsmiUsers_Click);
            // 
            // TSMIpersons
            // 
            this.TSMIpersons.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.TSMIpersons.ForeColor = System.Drawing.Color.White;
            this.TSMIpersons.Image = global::HMS.Properties.Resources.bridesmaids;
            this.TSMIpersons.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.TSMIpersons.ImageTransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.TSMIpersons.Name = "TSMIpersons";
            this.TSMIpersons.Size = new System.Drawing.Size(173, 36);
            this.TSMIpersons.Text = "Persons";
            this.TSMIpersons.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.TSMIpersons.Click += new System.EventHandler(this.TSMIpersons_Click);
            // 
            // tsmiEmployees
            // 
            this.tsmiEmployees.ForeColor = System.Drawing.Color.White;
            this.tsmiEmployees.Image = global::HMS.Properties.Resources.employee1;
            this.tsmiEmployees.Name = "tsmiEmployees";
            this.tsmiEmployees.Size = new System.Drawing.Size(173, 36);
            this.tsmiEmployees.Text = "Employees";
            this.tsmiEmployees.Click += new System.EventHandler(this.tsmiEmployees_Click);
            // 
            // guna2CustomGradientPanel2
            // 
            this.guna2CustomGradientPanel2.Controls.Add(this.guna2CustomGradientPanel3);
            this.guna2CustomGradientPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.guna2CustomGradientPanel2.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.guna2CustomGradientPanel2.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.guna2CustomGradientPanel2.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.guna2CustomGradientPanel2.Location = new System.Drawing.Point(355, 12);
            this.guna2CustomGradientPanel2.Name = "guna2CustomGradientPanel2";
            this.guna2CustomGradientPanel2.Padding = new System.Windows.Forms.Padding(10);
            this.guna2CustomGradientPanel2.Size = new System.Drawing.Size(1437, 1037);
            this.guna2CustomGradientPanel2.TabIndex = 1;
            // 
            // guna2CustomGradientPanel3
            // 
            this.guna2CustomGradientPanel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2CustomGradientPanel3.BorderRadius = 20;
            this.guna2CustomGradientPanel3.Controls.Add(this.guna2CirclePictureBox1);
            this.guna2CustomGradientPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel3.ForeColor = System.Drawing.Color.Transparent;
            this.guna2CustomGradientPanel3.Location = new System.Drawing.Point(10, 10);
            this.guna2CustomGradientPanel3.Name = "guna2CustomGradientPanel3";
            this.guna2CustomGradientPanel3.Size = new System.Drawing.Size(1417, 1017);
            this.guna2CustomGradientPanel3.TabIndex = 0;
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CirclePictureBox1.FillColor = System.Drawing.Color.Transparent;
            this.guna2CirclePictureBox1.Image = global::HMS.Properties.Resources.backgrofund;
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(1417, 1017);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2CirclePictureBox1.TabIndex = 0;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BackColor = System.Drawing.Color.Gainsboro;
            this.guna2CustomGradientPanel1.BorderRadius = 20;
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2CustomGradientPanel4);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Button2);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Button1);
            this.guna2CustomGradientPanel1.Controls.Add(this.btnDashboard);
            this.guna2CustomGradientPanel1.Controls.Add(this.lblEmail);
            this.guna2CustomGradientPanel1.Controls.Add(this.lblUserName);
            this.guna2CustomGradientPanel1.Controls.Add(this.PBuserImage);
            this.guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(12, 12);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(343, 1037);
            this.guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // guna2CustomGradientPanel4
            // 
            this.guna2CustomGradientPanel4.BackColor = System.Drawing.Color.Gainsboro;
            this.guna2CustomGradientPanel4.BorderRadius = 20;
            this.guna2CustomGradientPanel4.Controls.Add(this.btnPayments);
            this.guna2CustomGradientPanel4.Controls.Add(this.PBuserpicture);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnSettings);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnAdministrations);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnServices);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnOders);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnStays);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnRooms);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnReservations);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnGuests);
            this.guna2CustomGradientPanel4.Controls.Add(this.btnDboard);
            this.guna2CustomGradientPanel4.Controls.Add(this.lbusername);
            this.guna2CustomGradientPanel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2CustomGradientPanel4.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.guna2CustomGradientPanel4.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.guna2CustomGradientPanel4.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.guna2CustomGradientPanel4.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.guna2CustomGradientPanel4.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel4.Name = "guna2CustomGradientPanel4";
            this.guna2CustomGradientPanel4.Size = new System.Drawing.Size(343, 1037);
            this.guna2CustomGradientPanel4.TabIndex = 6;
            // 
            // PBuserpicture
            // 
            this.PBuserpicture.BackColor = System.Drawing.Color.Transparent;
            this.PBuserpicture.Image = global::HMS.Properties.Resources.woman;
            this.PBuserpicture.ImageRotate = 0F;
            this.PBuserpicture.Location = new System.Drawing.Point(102, 26);
            this.PBuserpicture.Name = "PBuserpicture";
            this.PBuserpicture.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.PBuserpicture.Size = new System.Drawing.Size(114, 83);
            this.PBuserpicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PBuserpicture.TabIndex = 1;
            this.PBuserpicture.TabStop = false;
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.Transparent;
            this.btnSettings.BorderRadius = 15;
            this.btnSettings.ContextMenuStrip = this.CMSsettings;
            this.btnSettings.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSettings.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSettings.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSettings.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSettings.FillColor = System.Drawing.Color.Transparent;
            this.btnSettings.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Image = global::HMS.Properties.Resources.setting1;
            this.btnSettings.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSettings.ImageSize = new System.Drawing.Size(40, 40);
            this.btnSettings.Location = new System.Drawing.Point(31, 870);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.PressedColor = System.Drawing.Color.Blue;
            this.btnSettings.Size = new System.Drawing.Size(275, 57);
            this.btnSettings.TabIndex = 12;
            this.btnSettings.Text = "Settings";
            this.btnSettings.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnSettings.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // CMSsettings
            // 
            this.CMSsettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.CMSsettings.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMSsettings.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.CMSsettings.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TSMIshowcurrentUserInfo,
            this.TSMIchangePassword,
            this.TSMIsignOut});
            this.CMSsettings.Name = "CMSadministrations";
            this.CMSsettings.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.CMSsettings.Size = new System.Drawing.Size(265, 112);
            // 
            // TSMIshowcurrentUserInfo
            // 
            this.TSMIshowcurrentUserInfo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.TSMIshowcurrentUserInfo.ForeColor = System.Drawing.Color.White;
            this.TSMIshowcurrentUserInfo.Image = global::HMS.Properties.Resources.team;
            this.TSMIshowcurrentUserInfo.Name = "TSMIshowcurrentUserInfo";
            this.TSMIshowcurrentUserInfo.Size = new System.Drawing.Size(264, 36);
            this.TSMIshowcurrentUserInfo.Text = "Show Current User Info";
            this.TSMIshowcurrentUserInfo.Click += new System.EventHandler(this.TSMIshowcurrentUserInfo_Click);
            // 
            // TSMIchangePassword
            // 
            this.TSMIchangePassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.TSMIchangePassword.ForeColor = System.Drawing.Color.White;
            this.TSMIchangePassword.Image = global::HMS.Properties.Resources.bridesmaids;
            this.TSMIchangePassword.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.TSMIchangePassword.ImageTransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.TSMIchangePassword.Name = "TSMIchangePassword";
            this.TSMIchangePassword.Size = new System.Drawing.Size(264, 36);
            this.TSMIchangePassword.Text = "Change Password";
            this.TSMIchangePassword.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.TSMIchangePassword.Click += new System.EventHandler(this.TSMIchangePassword_Click);
            // 
            // TSMIsignOut
            // 
            this.TSMIsignOut.ForeColor = System.Drawing.Color.White;
            this.TSMIsignOut.Image = global::HMS.Properties.Resources.employee1;
            this.TSMIsignOut.Name = "TSMIsignOut";
            this.TSMIsignOut.Size = new System.Drawing.Size(264, 36);
            this.TSMIsignOut.Text = "Sign Out";
            this.TSMIsignOut.Click += new System.EventHandler(this.TSMIsignOut_Click);
            // 
            // btnAdministrations
            // 
            this.btnAdministrations.BackColor = System.Drawing.Color.Transparent;
            this.btnAdministrations.BorderRadius = 15;
            this.btnAdministrations.ContextMenuStrip = this.CMSadministrations;
            this.btnAdministrations.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdministrations.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdministrations.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdministrations.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdministrations.FillColor = System.Drawing.Color.Transparent;
            this.btnAdministrations.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnAdministrations.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdministrations.ForeColor = System.Drawing.Color.White;
            this.btnAdministrations.Image = global::HMS.Properties.Resources.administrator;
            this.btnAdministrations.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAdministrations.ImageSize = new System.Drawing.Size(40, 40);
            this.btnAdministrations.Location = new System.Drawing.Point(28, 795);
            this.btnAdministrations.Name = "btnAdministrations";
            this.btnAdministrations.PressedColor = System.Drawing.Color.Blue;
            this.btnAdministrations.Size = new System.Drawing.Size(275, 57);
            this.btnAdministrations.TabIndex = 10;
            this.btnAdministrations.Text = "Administrations";
            this.btnAdministrations.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnAdministrations.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // btnServices
            // 
            this.btnServices.BackColor = System.Drawing.Color.Transparent;
            this.btnServices.BorderRadius = 15;
            this.btnServices.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnServices.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnServices.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnServices.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnServices.FillColor = System.Drawing.Color.Transparent;
            this.btnServices.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnServices.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServices.ForeColor = System.Drawing.Color.White;
            this.btnServices.Image = global::HMS.Properties.Resources.customer_service;
            this.btnServices.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnServices.ImageSize = new System.Drawing.Size(40, 40);
            this.btnServices.Location = new System.Drawing.Point(31, 645);
            this.btnServices.Name = "btnServices";
            this.btnServices.PressedColor = System.Drawing.Color.Blue;
            this.btnServices.Size = new System.Drawing.Size(275, 57);
            this.btnServices.TabIndex = 9;
            this.btnServices.Text = "Services";
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            this.btnServices.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnServices.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // btnOders
            // 
            this.btnOders.BackColor = System.Drawing.Color.Transparent;
            this.btnOders.BorderRadius = 15;
            this.btnOders.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOders.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOders.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOders.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOders.FillColor = System.Drawing.Color.Transparent;
            this.btnOders.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnOders.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOders.ForeColor = System.Drawing.Color.White;
            this.btnOders.Image = global::HMS.Properties.Resources.Applications;
            this.btnOders.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnOders.ImageSize = new System.Drawing.Size(40, 40);
            this.btnOders.Location = new System.Drawing.Point(34, 570);
            this.btnOders.Name = "btnOders";
            this.btnOders.PressedColor = System.Drawing.Color.Blue;
            this.btnOders.Size = new System.Drawing.Size(275, 57);
            this.btnOders.TabIndex = 8;
            this.btnOders.Text = "Orders";
            this.btnOders.Click += new System.EventHandler(this.btnOders_Click);
            this.btnOders.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnOders.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // btnStays
            // 
            this.btnStays.BackColor = System.Drawing.Color.Transparent;
            this.btnStays.BorderRadius = 15;
            this.btnStays.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnStays.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnStays.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnStays.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnStays.FillColor = System.Drawing.Color.Transparent;
            this.btnStays.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnStays.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStays.ForeColor = System.Drawing.Color.White;
            this.btnStays.Image = global::HMS.Properties.Resources.Stays;
            this.btnStays.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnStays.ImageSize = new System.Drawing.Size(40, 40);
            this.btnStays.Location = new System.Drawing.Point(34, 495);
            this.btnStays.Name = "btnStays";
            this.btnStays.PressedColor = System.Drawing.Color.Blue;
            this.btnStays.Size = new System.Drawing.Size(275, 57);
            this.btnStays.TabIndex = 7;
            this.btnStays.Text = "Stays";
            this.btnStays.Click += new System.EventHandler(this.btnStays_Click);
            this.btnStays.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnStays.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // btnRooms
            // 
            this.btnRooms.BackColor = System.Drawing.Color.Transparent;
            this.btnRooms.BorderRadius = 15;
            this.btnRooms.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRooms.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRooms.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRooms.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRooms.FillColor = System.Drawing.Color.Transparent;
            this.btnRooms.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnRooms.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRooms.ForeColor = System.Drawing.Color.White;
            this.btnRooms.Image = global::HMS.Properties.Resources.living_room;
            this.btnRooms.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnRooms.ImageSize = new System.Drawing.Size(40, 40);
            this.btnRooms.Location = new System.Drawing.Point(34, 420);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.PressedColor = System.Drawing.Color.Blue;
            this.btnRooms.Size = new System.Drawing.Size(275, 57);
            this.btnRooms.TabIndex = 6;
            this.btnRooms.Text = "Rooms";
            this.btnRooms.Click += new System.EventHandler(this.btnRooms_Click);
            this.btnRooms.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnRooms.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // btnReservations
            // 
            this.btnReservations.BackColor = System.Drawing.Color.Transparent;
            this.btnReservations.BorderRadius = 15;
            this.btnReservations.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnReservations.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnReservations.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReservations.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnReservations.FillColor = System.Drawing.Color.Transparent;
            this.btnReservations.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnReservations.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReservations.ForeColor = System.Drawing.Color.White;
            this.btnReservations.Image = global::HMS.Properties.Resources.reservation;
            this.btnReservations.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReservations.ImageSize = new System.Drawing.Size(40, 40);
            this.btnReservations.Location = new System.Drawing.Point(34, 345);
            this.btnReservations.Name = "btnReservations";
            this.btnReservations.PressedColor = System.Drawing.Color.Blue;
            this.btnReservations.Size = new System.Drawing.Size(275, 57);
            this.btnReservations.TabIndex = 5;
            this.btnReservations.Text = "Reservations";
            this.btnReservations.Click += new System.EventHandler(this.btnReservations_Click);
            this.btnReservations.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnReservations.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // btnGuests
            // 
            this.btnGuests.BackColor = System.Drawing.Color.Transparent;
            this.btnGuests.BorderRadius = 15;
            this.btnGuests.ContextMenuStrip = this.CMSGuests;
            this.btnGuests.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGuests.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGuests.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGuests.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGuests.FillColor = System.Drawing.Color.Transparent;
            this.btnGuests.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnGuests.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuests.ForeColor = System.Drawing.Color.White;
            this.btnGuests.Image = global::HMS.Properties.Resources.bridesmaids;
            this.btnGuests.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnGuests.ImageSize = new System.Drawing.Size(40, 40);
            this.btnGuests.Location = new System.Drawing.Point(34, 270);
            this.btnGuests.Name = "btnGuests";
            this.btnGuests.PressedColor = System.Drawing.Color.Blue;
            this.btnGuests.Size = new System.Drawing.Size(275, 57);
            this.btnGuests.TabIndex = 4;
            this.btnGuests.Text = "Guests";
            this.btnGuests.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnGuests.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // CMSGuests
            // 
            this.CMSGuests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.CMSGuests.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMSGuests.ImageScalingSize = new System.Drawing.Size(30, 30);
            this.CMSGuests.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TMSAdNewGuest,
            this.TSMIGuestList});
            this.CMSGuests.Name = "CMSadministrations";
            this.CMSGuests.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.CMSGuests.Size = new System.Drawing.Size(209, 76);
            // 
            // TMSAdNewGuest
            // 
            this.TMSAdNewGuest.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.TMSAdNewGuest.ForeColor = System.Drawing.Color.White;
            this.TMSAdNewGuest.Image = global::HMS.Properties.Resources.desk;
            this.TMSAdNewGuest.Name = "TMSAdNewGuest";
            this.TMSAdNewGuest.Size = new System.Drawing.Size(208, 36);
            this.TMSAdNewGuest.Text = "Add New Guest";
            this.TMSAdNewGuest.Click += new System.EventHandler(this.TMSAdNewGuest_Click);
            // 
            // TSMIGuestList
            // 
            this.TSMIGuestList.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.TSMIGuestList.ForeColor = System.Drawing.Color.White;
            this.TSMIGuestList.Image = global::HMS.Properties.Resources.bridesmaids;
            this.TSMIGuestList.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.TSMIGuestList.ImageTransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(29)))));
            this.TSMIGuestList.Name = "TSMIGuestList";
            this.TSMIGuestList.Size = new System.Drawing.Size(208, 36);
            this.TSMIGuestList.Text = "Guests List";
            this.TSMIGuestList.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.TSMIGuestList.Click += new System.EventHandler(this.TSMIGuestList_Click);
            // 
            // btnDboard
            // 
            this.btnDboard.BackColor = System.Drawing.Color.Transparent;
            this.btnDboard.BorderRadius = 15;
            this.btnDboard.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDboard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDboard.FillColor = System.Drawing.Color.Transparent;
            this.btnDboard.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnDboard.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDboard.ForeColor = System.Drawing.Color.White;
            this.btnDboard.Image = ((System.Drawing.Image)(resources.GetObject("btnDboard.Image")));
            this.btnDboard.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDboard.ImageSize = new System.Drawing.Size(40, 40);
            this.btnDboard.Location = new System.Drawing.Point(31, 195);
            this.btnDboard.Name = "btnDboard";
            this.btnDboard.PressedColor = System.Drawing.Color.Blue;
            this.btnDboard.Size = new System.Drawing.Size(275, 57);
            this.btnDboard.TabIndex = 3;
            this.btnDboard.Text = "Dashboard";
            this.btnDboard.Click += new System.EventHandler(this.btnDboard_Click);
            this.btnDboard.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnDboard.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // lbusername
            // 
            this.lbusername.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lbusername.BackColor = System.Drawing.Color.Transparent;
            this.lbusername.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbusername.ForeColor = System.Drawing.Color.White;
            this.lbusername.Location = new System.Drawing.Point(116, 147);
            this.lbusername.Name = "lbusername";
            this.lbusername.Size = new System.Drawing.Size(101, 26);
            this.lbusername.TabIndex = 1;
            this.lbusername.Text = "UserName";
            // 
            // guna2Button2
            // 
            this.guna2Button2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button2.BorderRadius = 15;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Location = new System.Drawing.Point(34, 365);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(275, 45);
            this.guna2Button2.TabIndex = 5;
            this.guna2Button2.Text = "Dashboard";
            // 
            // guna2Button1
            // 
            this.guna2Button1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button1.BorderRadius = 15;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(34, 299);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(275, 45);
            this.guna2Button1.TabIndex = 4;
            this.guna2Button1.Text = "Dashboard";
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnDashboard.BorderRadius = 15;
            this.btnDashboard.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDashboard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDashboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDashboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDashboard.FillColor = System.Drawing.Color.Transparent;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(31, 244);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(275, 45);
            this.btnDashboard.TabIndex = 3;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnDashboard.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // lblEmail
            // 
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.White;
            this.lblEmail.Location = new System.Drawing.Point(119, 195);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(47, 22);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email";
            // 
            // lblUserName
            // 
            this.lblUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(102, 147);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(87, 22);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "UserName";
            // 
            // PBuserImage
            // 
            this.PBuserImage.BackColor = System.Drawing.Color.Transparent;
            this.PBuserImage.FillColor = System.Drawing.Color.Transparent;
            this.PBuserImage.Image = global::HMS.Properties.Resources.Logo;
            this.PBuserImage.ImageRotate = 0F;
            this.PBuserImage.Location = new System.Drawing.Point(92, 26);
            this.PBuserImage.Name = "PBuserImage";
            this.PBuserImage.Size = new System.Drawing.Size(141, 104);
            this.PBuserImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PBuserImage.TabIndex = 0;
            this.PBuserImage.TabStop = false;
            // 
            // btnPayments
            // 
            this.btnPayments.BackColor = System.Drawing.Color.Transparent;
            this.btnPayments.BorderRadius = 15;
            this.btnPayments.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPayments.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPayments.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPayments.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPayments.FillColor = System.Drawing.Color.Transparent;
            this.btnPayments.FocusedColor = System.Drawing.Color.CornflowerBlue;
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.btnPayments.Image = global::HMS.Properties.Resources.cash_flow;
            this.btnPayments.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPayments.ImageSize = new System.Drawing.Size(40, 40);
            this.btnPayments.Location = new System.Drawing.Point(34, 720);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.PressedColor = System.Drawing.Color.Blue;
            this.btnPayments.Size = new System.Drawing.Size(275, 57);
            this.btnPayments.TabIndex = 13;
            this.btnPayments.Text = "Payments";
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            this.btnPayments.MouseLeave += new System.EventHandler(this.btnexit);
            this.btnPayments.MouseHover += new System.EventHandler(this.btnHover);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1804, 1061);
            this.Controls.Add(this.guna2CustomGradientPanel2);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Silver;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.CMSadministrations.ResumeLayout(false);
            this.guna2CustomGradientPanel2.ResumeLayout(false);
            this.guna2CustomGradientPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            this.guna2CustomGradientPanel4.ResumeLayout(false);
            this.guna2CustomGradientPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBuserpicture)).EndInit();
            this.CMSsettings.ResumeLayout(false);
            this.CMSGuests.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PBuserImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel2;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel3;
        private Guna.UI2.WinForms.Guna2PictureBox PBuserImage;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Button btnDashboard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblEmail;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblUserName;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel4;
        private Guna.UI2.WinForms.Guna2Button btnAdministrations;
        private Guna.UI2.WinForms.Guna2Button btnServices;
        private Guna.UI2.WinForms.Guna2Button btnOders;
        private Guna.UI2.WinForms.Guna2Button btnStays;
        private Guna.UI2.WinForms.Guna2Button btnRooms;
        private Guna.UI2.WinForms.Guna2Button btnReservations;
        private Guna.UI2.WinForms.Guna2Button btnGuests;
        private Guna.UI2.WinForms.Guna2Button btnDboard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbusername;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button btnSettings;
        private System.Windows.Forms.ContextMenuStrip CMSadministrations;
        private System.Windows.Forms.ToolStripMenuItem tsmiUsers;
        private System.Windows.Forms.ToolStripMenuItem TSMIpersons;
        private System.Windows.Forms.ToolStripMenuItem tsmiEmployees;
        private Guna.UI2.WinForms.Guna2CirclePictureBox PBuserpicture;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.ContextMenuStrip CMSsettings;
        private System.Windows.Forms.ToolStripMenuItem TSMIshowcurrentUserInfo;
        private System.Windows.Forms.ToolStripMenuItem TSMIchangePassword;
        private System.Windows.Forms.ToolStripMenuItem TSMIsignOut;
        private System.Windows.Forms.ContextMenuStrip CMSGuests;
        private System.Windows.Forms.ToolStripMenuItem TMSAdNewGuest;
        private System.Windows.Forms.ToolStripMenuItem TSMIGuestList;
        private Guna.UI2.WinForms.Guna2Button btnPayments;
    }
}