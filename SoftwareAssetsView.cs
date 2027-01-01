using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Scottish_Glen_Asset_Tracking
{
    public partial class SoftwareAssetsView : UserControl
    {

        private int selectedSoftwareID = 0;

        public SoftwareAssetsView()
        {
            InitializeComponent();

            Dock = DockStyle.Fill;

            btnUpdateSoftware.Enabled = false;
            btnDeleteSoftware.Enabled = false;

            grpInstalledOn.Enabled = false;

            LoadSoftwareData();
            LoadSoftwareDetails();
        }

        private void LoadSoftwareData()
        {
            try
            {
                AssetManager assetManager = new AssetManager();

                lblTotalSoftwareCount.Text =
                    assetManager.GetSoftwareAssetCount().ToString();

                dvgSoftware.DataSource = assetManager.GetSoftwareAssets();

                // Show readable headers instead of database column names
                dvgSoftware.Columns["SoftwareAssetID"].HeaderText = "ID";
                dvgSoftware.Columns["OSName"].HeaderText = "OS Name";
                dvgSoftware.Columns["OSVersion"].HeaderText = "Version";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load software assets.\n\n" + ex.Message,
                    "Software Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error );
            }
        }

        private void LoadSoftwareDetails()
        {
            try
            {
                AssetManager assetManager = new AssetManager();
                SoftwareAsset detected = assetManager.CollectSoftwareDetails();

                txtOSName.Text = CleanDetectedValue(detected.OSName);
                txtOSVersion.Text = CleanDetectedValue(detected.OSVersion);
                txtOSManufacturer.Text = CleanDetectedValue(detected.Manufacturer);

                if (txtOSName.Text == "" ||
                    txtOSVersion.Text == "" ||
                    txtOSManufacturer.Text == "")
                {
                    MessageBox.Show(
                        "Some software details could not be detected. " +
                        "Please enter the missing details manually.",
                        "Software Detection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch ( Exception ex )
            {
                MessageBox.Show(
                    "Unable to detect software details.\n\n" + ex.Message,
                    "Software Detection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // The WMI helper returning "Unknown" when it can't read a value.
        // Turned into an empty box so the user can manually type the real value.
        private static string CleanDetectedValue(string value)
        {
            return value == null || value == "Unknown" ? "" : value;
        }

        private void btnRefreshSoftware_Click(object sender, EventArgs e)
        {
            LoadSoftwareDetails();
        }
    }
}
