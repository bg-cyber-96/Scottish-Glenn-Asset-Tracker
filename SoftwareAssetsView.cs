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

        // A check to the fields before saving. Returns false and tells the
        // user which fields to complete if anything is missing.
        private bool ValidateSoftwareInput()
        {
            string missing = "";

            if (string.IsNullOrWhiteSpace(txtOSName.Text))
                missing += "\n- OS Name";

            if (string.IsNullOrWhiteSpace(txtOSVersion.Text))
                missing += "\n- Version";

            if (string.IsNullOrWhiteSpace(txtOSManufacturer.Text))
                missing += "\n- Manufacturer";

            if (missing != "")
            {
                MessageBox.Show(
                    "Please complete the following fields:" + missing,
                    "Missing Software Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        // Builds a SoftwareAsset from the values in the text boxes
        private SoftwareAsset ReadSoftwareFromForm()
        {
            return new SoftwareAsset
            {
                SoftwareAssetID = selectedSoftwareID,
                OSName = txtOSName.Text.Trim(),
                OSVersion = txtOSVersion.Text.Trim(),
                Manufacturer = txtOSManufacturer.Text.Trim()
            };
        }

        // Returns TRUE if the SQL Server rejects the save, because
        // the same OS name, version and manufacturer already exist
        private static bool IsDuplicateError(SqlException ex)
        {
            return ex.Number == 2627 || ex.Number == 2601;
        }

        private void btnRefreshSoftware_Click(object sender, EventArgs e)
        {
            LoadSoftwareDetails();
        }

        private void btnAddSoftware_Click(object sender, EventArgs e)
        {
            if (!ValidateSoftwareInput())
            {
                return;
            }

            try
            {
                AssetManager assetManager = new AssetManager();
                assetManager.AddSoftwareAsset(ReadSoftwareFromForm());

                LoadSoftwareData();

                MessageBox.Show(
                    "Software asset added successfully.",
                    "Software Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException ex) when (IsDuplicateError(ex))
            {
                MessageBox.Show(
                    "This software asset already exists.\n\n" +
                    "Select it in the list instead of adding it again.",
                    "Duplicate Software",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add the software asset.\n\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
