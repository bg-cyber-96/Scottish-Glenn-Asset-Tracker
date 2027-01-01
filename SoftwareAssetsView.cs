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
            LoadHardwareIntoComboBox();
        }

        private void LoadSoftwareData()
        {
            try
            {
                AssetManager assetManager = new AssetManager();

                lblTotalSoftwareCount.Text =
                    assetManager.GetSoftwareAssetCount().ToString();

                lblTotalLinksCount.Text =
                    assetManager.GetLinkCount().ToString();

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

        private void dvgSoftware_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dvgSoftware.Rows[e.RowIndex];

            selectedSoftwareID = Convert.ToInt32(row.Cells["SoftwareAssetID"].Value);

            txtOSName.Text = row.Cells["OSName"].Value?.ToString() ?? "";
            txtOSVersion.Text = row.Cells["OSVersion"].Value?.ToString() ?? "";
            txtOSManufacturer.Text = row.Cells["Manufacturer"].Value?.ToString() ?? "";

            // A row is selected, so Update and Delete can now be used
            btnUpdateSoftware.Enabled = true;
            btnDeleteSoftware.Enabled = true;

            grpInstalledOn.Enabled = true;
            LoadInstalledOn();
        }

        // Clears the selection and refills the boxes with this computer's details
        private void ClearSoftwareForm()
        {
            selectedSoftwareID = 0;

            dvgSoftware.ClearSelection();

            LoadSoftwareDetails();

            btnUpdateSoftware.Enabled = false;
            btnDeleteSoftware.Enabled = false;

            grpInstalledOn.Enabled = false;
            dvgInstalledOn.DataSource = null;
            cmbHardwareAsset.SelectedIndex = -1;
        }

        private void btnClearSoftware_Click(object sender, EventArgs e)
        {
            ClearSoftwareForm();
        }

        private void btnUpdateSoftware_Click(object sender, EventArgs e)
        {
            if (selectedSoftwareID == 0)
            {
                MessageBox.Show(
                    "Please select a software asset to update.",
                    "No Software Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidateSoftwareInput())
            {
                return;
            }

            try
            {
                AssetManager assetManager = new AssetManager();
                assetManager.UpdateSoftwareAsset(ReadSoftwareFromForm());

                LoadSoftwareData();

                MessageBox.Show(
                    "Software asset updated successfully.",
                    "Software Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearSoftwareForm();
            }
            catch (SqlException ex) when (IsDuplicateError(ex))
            {
                MessageBox.Show(
                    "Another software asset already has this OS name, " +
                    "version and manufacturer.",
                    "Duplicate Software",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update the software asset.\n\n" + ex.Message,
                    "Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSoftware_Click(object sender, EventArgs e)
        {
            if (selectedSoftwareID == 0)
            {
                MessageBox.Show(
                    "Please select a software asset to delete.",
                    "No Software Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Deleting also removes the software's hardware links
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete software asset ID " +
                selectedSoftwareID + "?\n\n" +
                "Its links to hardware assets will also be removed. " +
                "This action cannot be undone.",
                "Confirm Software Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                AssetManager assetManager = new AssetManager();
                assetManager.DeleteSoftwareAsset(selectedSoftwareID);

                LoadSoftwareData();

                MessageBox.Show(
                    "Software asset deleted successfully.",
                    "Software Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearSoftwareForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete the software asset.\n\n" + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Fills the hardware dropdown.
        private void LoadHardwareIntoComboBox()
        {
            try
            {
                AssetManager assetManager = new AssetManager();
                DataTable hardware = assetManager.ViewHardwareAssets();

                hardware.Columns.Add("DisplayName", typeof(string));

                foreach (DataRow row in hardware.Rows)
                {
                    row["DisplayName"] =
                        row["HardwareAssetID"] + " - " + row["SystemName"] +
                        " (" + row["FirstName"] + " " + row["LastName"] + ")";
                }

                cmbHardwareAsset.DataSource = hardware;
                cmbHardwareAsset.DisplayMember = "DisplayName";
                cmbHardwareAsset.ValueMember = "HardwareAssetID";
                cmbHardwareAsset.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load hardware assets.\n\n" + ex.Message,
                    "Hardware Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Shows in which hardware asset the selected software is installed on.
        private void LoadInstalledOn()
        {
            try
            {
                AssetManager assetManager = new AssetManager();

                dvgInstalledOn.DataSource =
                    assetManager.GetHardwareForSoftware(selectedSoftwareID);

                dvgInstalledOn.Columns["HardwareAssetID"].HeaderText = "ID";
                dvgInstalledOn.Columns["SystemName"].HeaderText = "System Name";
                dvgInstalledOn.Columns["AssignedTo"].HeaderText = "Assigned To";
                dvgInstalledOn.Columns["LinkDate"].HeaderText = "Linked On";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load installations.\n\n" + ex.Message,
                    "Installed On Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLinkSoftware_Click(object sender, EventArgs e)
        {
            if (selectedSoftwareID == 0)
            {
                MessageBox.Show(
                    "Please select a software asset in the list first.",
                    "No Software Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbHardwareAsset.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please choose the hardware asset this software is installed on.",
                    "Hardware Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int hardwareAssetID = Convert.ToInt32(cmbHardwareAsset.SelectedValue);

            try
            {
                AssetManager assetManager = new AssetManager();
                assetManager.LinkSoftwareToHardware(hardwareAssetID, selectedSoftwareID);

                LoadInstalledOn();

                lblTotalLinksCount.Text = assetManager.GetLinkCount().ToString();

                MessageBox.Show(
                    "Software linked to the hardware asset. " +
                    "Today's date has been recorded.",
                    "Link Created",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                cmbHardwareAsset.SelectedIndex = -1;
            }
            catch (SqlException ex) when (IsDuplicateError(ex))
            {
                MessageBox.Show(
                    "This software is already linked to that hardware asset.",
                    "Link Already Exists",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to link the software.\n\n" + ex.Message,
                    "Link Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
