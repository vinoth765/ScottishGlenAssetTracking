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

namespace ScottishGlenAssetTracking
{
    public partial class EmployeesForm : Form
    {
        public EmployeesForm()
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
                    E.EmployeeID,
                    E.FirstName,
                    E.LastName,
                    E.EmailAddress,
                    D.DepartmentName
                FROM Employees E
                INNER JOIN Departments D
                    ON E.DepartmentID = D.DepartmentID
                ORDER BY E.EmployeeID;";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable employeeTable = new DataTable();
                    adapter.Fill(employeeTable);

                    employeesDataGridView.DataSource = employeeTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load employee records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void addEmployeeButton_Click(object sender, EventArgs e)
        {
            AddEmployeeForm addEmployeeForm = new AddEmployeeForm();

            if (addEmployeeForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        private void editEmployeeButton_Click(object sender, EventArgs e)
        {
            if (employeesDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an employee to edit.",
                    "No Employee Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int employeeID = Convert.ToInt32(
                employeesDataGridView.SelectedRows[0].Cells["EmployeeID"].Value
            );

            EditEmployeeForm editEmployeeForm =
                new EditEmployeeForm(employeeID);

            if (editEmployeeForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        private void deleteEmployeeButton_Click(object sender, EventArgs e)
        {
            if (employeesDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an employee to delete.",
                    "No Employee Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int employeeID = Convert.ToInt32(
                employeesDataGridView.SelectedRows[0].Cells["EmployeeID"].Value
            );

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to delete the selected employee?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EmployeeID", employeeID);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Employee deleted successfully.",
                    "Employee Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadEmployees();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "This employee cannot be deleted because one or more assets are assigned to them.",
                    "Delete Not Allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
