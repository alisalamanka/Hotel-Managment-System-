using Guna.UI2.WinForms;
using HMS.Dashboard;
using HMS.Employees;
using HMS.Guests;
using HMS.Order;
using HMS.Payments;
using HMS.People;
using HMS.Reservations;
using HMS.Rooms;
using HMS.Services;
using HMS.Stays;
using HMS.Users;
using HMS_Business;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HMS
{
    public partial class MainForm : Form
    {
        private FrmLogin _LoginForm = new FrmLogin();
        public MainForm(FrmLogin loginForm)
        {
            InitializeComponent();
            _LoginForm = loginForm;
        }

        private void btnHover(object sender, EventArgs e)
        {
            Guna2Button btn = (Guna2Button)sender;
            btn.FillColor = Color.White;
            btn.ForeColor = Color.FromArgb(24, 26, 29);
        }

        private void btnexit(object sender, EventArgs e)
        {
            Guna2Button btn = (Guna2Button)sender;
            btn.FillColor = Color.FromArgb(24, 26, 29);
            btn.ForeColor = Color.White;
        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }



        private void MainForm_Load(object sender, EventArgs e)
        {
            lbusername.Text = CLSglobal.LoggedInUser.Username;
        }

        private void TSMIpersons_Click(object sender, EventArgs e)
        {
            FrmManagePersons frm = new FrmManagePersons();
            frm.ShowDialog();
        }

        private void tsmiEmployees_Click(object sender, EventArgs e)
        {
            FrmManageEmployees frm = new FrmManageEmployees();
            frm.ShowDialog();
        }

        private void tsmiUsers_Click(object sender, EventArgs e)
        {
            FRMlistUsers frm = new FRMlistUsers();
            frm.ShowDialog();
        }

        private void TSMIshowcurrentUserInfo_Click(object sender, EventArgs e)
        {
            UserDetailsForm frm = new UserDetailsForm(CLSglobal.LoggedInUser.UserID);
            frm.ShowDialog();
        }

        private void TSMIchangePassword_Click(object sender, EventArgs e)
        {
            FrmChangePassword frm = new FrmChangePassword(CLSglobal.LoggedInUser.UserID.Value);
            frm.ShowDialog();
        }

        private void TSMIsignOut_Click(object sender, EventArgs e)
        {
            _LoginForm.Show();
            this.Hide();
        }

        private void TMSAdNewGuest_Click(object sender, EventArgs e)
        {
            FrmAddEditGuestForm frm = new FrmAddEditGuestForm();
            frm.ShowDialog();
        }

        private void TSMIGuestList_Click(object sender, EventArgs e)
        {
            FrmManageGuests frm = new FrmManageGuests();
            frm.ShowDialog();

        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            FrmManageRooms frm = new FrmManageRooms();
            frm.ShowDialog();
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            FrmReservationsList frm = new FrmReservationsList();
            frm.ShowDialog();
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            FrmManageServices frm = new FrmManageServices();
            frm.ShowDialog();
        }

        private void btnOders_Click(object sender, EventArgs e)
        {
            FrmManageOrders frm = new FrmManageOrders();
            frm.ShowDialog();
        }

        private void btnStays_Click(object sender, EventArgs e)
        {
            FrmManageStays frm = new FrmManageStays();
            frm.ShowDialog();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            FrmManagePayments frm = new FrmManagePayments();
            frm.ShowDialog();
        }

        private void btnDboard_Click(object sender, EventArgs e)
        {
            FrmDashboard frm = new FrmDashboard();
            frm.ShowDialog();
        }
    }
}
