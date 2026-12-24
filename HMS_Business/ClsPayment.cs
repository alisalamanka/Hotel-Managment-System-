using ClsGlobalClasses;
using HMS_DataAccess;
using System;
using System.Data;

namespace HMS_Business
{
    public class ClsPayment
    {
        public int? PaymentID { get; set; }
        public int InvoiceID { get; set; }
        public ClsInvoice InvoiceInfo { get; set; }
        public decimal Amount { get; set; }
        public int PaymentMethodID { get; set; }
        public DateTime PaymentDate { get; set; }
        public int CreatedByUserID { get; set; }
        public int Status { get; set; }

        public enum EnMode
        {
            AddNew = 0,
            Update = 1
        }

        public EnMode Mode { get; set; }

        public ClsPayment()
        {
            PaymentID = null;
            InvoiceID = -1;
            Amount = 0m;
            PaymentMethodID = -1;
            PaymentDate = DateTime.Now;
            CreatedByUserID = 0;
            Status = 1;

            Mode = EnMode.AddNew;
        }

        private ClsPayment(
            int paymentID,
            int InvoiceID,
            decimal amount,
            int paymentMethodID,
            DateTime paymentDate,
            int createdByUserID,
            int status)
        {
            this.PaymentID = paymentID;
            this.InvoiceID = InvoiceID;
            InvoiceInfo = ClsInvoice.Find(this.InvoiceID);
            this.Amount = amount;
            this.PaymentMethodID = paymentMethodID;
            this.PaymentDate = paymentDate;
            this.CreatedByUserID = createdByUserID;
            this.Status = status;

            Mode = EnMode.Update;
        }

        public static ClsPayment Find(int paymentID)
        {
            int InvoiceID = 0;
            decimal amount = 0m;
            int paymentMethodID = -1;
            DateTime paymentDate = DateTime.MinValue;
            int createdByUserID = 0;
            int status = 1;
            Exception error = null;

            bool isFound = ClsPaymentData.GetPaymentInfoByID(
                paymentID,
                ref InvoiceID,
                ref amount,
                ref paymentMethodID,
                ref paymentDate,
                ref createdByUserID,
                ref status,
                ref error);

            if (!isFound)
            {
                if (error != null)
                {
                    ClsUtil.ClsLogger.LogError($"Failed to get payment with ID = {paymentID}", error);
                }
                return null;
            }

            return new ClsPayment(
                paymentID,
                InvoiceID,
                amount,
                paymentMethodID,
                paymentDate,
                createdByUserID,
                status);
        }

        public static string GetPaymentMethodeString(int ID)
        {
            switch (ID)
            {
                case 1:
                    return "Cash";
                case 2:
                    return "Credit Card";
                case 3:
                    return "Debit Card";
                case 4:
                    return "Bank Transfer";
                default:
                    return "Cash";

            }
        }

        public static string GetStatusString(int ID)
        {
            switch (ID)
            {
                case 1:
                    return "Confirmed";
                case 2:
                    return "Cancelled";

                default:
                    return "Confirmed";
            }
        }

        public static DataTable GetAllPayments()
        {
            Exception error = null;
            DataTable dt = ClsPaymentData.GetAllPayments(ref error);

            if (error != null)
            {
                ClsUtil.ClsLogger.LogError("Failed to get all payments", error);
                return null;
            }

            return dt;
        }

        public static DataTable GetAllPaymentMethods()
        {
            Exception error = null;
            DataTable dt = ClsPaymentData.GetAllPaymentMethods(ref error);

            if (error != null)
            {
                ClsUtil.ClsLogger.LogError("Failed to get all payment Methods", error);
                return null;
            }

            return dt;
        }


        private bool _AddNewPayment()
        {
            Exception error = null;

            int? newPaymentID = ClsPaymentData.AddNewPayment(
                this.InvoiceID,
                this.Amount,
                this.PaymentMethodID,
                this.PaymentDate,
                this.CreatedByUserID,
                this.Status,
                ref error);

            if (!newPaymentID.HasValue || newPaymentID.Value <= 0)
            {
                if (error != null)
                {
                    ClsUtil.ClsLogger.LogError($"Failed to add new payment for InvoiceID = {this.InvoiceID}", error);
                }
                return false;
            }

            this.PaymentID = newPaymentID.Value;
            return true;
        }

        private bool _UpdatePayment()
        {
            if (!this.PaymentID.HasValue || this.PaymentID.Value <= 0)
                return false;

            Exception error = null;

            bool isUpdated = ClsPaymentData.UpdatePayment(
                this.PaymentID.Value,
                this.InvoiceID,
                this.Amount,
                this.PaymentMethodID,
                this.CreatedByUserID,
                this.PaymentDate,
                this.Status,
                ref error);

            if (!isUpdated && error != null)
            {
                ClsUtil.ClsLogger.LogError($"Failed to update payment with ID = {this.PaymentID.Value}", error);
            }

            return isUpdated;
        }

        public bool Delete()
        {
            if (!this.PaymentID.HasValue || this.PaymentID.Value <= 0)
                return false;

            Exception error = null;
            bool isDeleted = ClsPaymentData.DeletePayment(this.PaymentID.Value, ref error);

            if (isDeleted)
            {
                this.Status = 2;
            }
            else if (error != null)
            {
                ClsUtil.ClsLogger.LogError($"Failed to delete payment with ID = {this.PaymentID.Value}", error);
            }

            return isDeleted;
        }

        public static bool DeletePayment(int paymentID)
        {
            Exception error = null;
            bool isDeleted = ClsPaymentData.DeletePayment(paymentID, ref error);

            if (!isDeleted && error != null)
            {
                ClsUtil.ClsLogger.LogError($"Failed to delete payment with ID = {paymentID}", error);
            }

            return isDeleted;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewPayment())
                    {
                        Mode = EnMode.Update;
                        return this.PaymentID.HasValue;
                    }
                    return false;

                case EnMode.Update:
                    return _UpdatePayment();

                default:
                    return false;
            }
        }
    }
}