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
    public partial class AssetsForm : Form
    {
        public AssetsForm()
        {
            InitializeComponent();
            LoadAssets();
        }
        private void LoadAssets()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    string query = @"
                SELECT
                    A.AssetID,
                    A.SystemName,
                    A.Manufacturer,
                    A.Model,
                    A.AssetType,
                    A.IPAddress,
                    A.PurchaseDate,
                    A.Notes,
                    E.FirstName + ' ' + E.LastName AS AssignedEmployee
                FROM Assets A
                INNER JOIN Employees E
                    ON A.EmployeeID = E.EmployeeID
                ORDER BY A.AssetID;";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable assetTable = new DataTable();
                    adapter.Fill(assetTable);

                    assetsDataGridView.DataSource = assetTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load asset records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void addAssetButton_Click(object sender, EventArgs e)
        {
            AddAssetForm addAssetForm = new AddAssetForm();

            if (addAssetForm.ShowDialog() == DialogResult.OK)
            {
                LoadAssets();
            }
        }

        private void editAssetButton_Click(object sender, EventArgs e)
        {
            if (assetsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an asset to edit.",
                    "No Asset Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int assetID = Convert.ToInt32(
                assetsDataGridView.SelectedRows[0].Cells["AssetID"].Value
            );

            EditAssetForm editAssetForm = new EditAssetForm(assetID);

            if (editAssetForm.ShowDialog() == DialogResult.OK)
            {
                LoadAssets();
            }
        }

        private void deleteAssetButton_Click(object sender, EventArgs e)
        {
            if (assetsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an asset to delete.",
                    "No Asset Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int assetID = Convert.ToInt32(
                assetsDataGridView.SelectedRows[0].Cells["AssetID"].Value
            );

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to delete the selected asset?",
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

                    string query = "DELETE FROM Assets WHERE AssetID = @AssetID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AssetID", assetID);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Asset deleted successfully.",
                    "Asset Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadAssets();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete the asset.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
