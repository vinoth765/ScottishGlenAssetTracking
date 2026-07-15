using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScottishGlenAssetTracking
{
    public partial class EditEmployeeForm : Form
    {
        private int selectedEmployeeID;
        public EditEmployeeForm(int employeeID)
        {
            InitializeComponent();

            selectedEmployeeID = employeeID;

            LoadDepartments();
            LoadEmployeeDetails();
        }
        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    string query = @"
                SELECT
                    DepartmentID,
                    DepartmentName
                FROM Departments
                ORDER BY DepartmentName;";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable departmentTable = new DataTable();
                    adapter.Fill(departmentTable);

                    departmentComboBox.DataSource = departmentTable;
                    departmentComboBox.DisplayMember = "DepartmentName";
                    departmentComboBox.ValueMember = "DepartmentID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load departments.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void LoadEmployeeDetails()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    FirstName,
                    LastName,
                    EmailAddress,
                    DepartmentID
                FROM Employees
                WHERE EmployeeID = @EmployeeID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@EmployeeID",
                            selectedEmployeeID
                        );

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                firstNameTextBox.Text =
                                    reader["FirstName"].ToString();

                                lastNameTextBox.Text =
                                    reader["LastName"].ToString();

                                emailAddressTextBox.Text =
                                    reader["EmailAddress"].ToString();

                                departmentComboBox.SelectedValue =
                                    Convert.ToInt32(reader["DepartmentID"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load employee details.\n" + ex.Message,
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

        private void updateEmployeeButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
        string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||
        string.IsNullOrWhiteSpace(emailAddressTextBox.Text) ||
        departmentComboBox.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                MailAddress email = new MailAddress(emailAddressTextBox.Text.Trim());
            }
            catch
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                emailAddressTextBox.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                UPDATE Employees
                SET
                    FirstName = @FirstName,
                    LastName = @LastName,
                    EmailAddress = @EmailAddress,
                    DepartmentID = @DepartmentID
                WHERE EmployeeID = @EmployeeID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@FirstName",
                            firstNameTextBox.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@LastName",
                            lastNameTextBox.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@EmailAddress",
                            emailAddressTextBox.Text.Trim()
                        );

                        command.Parameters.AddWithValue(
                            "@DepartmentID",
                            departmentComboBox.SelectedValue
                        );

                        command.Parameters.AddWithValue(
                            "@EmployeeID",
                            selectedEmployeeID
                        );

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Employee updated successfully.",
                    "Employee Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Unable to update the employee.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
