using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Scottish_Glen_Asset_Tracking
{
    public partial class ScottishGlenForm : Form
    {
        public ScottishGlenForm()
        {
            InitializeComponent();

            AssetsView assetsView = new AssetsView();

            ShowView(new AssetsView());

            assetsView.Dock = DockStyle.Fill;
        }

        private void ShowView(UserControl view)
        {
            pnlMainContent.Controls.Clear();
            view.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(view);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTotalAssetsTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalEmployeesTitle_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAssets_Click(object sender, EventArgs e)
        {
            ShowView(new AssetsView());
            SetActivateButton(btnAssets);
        }

        private void btnEmployees_click(object sender, EventArgs e)
        {
            ShowView(new EmployeesView());
            SetActivateButton(btnEmployees);
        }

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            ShowView(new DepartmentsView());
            SetActivateButton(btnDepartments);
        }

        private void btnSoftware_Click(object sender, EventArgs e)
        {
            ShowView(new SoftwareAssetsView());
            SetActivateButton(btnSoftware);
        }

        private void SetActivateButton(Button activeButton)
        {
            Button[] navButtons = { btnAssets, btnSoftware, btnEmployees, btnDepartments };

            foreach (Button button in navButtons)
            {
                button.BackColor = Color.WhiteSmoke;
                button.ForeColor = Color.FromArgb(36, 59, 83);
            }

            activeButton.BackColor = Color.FromArgb(52, 120, 184);
            activeButton.ForeColor = Color.White;
        }
    }
  
}
