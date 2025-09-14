using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pharmacy_Management_Sysytem.BusinessLogic;
using Pharmacy_Management_Sysytem.Services;

namespace Pharmacy_Management_Sysytem
{
    public partial class ucViewUser : UserControl
    {
        private readonly IMedicineService _medicineService;

        public ucViewUser()
        {
            InitializeComponent();
            _medicineService = Program.Services.MedicineService;
        }

        void showDataInTable()
        {
            try
            {
                var result = _medicineService.GetAllMedicines();
                if (result.IsSuccess)
                {
                    dataGridView1.DataSource = result.Data;
                    dataGridView1.Columns[0].Width = 100;
                    dataGridView1.Columns[1].Width = 150;
                    dataGridView1.Columns[2].Width = 200;
                    dataGridView1.Columns[3].Width = 200;
                }
                else
                {
                    MessageBox.Show($"Error loading medicines: {result.ErrorMessage}", "Error", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading medicines: {ex.Message}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        int getIdFromRow()
        {

            int selectedID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);
            return selectedID;

        }
        void deleteRecordFromDataBase(int id)
        {
            var result = _medicineService.DeleteMedicine(id);
            if (result.IsSuccess)
            {
                MessageBox.Show("Medicine Deleted Successfully", "Success", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                showDataInTable();
            }
            else
            {
                MessageBox.Show($"Error deleting medicine: {result.ErrorMessage}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ucViewUser_Load(object sender, EventArgs e)
        {
            showDataInTable();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            showDataInTable();
        }

        private void txtBoxMedicineID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // If the search box is empty, show all medicines
                if (string.IsNullOrWhiteSpace(txtBoxSearch.Text))
                {
                    showDataInTable();
                    return;
                }
                
                var result = _medicineService.GetMedicinesByName(txtBoxSearch.Text);
                if (result.IsSuccess)
                {
                    dataGridView1.DataSource = result.Data;
                }
                else
                {
                    MessageBox.Show($"No medicines found matching '{txtBoxSearch.Text}'", "Search Result", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching medicines: {ex.Message}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0 ||
            dataGridView1.SelectedRows[0].Cells["MedicineName"].Value == null)
            {
                MessageBox.Show("Select a medicine to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int id = getIdFromRow();

            if (id != 0 && MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                deleteRecordFromDataBase(id);
            }
        }
    }
}
