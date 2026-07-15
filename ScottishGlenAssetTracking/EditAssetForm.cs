using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlenAssetTracking
{
    public partial class EditAssetForm : Form
    {
        private int selectedAssetID;
        public EditAssetForm(int assetID)
        {
            InitializeComponent();

            selectedAssetID = assetID;

            LoadEmployees();
            LoadAssetDetails();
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
        private void LoadAssetDetails()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    SystemName,
                    Manufacturer,
                    Model,
                    AssetType,
                    IPAddress,
                    PurchaseDate,
                    Notes,
                    EmployeeID
                FROM Assets
                WHERE AssetID = @AssetID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AssetID", selectedAssetID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                systemNameTextBox.Text = reader["SystemName"].ToString();
                                manufacturerTextBox.Text = reader["Manufacturer"].ToString();
                                modelTextBox.Text = reader["Model"].ToString();
                                assetTypeComboBox.Text = reader["AssetType"].ToString();
                                ipAddressTextBox.Text = reader["IPAddress"].ToString();
                                notesTextBox.Text = reader["Notes"].ToString();
                                employeeComboBox.SelectedValue =
                                    Convert.ToInt32(reader["EmployeeID"]);

                                if (reader["PurchaseDate"] == DBNull.Value)
                                {
                                    purchaseDatePicker.Checked = false;
                                }
                                else
                                {
                                    purchaseDatePicker.Value =
                                        Convert.ToDateTime(reader["PurchaseDate"]);
                                    purchaseDatePicker.Checked = true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load asset details.\n" + ex.Message,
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
                UPDATE Assets
                SET
                    SystemName = @SystemName,
                    Manufacturer = @Manufacturer,
                    Model = @Model,
                    AssetType = @AssetType,
                    IPAddress = @IPAddress,
                    PurchaseDate = @PurchaseDate,
                    Notes = @Notes,
                    EmployeeID = @EmployeeID
                WHERE AssetID = @AssetID;";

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

                        command.Parameters.AddWithValue(
                            "@AssetID",
                            selectedAssetID
                        );

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Asset updated successfully.",
                    "Asset Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update the asset.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
