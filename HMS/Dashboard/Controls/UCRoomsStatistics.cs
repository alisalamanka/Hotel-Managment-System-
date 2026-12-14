
using HMS_Business;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HMS.Dashboard.Controls
{
    public partial class UCRoomsStatistics : UserControl
    {
        public UCRoomsStatistics()
        {
            InitializeComponent();
        }

        public void LoadRoomsDoughnutChart()
        {
            int occupied = ClsDashboard.GetTotalOccupiedRooms();
            int available = ClsDashboard.GetTotalAvailableRooms();
            int cleaning = ClsDashboard.GetTotalCleaningRooms();
            int maintenance = ClsDashboard.GetTotalMaintenanceRooms();
            int reserved = ClsDashboard.GetTotalReservedRooms();

            gunaChart1.XAxes.Display = false;
            gunaChart1.YAxes.Display = false;

            gunaChart1.Datasets.Clear();
            gunaDoughnutDataset1.DataPoints.Clear();
            gunaDoughnutDataset1.FillColors.Clear();

            gunaDoughnutDataset1.Label = "Room Statistics";

            if (available > 0)
            {
                gunaDoughnutDataset1.DataPoints.Add("Available", available);
                gunaDoughnutDataset1.FillColors.Add(
                    Color.FromArgb(46, 204, 113));
            }

            if (reserved > 0)
            {
                gunaDoughnutDataset1.DataPoints.Add("Reserved", reserved);
                gunaDoughnutDataset1.FillColors.Add(
                    Color.FromArgb(52, 152, 219));
            }

            if (occupied > 0)
            {
                gunaDoughnutDataset1.DataPoints.Add("Occupied", occupied);
                gunaDoughnutDataset1.FillColors.Add(
                    Color.FromArgb(155, 89, 182));
            }

            if (cleaning > 0)
            {
                gunaDoughnutDataset1.DataPoints.Add("Cleaning", cleaning);
                gunaDoughnutDataset1.FillColors.Add(
                    Color.FromArgb(241, 196, 15));
            }

            if (maintenance > 0)
            {
                gunaDoughnutDataset1.DataPoints.Add("Maintenance", maintenance);
                gunaDoughnutDataset1.FillColors.Add(
                    Color.FromArgb(231, 76, 60));
            }

            gunaChart1.Datasets.Add(gunaDoughnutDataset1);

            gunaChart1.Invalidate();
        }

        private void UCRoomsStatistics_Load(object sender, EventArgs e)
        {
            LoadRoomsDoughnutChart();
        }

        private void gunaChart1_Load(object sender, EventArgs e)
        {

        }
    }
}
