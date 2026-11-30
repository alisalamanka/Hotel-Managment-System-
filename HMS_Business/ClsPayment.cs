using ClsGlobalClasses;
using HMS_DataAccess;
using System;
using System.Data;

namespace HMS_Business
{
    public class ClsPayment
    {
        public int? PaymentID { get; set; }
        public int StayID { get; set; }
        public int ApplicationID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
        public int CreatedByUserID { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }

        public enum EnMode
        {
            AddNew = 0,
            Update = 1
        }

        public EnMode Mode { get; set; }

        public ClsPayment()
        {
            PaymentID = null;
            StayID = 0;
            ApplicationID = 0;
            Amount = 0m;
            PaymentMethod = "";
            PaymentDate = DateTime.Now;
            CreatedByUserID = 0;
            Notes = "";
            Status = "Active";

            Mode = EnMode.AddNew;
        }

        private ClsPayment(
            int paymentID,
            int stayID,
            int applicationID,
            decimal amount,
            string paymentMethod,
            DateTime paymentDate,
            int createdByUserID,
            string notes,
            string status)
        {
            this.PaymentID = paymentID;
            this.StayID = stayID;
            this.ApplicationID = applicationID;
            this.Amount = amount;
            this.PaymentMethod = paymentMethod;
            this.PaymentDate = paymentDate;
            this.CreatedByUserID = createdByUserID;
            this.Notes = notes;
            this.Status = status;

            Mode = EnMode.Update;
        }

        public static ClsPayment Find(int paymentID)
        {
            int stayID = 0;
            int applicationID = 0;
            decimal amount = 0m;
            string paymentMethod = "";
            DateTime paymentDate = DateTime.MinValue;
            int createdByUserID = 0;
            string notes = "";
            string status = "";
            Exception error = null;

            bool isFound = ClsPaymentData.GetPaymentInfoByID(
                paymentID,
                ref stayID,
                ref applicationID,
                ref amount,
                ref paymentMethod,
                ref paymentDate,
                ref createdByUserID,
                ref notes,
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
                stayID,
                applicationID,
                amount,
                paymentMethod,
                paymentDate,
                createdByUserID,
                notes,
                status);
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

        private bool _AddNewPayment()
        {
            Exception error = null;

            int? newPaymentID = ClsPaymentData.AddNewPayment(
                this.StayID,
                this.ApplicationID,
                this.Amount,
                this.PaymentMethod,
                this.PaymentDate,
                this.CreatedByUserID,
                this.Notes,
                this.Status,
                ref error);

            if (!newPaymentID.HasValue || newPaymentID.Value <= 0)
            {
                if (error != null)
                {
                    ClsUtil.ClsLogger.LogError($"Failed to add new payment for StayID = {this.StayID}", error);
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
                this.StayID,
                this.ApplicationID,
                this.Amount,
                this.PaymentMethod,
                this.PaymentDate,
                this.Notes,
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
                this.Status = "Cancelled";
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