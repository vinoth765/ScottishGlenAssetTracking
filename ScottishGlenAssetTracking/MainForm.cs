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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadDashboardCounts();
        }
        private void LoadDashboardCounts()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string assetQuery = "SELECT COUNT(*) FROM Assets";
                    SqlCommand assetCommand = new SqlCommand(assetQuery, connection);
                    totalAssetsLabel.Text = assetCommand.ExecuteScalar().ToString();

                    string employeeQuery = "SELECT COUNT(*) FROM Employees";
                    SqlCommand employeeCommand = new SqlCommand(employeeQuery, connection);
                    totalEmployeesLabel.Text = employeeCommand.ExecuteScalar().ToString();

                    string departmentQuery = "SELECT COUNT(*) FROM Departments";
                    SqlCommand departmentCommand = new SqlCommand(departmentQuery, connection);
                    totalDepartmentsLabel.Text = departmentCommand.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard information.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void assetsButton_Click(object sender, EventArgs e)
        {
            AssetsForm assetsForm = new AssetsForm();
            assetsForm.ShowDialog();
            LoadDashboardCounts();
        }

        private void employeesButton_Click(object sender, EventArgs e)
        {
            EmployeesForm employeesForm = new EmployeesForm();
            employeesForm.ShowDialog();
            LoadDashboardCounts();
        }

        private void dashboardButton_Click(object sender, EventArgs e)
        {
            LoadDashboardCounts();

            MessageBox.Show(
                "Dashboard information has been refreshed.",
                "Dashboard Refreshed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }

}
