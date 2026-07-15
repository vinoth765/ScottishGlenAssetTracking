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
using System.Management;
using System.Net;
using System.Net.Sockets;

namespace ScottishGlenAssetTracking
{
    public partial class AddAssetForm : Form
    {
        public AddAssetForm()
        {
            InitializeComponent();
            LoadEmployees();
        }
        private void LoadEmployees()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    string query = @"
                SELECT 
                    EmployeeID,
                    FirstName + ' ' + LastName AS FullName
                FROM Employees
                ORDER BY FirstName, LastName;";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable employeeTable = new DataTable();
                    adapter.Fill(employeeTable);

                    employeeComboBox.DataSource = employeeTable;
                    employeeComboBox.DisplayMember = "FullName";
                    employeeComboBox.ValueMember = "EmployeeID";
                    employeeComboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load employees.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void saveAssetButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(systemNameTextBox.Text) ||
       string.IsNullOrWhiteSpace(manufacturerTextBox.Text) ||
       string.IsNullOrWhiteSpace(modelTextBox.Text) ||
       assetTypeComboBox.SelectedIndex == -1 ||
       string.IsNullOrWhiteSpace(ipAddressTextBox.Text) ||
       employeeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            IPAddress parsedAddress;

            if (!IPAddress.TryParse(ipAddressTextBox.Text.Trim(), out parsedAddress))
            {
                MessageBox.Show(
                    "Please enter a valid IP address.",
                    "Invalid IP Address",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                ipAddressTextBox.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                INSERT INTO Assets
                (
                    SystemName,
                    Manufacturer,
                    Model,
                    AssetType,
                    IPAddress,
                    PurchaseDate,
                    Notes,
                    EmployeeID
                )
                VALUES
                (
                    @SystemName,
                    @Manufacturer,
                    @Model,
                    @AssetType,
                    @IPAddress,
                    @PurchaseDate,
                    @Notes,
                    @EmployeeID
                );";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@SystemName",
                            systemNameTextBox.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@Manufacturer",
                            manufacturerTextBox.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@Model",
                            modelTextBox.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@AssetType",
                            assetTypeComboBox.SelectedItem.ToString()
                        );

                        command.Parameters.AddWithValue(
                            "@IPAddress",
                            ipAddressTextBox.Text.Trim()
                        );

                        if (purchaseDatePicker.Checked)
                        {
                            command.Parameters.AddWithValue(
                                "@PurchaseDate",
                                purchaseDatePicker.Value.Date
                            );
                        }
                        else
                        {
                            command.Parameters.AddWithValue(
                                "@PurchaseDate",
                                DBNull.Value
                            );
                        }

                        if (string.IsNullOrWhiteSpace(notesTextBox.Text))
                        {
                            command.Parameters.AddWithValue(
                                "@Notes",
                                DBNull.Value
                            );
                        }
                        else
                        {
                            command.Parameters.AddWithValue(
                                "@Notes",
                                notesTextBox.Text.Trim()
                            );
                        }

                        command.Parameters.AddWithValue(
                            "@EmployeeID",
                            employeeComboBox.SelectedValue
                        );

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Asset added successfully.",
                    "Asset Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save the asset.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void detectHardwareButton_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    systemNameTextBox.Text = Environment.MachineName;
                    ipAddressTextBox.Text = GetLocalIPAddress();

                    using (ManagementObjectSearcher searcher =
                        new ManagementObjectSearcher(
                            "SELECT Manufacturer, Model FROM Win32_ComputerSystem"))
                    {
                        foreach (ManagementObject system in searcher.Get())
                        {
                            manufacturerTextBox.Text =
                                system["Manufacturer"]?.ToString() ?? "";

                            modelTextBox.Text =
                                system["Model"]?.ToString() ?? "";

                            break;
                        }
                    }

                    assetTypeComboBox.SelectedItem = "Desktop";

                    MessageBox.Show(
                        "Hardware details detected successfully.",
                        "Hardware Detection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to detect hardware details.\n" + ex.Message,
                        "Detection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
        private string GetLocalIPAddress()
        {
            foreach (IPAddress address in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (address.AddressFamily == AddressFamily.InterNetwork)
                {
                    return address.ToString();
                }
            }

            return "Not available";
        }
    }
}