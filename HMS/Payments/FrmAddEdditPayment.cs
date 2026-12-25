using ClsGlobalClasses;
using HMS_Business;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace HMS.Payments
{
    public partial class FrmAddEdditPayment : Form
    {
        private int? _PaymentID;
        private ClsPayment _PaymentInfo = new ClsPayment();

        private enum EnMode
        {
            Add = 1,
            Update = 2
        }

        private EnMode _mode;

        public FrmAddEdditPayment()
        {
            InitializeComponent();
            _mode = EnMode.Add;
        }

        public FrmAddEdditPayment(int PaymentID)
        {
            InitializeComponent();
            _PaymentID = PaymentID;
            _PaymentInfo = ClsPayment.Find(_PaymentID.Value);

            if (_PaymentInfo == null)
            {
                ClsUtil.ShowErrorMessage(
                    $"No Payment With ID {_PaymentID.Value}");
                return;
            }

            _mode = EnMode.Update;
        }

        private void _LoadDefaultValues()
        {
            CBPaymentMethode.DataSource =
                ClsPayment.GetAllPaymentMethods();
            CBPaymentMethode.DisplayMember = "PaymentMethodName";
            CBPaymentMethode.ValueMember = "PaymentMethodID";

            CBstatus.DataSource = new string[]
            {
                ClsPayment.GetStatusString(1),
                ClsPayment.GetStatusString(2)
            };

            txtUserID.Enabled = false;

            switch (_mode)
            {
                case EnMode.Add:
                    lblTitle.Text = "Add New Payment";
                    lblPaymentID.Text = "????";
                    txtInvoiceID.Text = "";
                    txtAmount.Text = "";
                    txtUserID.Text = CLSglobal.LoggedInUser.UserID.ToString();
                    lblPaymentDate.Text = _PaymentInfo.PaymentDate.ToString("g");
                    CBstatus.SelectedIndex = 0;
                    break;

                case EnMode.Update:
                    lblTitle.Text = "Update Payment";
                    lblPaymentID.Text = _PaymentInfo.PaymentID.ToString();
                    txtInvoiceID.Text = _PaymentInfo.InvoiceID.ToString();
                    txtAmount.Text = _PaymentInfo.Amount.ToString();
                    txtUserID.Text = _PaymentInfo.CreatedByUserID.ToString();
                    lblPaymentDate.Text = _PaymentInfo.PaymentDate.ToString("g");
                    CBPaymentMethode.SelectedValue = _PaymentInfo.PaymentMethodID;
                    CBstatus.SelectedIndex = _PaymentInfo.Status - 1;
                    break;
            }
        }

        private void _FillNewInfo()
        {
            _PaymentInfo.InvoiceID = int.Parse(txtInvoiceID.Text);
            _PaymentInfo.Amount = decimal.Parse(txtAmount.Text);
            _PaymentInfo.PaymentMethodID =
                Convert.ToInt32(CBPaymentMethode.SelectedValue);
            _PaymentInfo.CreatedByUserID = int.Parse(txtUserID.Text);
            _PaymentInfo.Status = CBstatus.SelectedIndex + 1;
        }

        private void FrmAddEdditPayment_Load(object sender, EventArgs e)
        {
            if (_PaymentInfo == null)
                return;

            _LoadDefaultValues();
        }

        private void txtInvoiceID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvoiceID.Text))
            {
                errorProvider1.SetError(txtInvoiceID, "Invoice ID Cannot Be Null");
                e.Cancel = true;
            }
            else if (!int.TryParse(txtInvoiceID.Text, out int invoiceID)
                     || invoiceID <= 0)
            {
                errorProvider1.SetError(txtInvoiceID, "Please Enter A Valid Invoice ID!");
                e.Cancel = true;
            }
            else if (ClsInvoice.Find(invoiceID) == null)
            {
                errorProvider1.SetError(txtInvoiceID, $"No Invoice With ID = {invoiceID}");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtInvoiceID, "");
            }
        }

        private void txtAmount_Validating(object sender, CancelEventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                errorProvider1.SetError(txtAmount, "Please Enter A Valid Amount!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtAmount, "");
            }
        }

        private void CBPaymentMethode_Validating(object sender, CancelEventArgs e)
        {
            if (CBPaymentMethode.SelectedValue == null)
            {
                errorProvider1.SetError(CBPaymentMethode, "Please Select A Payment Method");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(CBPaymentMethode, "");
            }
        }

        private void CBstatus_Validating(object sender, CancelEventArgs e)
        {
            if (CBstatus.SelectedItem == null)
            {
                errorProvider1.SetError(CBstatus, "Please Select A Status");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(CBstatus, "");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_PaymentInfo == null)
                return;

            if (!ValidateChildren())
            {
                ClsUtil.ShowErrorMessage("Please Correct The Errors Before Save!");
                return;
            }

            _FillNewInfo();

            if (_PaymentInfo.Save())
            {
                _mode = EnMode.Update;
                _PaymentID = _PaymentInfo.PaymentID;
                _PaymentInfo.Mode = ClsPayment.EnMode.Update;

                lblPaymentID.Text = _PaymentInfo.PaymentID.ToString();
                lblTitle.Text = "Update Payment";

                ClsUtil.ShowSuccessMessage("Payment Saved Successfully!");
            }
            else
            {
                ClsUtil.ShowErrorMessage("Failed To Save Payment!");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtUserID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserID.Text))
            {
                errorProvider1.SetError(txtUserID, "UserID is required");
                e.Cancel = true;
            }
            else if (Clsuser.Find(int.Parse(txtUserID.Text)) == null)
            {
                errorProvider1.SetError(txtUserID, $"No User With ID = {txtUserID.Text}");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtUserID, "");

            }
        }
    }
}