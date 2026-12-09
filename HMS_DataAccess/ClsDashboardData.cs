
using ClsGlobalClasses;
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace HMS_DataAccess
{
    public class ClsDashboardData
    {
        private static int GetIntValue(string FunctionName)
        {
            try
            {
                string ConnString = ConfigurationManager.AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(ConnString))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        $"SELECT dbo.{FunctionName}()", conn))
                    {
                        conn.Open();

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                            return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ClsUtil.ClsLogger.LogError(
                    $"Failed to execute function {FunctionName}", ex);
            }

            return 0;
        }

        private static decimal GetDecimalValue(string FunctionName)
        {
            try
            {
                string ConnString = ConfigurationManager.AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(ConnString))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        $"SELECT dbo.{FunctionName}()", conn))
                    {
                        conn.Open();

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                            return Convert.ToDecimal(result);
                    }
                }
            }
            catch (Exception ex)
            {
                ClsUtil.ClsLogger.LogError(
                    $"Failed to execute function {FunctionName}", ex);
            }

            return 0;
        }

        public static int GetNumberOfActiveStays()
        {
            return GetIntValue("FN_GetNumberOfActiveStays");
        }

        public static int GetTotalAvailableRooms()
        {
            return GetIntValue("FN_GetTotalAvailableRooms");
        }

        public static int GetTotalCleaningRooms()
        {
            return GetIntValue("FN_GetTotalCleaningRooms");
        }

        public static int GetTotalGuests()
        {
            return GetIntValue("FN_GetTotalGuests");
        }

        public static int GetTotalMaintenanceRooms()
        {
            return GetIntValue("FN_GetTotalMaintenanceRooms");
        }

        public static int GetTotalOccupiedRooms()
        {
            return GetIntValue("FN_GetTotalOccupiedRooms");
        }

        public static decimal GetTotalOutstandingBalance()
        {
            return GetDecimalValue("FN_GetTotalOutstandingBalance");
        }

        public static int GetTotalReservedRooms()
        {
            return GetIntValue("FN_GetTotalReservedRooms");
        }

        public static decimal GetTotalRevenue()
        {
            return GetDecimalValue("FN_GetTotalRevenue");
        }

        public static int GetTotalRooms()
        {
            return GetIntValue("FN_GetTotalRooms");
        }

        public static int GetTotalReservations()
        {
            return GetIntValue("FN_GetTotalReservations");
        }
    }
}
