using ClsGlobalClasses;
using HMS_Business;
using System;
using System.Data;
using System.Windows.Forms;

namespace HMS.Payments
{
    public partial class FrmManagePayments : Form
    {
        private DataTable _PaymentsTable = new DataTable();

        public FrmManagePayments()
        {
            InitializeComponent();

            this.Load += FrmManagePayments_Load;
            btnClose.Click += btnClose_Click;

            CBfilterBy.SelectedIndexChanged += CBfilterBy_SelectedIndexChanged;
            txtFilterByValue.TextChanged += txtFilterByValue_TextChanged;
            CBInvoiceStatus.SelectedIndexChanged += CBInvoiceStatus_SelectedIndexChanged;

            TSMIaddPayments.Click += TSMIaddPayments_Click;
            TSMIeditinfo.Click += TSMIeditinfo_Click;
            TSMCancel.Click += TSMCancel_Click;

            DGVPayments.CellMouseDown += DGVPayments_CellMouseDown;
        }

        private void _RefreshList()
        {
            DataTable dt = ClsPayment.GetAllPayments();

            if (dt == null)
            {
                ClsUtil.ShowErrorMessage("Failed To Load Payments!");
                return;
            }

            _PaymentsTable = dt.DefaultView.ToTable(
                false, "PaymentID", "InvoiceID", "StayID",
                "CreatdeByUserID", "Paymentdate",
                "PaymentMethodName", "Amount", "Status"
            );

            DGVPayments.DataSource = _PaymentsTable;
            _ConfigureDGV();
            lblNumberOfInvoices.Text = _PaymentsTable.DefaultView.Count.ToString();
        }

        private void _ConfigureDGV()
        {
            if (DGVPayments.Columns.Count == 0)
                return;

            DGVPayments.Columns[0].HeaderText = "Payment ID";
            DGVPayments.Columns[0].Width = 110;

            DGVPayments.Columns[1].HeaderText = "Invoice ID";
            DGVPayments.Columns[1].Width = 110;

            DGVPayments.Columns[2].HeaderText = "Stay ID";
            DGVPayments.Columns[2].Width = 90;

            DGVPayments.Columns[3].HeaderText = "Created By";
            DGVPayments.Columns[3].Width = 120;

            DGVPayments.Columns[4].HeaderText = "Payment Date";
            DGVPayments.Columns[4].Width = 170;

            DGVPayments.Columns[5].HeaderText = "Payment Method";
            DGVPayments.Columns[5].Width = 180;

            DGVPayments.Columns[6].HeaderText = "Amount";
            DGVPayments.Columns[6].Width = 120;

            DGVPayments.Columns[7].HeaderText = "Status";
            DGVPayments.Columns[7].Width = 120;
        }

        private void FrmManagePayments_Load(object sender, EventArgs e)
        {
            CBfilterBy.SelectedIndex = 0;
            CBInvoiceStatus.SelectedIndex = 0;
            _RefreshList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CBfilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            CBInvoiceStatus.Visible = CBfilterBy.Text == "Status";

            txtFilterByValue.Visible =
                CBfilterBy.SelectedIndex > 0 && !CBInvoiceStatus.Visible;

            _PaymentsTable.DefaultView.RowFilter = "";

            if (CBInvoiceStatus.Visible)
                CBInvoiceStatus.SelectedIndex = 0;

            if (txtFilterByValue.Visible)
            {
                txtFilterByValue.Text = "";
                txtFilterByValue.Focus();
            }

            lblNumberOfInvoices.Text = _PaymentsTable.DefaultView.Count.ToString();
        }

        private void txtFilterByValue_TextChanged(object sender, EventArgs e)
        {
            string ColumnName = "";

            switch (CBfilterBy.Text)
            {
                case "Payment ID":
                    ColumnName = "PaymentID";
                    break;
                case "Invoice ID":
                    ColumnName = "InvoiceID";
                    break;
                case "StayID":
                    ColumnName = "StayID";
                    break;
                case "User ID":
                    ColumnName = "CreatdeByUserID";
                    break;
            }

            if (ColumnName == "" || string.IsNullOrWhiteSpace(txtFilterByValue.Text))
            {
                _PaymentsTable.DefaultView.RowFilter = "";
            }
            else if (int.TryParse(txtFilterByValue.Text, out int ID))
            {
                _PaymentsTable.DefaultView.RowFilter = $"[{ColumnName}] = {ID}";
            }
            else
            {
                _PaymentsTable.DefaultView.RowFilter = "1 = 0";
            }

            lblNumberOfInvoices.Text = _PaymentsTable.DefaultView.Count.ToString();
        }

        private void CBInvoiceStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CBfilterBy.Text != "Status")
                return;

            if (CBInvoiceStatus.SelectedIndex <= 0)
                _PaymentsTable.DefaultView.RowFilter = "";
            else
                _PaymentsTable.DefaultView.RowFilter =
                    $"[Status] = '{CBInvoiceStatus.Text}'";

            lblNumberOfInvoices.Text = _PaymentsTable.DefaultView.Count.ToString();
        }

        private void TSMIaddPayments_Click(object sender, EventArgs e)
        {
            FrmAddEdditPayment frm = new FrmAddEdditPayment();
            frm.ShowDialog();
            _RefreshList();
        }

        private void TSMIeditinfo_Click(object sender, EventArgs e)
        {
            if (DGVPayments.CurrentRow == null)
                return;

            int PaymentID = Convert.ToInt32(
                DGVPayments.CurrentRow.Cells[0].Value);

            FrmAddEdditPayment frm = new FrmAddEdditPayment(PaymentID);
            frm.ShowDialog();
            _RefreshList();
        }

        private void TSMCancel_Click(object sender, EventArgs e)
        {
            if (DGVPayments.CurrentRow == null)
                return;

            int PaymentID = Convert.ToInt32(
                DGVPayments.CurrentRow.Cells[0].Value);

            ClsPayment payment = ClsPayment.Find(PaymentID);
            if (payment == null)
                return;

            if (MessageBox.Show("Are You Sure You Want To Cancel This Payment?",
                "Confirmation!", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (payment.Delete())
                {
                    ClsUtil.ShowSuccessMessage("Payment Cancelled Successfully!");
                    _RefreshList();
                }
                else
                {
                    ClsUtil.ShowErrorMessage("An Error Occurred!");
                }
            }
        }

        private void DGVPayments_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
            //{
            //    DGVPayments.ClearSelection();
            //    DGVPayments.Rows[e.RowIndex].Selected = true;
            //    DGVPayments.CurrentCell = DGVPayments.Rows[e.RowIndex].Cells[e.ColumnIndex];
            //}
        }
    }
}