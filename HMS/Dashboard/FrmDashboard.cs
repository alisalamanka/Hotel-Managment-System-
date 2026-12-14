using HMS.Properties;
using HMS_Business;
using System.Windows.Forms;

namespace HMS.Dashboard
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void _LoadKPIs()
        {
            UCroomsKpi.Title = " Rooms";
            UCroomsKpi.Value = ClsDashboard.GetTotalRooms().ToString();
            UCroomsKpi.KpiImage = Resources.hotel_room;

            UCGuestsKPI.Title = " Guests";
            UCGuestsKPI.Value = ClsDashboard.GetTotalGuests().ToString();
            UCGuestsKPI.KpiImage = Resources.ManagePersons;

            UCreservationsKPI.Title = " Reservations";
            UCreservationsKPI.Value = ClsDashboard.GetTotalReservations().ToString();
            UCreservationsKPI.KpiImage = Resources.Reservationss;

            UCstaysKPI.Title = " Active Stays";
            UCstaysKPI.Value = ClsDashboard.GetNumberOfActiveStays().ToString();
            UCstaysKPI.KpiImage = Resources.positive;

            UCrevenuKPI.Title = " Revenu ";
            UCrevenuKPI.Value = ClsDashboard.GetTotalRevenue().ToString("C");
            UCrevenuKPI.KpiImage = Resources.RevenuKPI;

            UCOutstandingKpi.Title = " Outstanding Balance";
            UCOutstandingKpi.Value = ClsDashboard.GetTotalOutstandingBalance().ToString("C");
            UCOutstandingKpi.KpiImage = Resources.Outstanding;


            UCGuestsKPI.LoadKpi();
            UCrevenuKPI.LoadKpi();
            UCroomsKpi.LoadKpi();
            UCOutstandingKpi.LoadKpi();
            UCstaysKPI.LoadKpi();
            UCreservationsKPI.LoadKpi();
        }

        private void FrmDashboard_Load(object sender, System.EventArgs e)
        {
            _LoadKPIs();
        }
    }
}
