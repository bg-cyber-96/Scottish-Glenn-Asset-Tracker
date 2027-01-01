using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;


namespace Scottish_Glen_Asset_Tracking
{
    internal class AssetManager     // Renamed from 'AssetDataAccess'
    {
        private readonly string connectionString;

        public AssetManager()
        {
            connectionString = ConfigurationManager
                .ConnectionStrings["ScottishGlenConnection"]
                .ConnectionString;
        }

        public DataTable GetDepartments()
        {
            DataTable departments = new DataTable();

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query =
                    "SELECT DepartmentID, DepartmentName " +
                    "FROM dbo.Departments " +
                    "ORDER BY DepartmentID;";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(departments);
                }
            }

            return departments;
        }

        public DataTable GetEmployees()
        {
            DataTable employees = new DataTable();

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query =
                    "SELECT e.EmployeeID, e.Firstname, " +
                    "e.LastName, e.Email, e.DepartmentID, " +
                    "d.DepartmentName " +
                    "FROM dbo.Employees AS e " +
                    "INNER JOIN dbo.Departments AS d " +
                    "ON e.DepartmentID = d.DepartmentID " +
                    "ORDER BY e.LastName, e.FirstName;";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(employees);
                }
            }

            return employees;
        }

        public DataTable ViewHardwareAssets()
        {
            DataTable assets = new DataTable();

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query =
                    "SELECT a.HardwareAssetID, a.SystemName, a.Model, " +
                    "a.Manufacturer, a.AssetType, a.IPAddress, " +
                    "a.PurchaseDate, a.Notes, a.EmployeeID, " +
                    "e.FirstName + ' ' + e.LastName AS AssignedTo " +
                    "FROM dbo.HardwareAssets AS a " +
                    "INNER JOIN dbo.Employees AS e " +
                    "ON a.EmployeeID = e.EmployeeID " +
                    "ORDER BY a.HardwareAssetID;";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(assets);
                }
            }

            return assets;
        }

        public int GetHardwareAssetCount()
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM dbo.HardwareAssets;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }

        public int GetEmployeeCount()
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM dbo.Employees;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }

        public int AddEmployee(Employee employee)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
            INSERT INTO Employees
                (FirstName, LastName, Email, DepartmentID)
            VALUES
                (@FirstName, @LastName, @Email, @DepartmentID);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                    command.Parameters.AddWithValue("@LastName", employee.LastName);
                    command.Parameters.AddWithValue("@Email", employee.Email);
                    command.Parameters.AddWithValue("@DepartmentID", employee.DepartmentID);

                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }

        public int UpdateEmployee(Employee employee)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
            UPDATE Employees
            SET FirstName = @FirstName,
                LastName = @LastName,
                Email = @Email,
                DepartmentID = @DepartmentID
            WHERE EmployeeID = @EmployeeID;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@FirstName", employee.FirstName);

                    command.Parameters.AddWithValue(
                        "@LastName", employee.LastName);

                    command.Parameters.AddWithValue(
                        "@Email", employee.Email);

                    command.Parameters.AddWithValue(
                        "@DepartmentID", employee.DepartmentID);

                    command.Parameters.AddWithValue(
                        "@EmployeeID", employee.EmployeeID);

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        public int DeleteEmployee(int employeeID)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query =
                    "DELETE FROM dbo.Employees " +
                    "WHERE EmployeeID = @EmployeeID;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@EmployeeID",
                        SqlDbType.Int).Value = employeeID;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        public int AddHardwareAsset(HardwareAsset asset)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO dbo.HardwareAssets
                        (SystemName, Model, Manufacturer, AssetType,
                         IPAddress, PurchaseDate, Notes, EmployeeID)
                    VALUES
                        (@SystemName, @Model, @Manufacturer, @AssetType,
                         @IPAddress, @PurchaseDate, @Notes, @EmployeeID);

                    SELECT CAST (SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@SystemName", asset.SystemName);

                    command.Parameters.AddWithValue(
                        "@Model", (object)asset.Model ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Manufacturer", (object)asset.Manufacturer ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@AssetType", asset.AssetType);

                    command.Parameters.AddWithValue(
                        "@IPAddress", (object)asset.IPAddress ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@PurchaseDate", asset.PurchaseDate.Date);

                    command.Parameters.AddWithValue(
                        "@Notes", (object)asset.Notes ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@EmployeeID", asset.EmployeeID);

                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }

        public int UpdateHardwareAsset(HardwareAsset asset)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE dbo.HardwareAssets
                    SET SystemName = @SystemName,
                    Model = @Model,
                    Manufacturer = @Manufacturer,
                    AssetType = @AssetType,
                    IPAddress = @IPAddress,
                    PurchaseDate = @PurchaseDate,
                    Notes = @Notes,
                    EmployeeID = @EmployeeID
                    WHERE HardwareAssetID = @HardwareAssetID;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@SystemName", asset.SystemName);

                    command.Parameters.AddWithValue(
                        "@Model", (object)asset.Model ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Manufacturer", (object)asset.Manufacturer ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@AssetType", asset.AssetType);

                    command.Parameters.AddWithValue(
                        "@IPAddress", (object)asset.IPAddress ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@PurchaseDate", asset.PurchaseDate.Date);

                    command.Parameters.AddWithValue(
                        "@Notes", (object)asset.Notes ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@EmployeeID", asset.EmployeeID);

                    command.Parameters.AddWithValue(
                        "@HardwareAssetID", asset.HardwareAssetID);

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        public int DeleteHardwareAsset(int assetID)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE FROM dbo.HardwareAssets
                    WHERE HardwareAssetID = @HardwareAssetID;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@HardwareAssetID", SqlDbType.Int).Value = assetID;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        // Collects the operating system details of the device the application
        // is running on
        public SoftwareAsset CollectSoftwareDetails()
        {
            SoftwareInfoProvider software = new SoftwareInfoProvider();

            return new SoftwareAsset
            {
                OSName = software.GetOSName(),
                OSVersion = software.GetOSVersion(),
                Manufacturer = software.GetOSManufacturer(),
            };
        }

        // Rerutn all software assets
        public DataTable GetSoftwareAssets()
        {
            DataTable software = new DataTable();

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query =
                    "SELECT SoftwareAssetID, OSName, OSVersion, Manufacturer " +
                    "FROM dbo.SoftwareAssets " +
                    "ORDER BY SoftwareAssetID;";

                using (SqlDataAdapter adapter =
                       new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(software);
                }
            }

            return software;
        }

        // Returns the total number of sotfware assets
        public int GetSoftwareAssetCount()
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM dbo.SoftwareAssets;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }

        // Inserts a new software asset and retuns its generated ID.
        // Returns a SqlException with #2627 if the same OS name, version
        // and manufacturer already exist.
        public int AddSoftwareAsset(SoftwareAsset software)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO dbo.SoftwareAssets
                        (OSName, OSVersion, Manufacturer)
                    VALUES
                        (@OSName, @OSVersion, @Manufacturer);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@OSName",
                        SqlDbType.NVarChar, 150).Value = software.OSName;

                    command.Parameters.Add("@OSVersion",
                        SqlDbType.NVarChar, 100).Value = software.OSVersion;

                    command.Parameters.Add("@Manufacturer",
                        SqlDbType.NVarChar, 150).Value = software.Manufacturer;

                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }

        // Updates an existing software asset
        public int UpdateSoftwareAsset(SoftwareAsset software)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE dbo.SoftwareAssets
                    SET OSName = @OSName,
                        OSVersion = @OSVersion,
                        Manufacturer = @Manufacturer
                    WHERE SoftwareAssetID = @SoftwareAssetID;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@OSName",
                        SqlDbType.NVarChar, 150).Value = software.OSName;

                    command.Parameters.Add("@OSVersion",
                        SqlDbType.NVarChar, 100).Value = software.OSVersion;

                    command.Parameters.Add("@Manufacturer",
                        SqlDbType.NVarChar, 150).Value = software.Manufacturer;

                    command.Parameters.Add("@SoftwareAssetID",
                        SqlDbType.Int).Value = software.SoftwareAssetID;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        // Deletes the software asset. Its link to hardware assets is
        // removed automatically
        public int DeleteSoftwareAsset(int softwareAssetID)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE FROM dbo.SoftwareAssets
                    WHERE SoftwareAssetID = @SoftwareAssetID;";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@SoftwareAssetID",
                        SqlDbType.Int).Value = softwareAssetID;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        // Links a software asset to a hardware asset.
        public int LinkSoftwareToHardware(int hardwareAssetID, int softwareAssetID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO dbo.HardwareSoftwareLinks
                        (HardwareAssetID, SoftwareAssetID)
                    VALUES
                        (@HardwareAssetID, @SoftwareAssetID);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@HardwareAssetID",
                        SqlDbType.Int).Value = hardwareAssetID;

                    command.Parameters.Add("@SoftwareAssetID",
                        SqlDbType.Int).Value = softwareAssetID;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        // Returns the hardware assets, a software asset is installed on.
        public DataTable GetHardwareForSoftware(int softwareAssetID)
        {
            DataTable hardware = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT h.HardwareAssetID, h.SystemName,
                           e.FirstName + ' ' + e.LastName AS AssignedTo,
                           l.LinkDate
                    FROM dbo.HardwareSoftwareLinks AS l
                    INNER JOIN dbo.HardwareAssets AS h
                        ON l.HardwareAssetID = h.HardwareAssetID
                    INNER JOIN dbo.Employees AS e
                        ON h.EmployeeID = e.EmployeeID
                    WHERE l.SoftwareAssetID = @SoftwareAssetID
                    ORDER BY l.LinkDate DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@SoftwareAssetID",
                        SqlDbType.Int).Value = softwareAssetID;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(hardware);
                    }
                }
            }

            return hardware;
        }

        // Return the software installed on a hardware asset.
        public DataTable ViewLinkedSoftware(int hardwareAssetID)
        {
            DataTable software = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT s.SoftwareAssetID, s.OSName, s.OSVersion,
                           s.Manufacturer, l.LinkDate
                    FROM dbo.HardwareSoftwareLinks AS l
                    INNER JOIN dbo.SoftwareAssets AS s
                        ON l.SoftwareAssetID = s.SoftwareAssetID
                    WHERE l.HardwareAssetID = @HardwareAssetID
                    ORDER BY l.LinkDate DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@HardwareAssetID",
                        SqlDbType.Int).Value = hardwareAssetID;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(software);
                    }
                }
            }

            return software;
        }

        // Returns the total number of hardware-software links
        public int GetLinkCount()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM dbo.HardwareSoftwareLinks;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }

    }
}
