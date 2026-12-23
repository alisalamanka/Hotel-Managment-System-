using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HMS_DataAccess
{
    public class ClsPaymentData
    {
        public static bool GetPaymentInfoByID(
            int paymentID,
            ref int InvoiceID,
            ref decimal amount,
            ref int paymentMethodID,
            ref DateTime paymentDate,
            ref int createdByUserID,
            ref string notes,
            ref string status,
            ref Exception error)
        {
            bool isFound = false;
            error = null;

            try
            {
                string connString = ConfigurationManager.AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetPaymentInfoByID", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PaymentID", paymentID);

                        conn.Open();

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                isFound = true;
                                InvoiceID = Convert.ToInt32(dr["InvoiceID"]);
                                amount = Convert.ToDecimal(dr["Amount"]);
                                paymentMethodID = Convert.ToInt16(dr["PaymentMethodID"]);
                                paymentDate = Convert.ToDateTime(dr["PaymentDate"]);
                                createdByUserID = Convert.ToInt32(dr["CreatedByUserID"]);
                                notes = dr["Notes"] != DBNull.Value ? dr["Notes"].ToString() : "";
                                status = dr["Status"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isFound = false;
                error = ex;
            }

            return isFound;
        }

        public static DataTable GetAllPayments(ref Exception error)
        {
            DataTable dt = new DataTable();
            error = null;

            try
            {
                string connString = ConfigurationManager.AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetPAllPayments", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        conn.Open();

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex;
            }

            return dt;
        }

        public static DataTable GetAllPaymentMethods(ref Exception error)
        {
            DataTable dt = new DataTable();
            error = null;

            try
            {
                string connString = ConfigurationManager.AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_GetPaymentMethodesList", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        conn.Open();

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex;
            }

            return dt;
        }


        public static int? AddNewPayment(
            int InvoiceID,
            decimal amount,
            int paymentMethodID,
            DateTime paymentDate,
            int createdByUserID,
            string status,
            ref Exception error)
        {
            int? paymentID = null;
            error = null;

            try
            {
                string connString = ConfigurationManager.AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_AddPayment", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@InvoiceID", InvoiceID);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@PaymentMethodID", paymentMethodID);
                        cmd.Parameters.AddWithValue("@PaymentDate", paymentDate);
                        cmd.Parameters.AddWithValue("@UserID", createdByUserID);

                        cmd.Parameters.AddWithValue("@Status", status);

                        SqlParameter newIdParam = new SqlParameter("@NewID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(newIdParam);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        if (newIdParam.Value != null && newIdParam.Value != DBNull.Value)
                        {
                            paymentID = Convert.ToInt32(newIdParam.Value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                paymentID = null;
                error = ex;
            }

            return paymentID;
        }

        public static bool UpdatePayment(
            int paymentID,
            int Invoice,
            decimal amount,
            int UserID,
            int paymentMethodID,
            DateTime paymentDate,
            string status,
            ref Exception error)
        {
            bool isUpdated = false;
            error = null;

            try
            {
                string connString = ConfigurationManager.AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_UpdatePayment", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                        cmd.Parameters.AddWithValue("@InvoiceID", Invoice);
                        cmd.Parameters.AddWithValue("@Amount", amount);
                        cmd.Parameters.AddWithValue("@UserID", UserID);
                        cmd.Parameters.AddWithValue("@PaymentMethodeID", paymentMethodID);

                        cmd.Parameters.AddWithValue("@PaymentDate", paymentDate);

                        cmd.Parameters.AddWithValue("@Statue", status);

                        SqlParameter updatedParam = new SqlParameter("@Updated", SqlDbType.Bit)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(updatedParam);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        if (updatedParam.Value != null && updatedParam.Value != DBNull.Value)
                        {
                            isUpdated = Convert.ToBoolean(updatedParam.Value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isUpdated = false;
                error = ex;
            }

            return isUpdated;
        }

        public static bool DeletePayment(int paymentID, ref Exception error)
        {
            bool isDeleted = false;
            error = null;

            try
            {
                string connString = ConfigurationManager.AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_deletePayment", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@PaymentID", paymentID);

                        SqlParameter deletedParam = new SqlParameter("@deleted", SqlDbType.Bit)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(deletedParam);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        if (deletedParam.Value != null && deletedParam.Value != DBNull.Value)
                        {
                            isDeleted = Convert.ToBoolean(deletedParam.Value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isDeleted = false;
                error = ex;
            }

            return isDeleted;
        }
    }
}