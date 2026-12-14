using System.Drawing;
using System.Windows.Forms;

namespace HMS.Dashboard.Controls
{
    public partial class ctrlKpiCard : UserControl
    {
        public string Title { get; set; }
        public string Value { get; set; }

        public Image KpiImage { get; set; }

        public ctrlKpiCard()
        {
            InitializeComponent();
        }
        public void LoadKpi()
        {
            lblTitle.Text = Title;
            lblValue.Text = Value;
            PBKPI.Image = KpiImage;

        }
        private void ctrlKpiCard_Load(object sender, System.EventArgs e)
        {

        }
    }
}