
using HMS_DataAccess;

namespace HMS_Business
{
    public class ClsDashboard
    {
        public static int GetNumberOfActiveStays()
        {
            return ClsDashboardData.GetNumberOfActiveStays();
        }

        public static int GetTotalAvailableRooms()
        {
            return ClsDashboardData.GetTotalAvailableRooms();
        }

        public static int GetTotalCleaningRooms()
        {
            return ClsDashboardData.GetTotalCleaningRooms();
        }

        public static int GetTotalGuests()
        {
            return ClsDashboardData.GetTotalGuests();
        }

        public static int GetTotalMaintenanceRooms()
        {
            return ClsDashboardData.GetTotalMaintenanceRooms();
        }

        public static int GetTotalOccupiedRooms()
        {
            return ClsDashboardData.GetTotalOccupiedRooms();
        }

        public static decimal GetTotalOutstandingBalance()
        {
            return ClsDashboardData.GetTotalOutstandingBalance();
        }

        public static int GetTotalReservedRooms()
        {
            return ClsDashboardData.GetTotalReservedRooms();
        }

        public static decimal GetTotalRevenue()
        {
            return ClsDashboardData.GetTotalRevenue();
        }

        public static int GetTotalRooms()
        {
            return ClsDashboardData.GetTotalRooms();
        }

        public static int GetTotalReservations()
        {
            return ClsDashboardData.GetTotalReservations();
        }
    }
}
