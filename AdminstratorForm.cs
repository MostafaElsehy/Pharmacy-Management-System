using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pharmacy_Management_Sysytem.BusinessLogic;
using Pharmacy_Management_Sysytem.Common;
using Pharmacy_Management_Sysytem.Models;
using Pharmacy_Management_Sysytem.Services;

namespace Pharmacy_Management_Sysytem
{
    public partial class adminstratorForm : Form
    {
        private readonly IUserService _userService;
        char currentClickedButton;
        public adminstratorForm()
        {
            InitializeComponent();
            _userService = Program.Services.UserService;
            LoadUsers();
        }
        public adminstratorForm(String userName)
        {
            InitializeComponent();
            _userService = Program.Services.UserService;
            LoadUsers();
            lblUserName.Text = userName;
        }

        private void LoadUsers()
        {
            try
            {
                var result = _userService.GetAllUsers();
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
                    MessageBox.Show($"Error loading users: {result.ErrorMessage}", "Error", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void deleteRecordFromDataBase(int id)
        {
            var result = _userService.DeleteUser(id);
            if (result.IsSuccess)
            {
                MessageBox.Show("User Deleted Successfully", "Success", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
            {
                MessageBox.Show($"Error deleting user: {result.ErrorMessage}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        int getNumsOfUsers(string role)
        {
            return _userService.GetUserCountByRole(role);
        }
        String getUserName()
        {
            return lblUserName.Text;
        }
        String getUserRole(String userName)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Skip the new row at the bottom
                if (row.IsNewRow) continue;

                if (row.Cells[2].Value.ToString() == userName)
                {
                    return row.Cells[1].Value.ToString();
                }
            }
            return "";
        }
        String getPassword(String userName)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Skip the new row at the bottom
                if (row.IsNewRow) continue;

                if (row.Cells[2].Value.ToString() == userName)
                {
                    return row.Cells[3].Value.ToString();
                }
            }
            return "";
        }
        int getIdFromRow()
        {

            int selectedID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            return selectedID;

        }
        int getUserId(String userName)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Skip the new row at the bottom
                if (row.IsNewRow) continue;

                   if (row.Cells[2].Value.ToString() == userName)
                {
                    return Convert.ToInt32(row.Cells[0].Value);
                }
            }
            return 0;
        }
        void showDataInTable()
        {
            LoadUsers();
        }
        void changeBtnColor(Button button)
        {
            btnDashboard.BackColor = Color.Black;
            btnDashboard.ForeColor = Color.White;
            btnAddUser.BackColor = Color.Black;
            btnAddUser.ForeColor = Color.White;
            btnViewUser.BackColor = Color.Black;
            btnViewUser.ForeColor = Color.White;
            btnProfile.BackColor = Color.Black;
            btnProfile.ForeColor = Color.White;
            btnLogOut.BackColor = Color.Black;
            btnLogOut.ForeColor = Color.White;
            button.BackColor = Color.White;
            button.ForeColor = Color.Black;
        }
        void showConstrols(Button button)
        {
            groupBoxSignUp.Visible = true;
            lblAddUser.Visible = false;
            lblDashBoard.Visible = false;
            lblUserName2.Visible = false;
            lblUserRole.Visible = false;
            lblPassword.Visible = false;
            lblRepeatPassword.Visible = false;
            txtBoxUserNameAdd.Visible = false;
            txtBoxPasswordAdd.Visible = false;
            txtBoxPasswordRepeatAdd.Visible = false;
            comboBox1.Visible = false;
            lblViewUser.Visible = false;
            dataGridView1.Visible = false;
            btnDelete.Visible = false;
            btnAdd.Visible = false;
            btnRefresh.Visible = false;
            panelAdminUser.Visible = false;
            panelPharmacist.Visible = false;
            lblYourProfile.Visible = false;
            lblUpdateRole.Visible = false;
            comboBoxUpdate.Visible = false;
            lblUpdateUserName.Visible = false;
            lblUpdatePassword.Visible = false;
            txtBoxUpdateUserName.Visible = false;
            txtBoxUpdatePassword.Visible = false;
            btnUpdate.Visible = false;
            if (button.Tag?.ToString() == "addUser")
            {
                lblAddUser.Visible = true;
                txtBoxUserNameAdd.Visible = true;
                txtBoxPasswordAdd.Visible = true;
                txtBoxPasswordRepeatAdd.Visible = true;
                comboBox1.Visible = true;
                btnAdd.Visible = true;
                lblUserName2.Visible = true;
                lblUserRole.Visible = true;
                lblPassword.Visible = true;
                lblRepeatPassword.Visible = true;
                return;
            }
            if (button.Tag?.ToString() == "viewUser")
            {
                lblViewUser.Visible = true;
                dataGridView1.Visible = true;
                btnDelete.Visible = true;
                btnRefresh.Visible = true;
                return;
            }
            if (button.Tag?.ToString() == "dashboard")
            {
                panelAdminUser.Visible = true;
                panelPharmacist.Visible = true;
                lblDashBoard.Visible = true;
                return;
            }
            if (button.Tag?.ToString() == "profile")
            {
                lblYourProfile.Visible = true;
                lblUpdateRole.Visible = true;
                comboBoxUpdate.Visible = true;
                lblUpdateUserName.Visible = true;
                lblUpdatePassword.Visible = true;
                txtBoxUpdateUserName.Visible = true;
                lblUpdatePassword.Visible = true;
                txtBoxUpdatePassword.Visible = true;
                btnUpdate.Visible = true;
                return;
            }
        }
       
        
        void clickLastClickedButton()
        {
            switch (currentClickedButton)
            {

                case 'D':
                    btnDashboard.PerformClick(); break;
                case 'A':
                    btnAddUser.PerformClick(); break;
                case 'V':
                    btnViewUser.PerformClick(); break;
                case 'P':
                    btnProfile.PerformClick(); break;
            }
        }
        void changeBtnUpdataState()
        {
            if (txtBoxUpdateUserName.Text != lblUserName.Text || txtBoxUpdatePassword.Text != getPassword(lblUserName.Text) || comboBoxUpdate.Text != getUserRole(lblUserName.Text))
            {
                btnUpdate.Enabled = true;
            }
            else
            {
                btnUpdate.Enabled = false;
            }
        }
        private void adminstratorForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            MessageBox.Show("baasa");
            Application.Exit();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            currentClickedButton = 'D';
            changeBtnColor((Button)sender);
            showConstrols((Button)sender);
            lblAdmin.Text = getNumsOfUsers("Administrator").ToString();
            lblPharma.Text = getNumsOfUsers("Pharmacist").ToString();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            currentClickedButton = 'A';
            changeBtnColor((Button)sender);
            showConstrols((Button)sender);
        }

        private void btnViewUser_Click(object sender, EventArgs e)
        {
            currentClickedButton = 'V';
            changeBtnColor((Button)sender);
            showConstrols((Button)sender);

        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            currentClickedButton = 'P';
            changeBtnColor((Button)sender);
            showConstrols((Button)sender);
            String userName = getUserName();
            txtBoxUpdateUserName.Text = userName;
            comboBoxUpdate.Text = getUserRole(userName);
            txtBoxUpdatePassword.Text = getPassword(userName);

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            changeBtnColor((Button)sender);
            if (MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                signInForm signInForm = new signInForm();
                signInForm.Show();
                this.Hide();
                return;
            }
            btnLogOut.BackColor = Color.Black;
            btnLogOut.ForeColor = Color.White;
            clickLastClickedButton();
        }

        private void adminstratorForm_Load(object sender, EventArgs e)
        {
            groupBoxSignUp.Visible = false;
            btnDashboard.PerformClick();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "" || txtBoxUserNameAdd.Text == "" || txtBoxPasswordRepeatAdd.Text == "")
            {
                MessageBox.Show("Enter Correct Information", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtBoxPasswordAdd.Text != txtBoxPasswordRepeatAdd.Text)
            {
                MessageBox.Show("Passwords Do Not Match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            String role = comboBox1.Text;
            String userName = txtBoxUserNameAdd.Text;
            String pass = txtBoxPasswordAdd.Text;
            
            var user = new User(role, userName, pass);
            var result = _userService.CreateUser(user);
            
            if (result.IsSuccess)
            {
                MessageBox.Show("User Added Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
            {
                MessageBox.Show(result.ErrorMessage ?? "User name already existed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            showDataInTable();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0 ||
            dataGridView1.SelectedRows[0].Cells["userName"].Value == null)
            {
                MessageBox.Show("Select a user to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedUserName = dataGridView1.SelectedRows[0].Cells["userName"].Value.ToString();

            if (selectedUserName == lblUserName.Text)
            {
                MessageBox.Show("You cannot delete yourself.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int id = getIdFromRow();

            if (id != 0 && MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                deleteRecordFromDataBase(id);
            }

        }

        private void txtBoxUpdateUserName_TextChanged(object sender, EventArgs e)
        {
            changeBtnUpdataState();
        }

        private void txtBoxUpdatePassword_TextChanged(object sender, EventArgs e)
        {
            changeBtnUpdataState();
        }

        private void comboBoxUpdate_SelectedIndexChanged(object sender, EventArgs e)
        {
            changeBtnUpdataState();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            String userName = txtBoxUpdateUserName.Text;
            String role = comboBoxUpdate.Text;
            String pass = txtBoxUpdatePassword.Text;
            int id = getUserId(lblUserName.Text);
            
            var user = new User(role, userName, pass) { Id = id };
            var result = _userService.UpdateUser(user);
            
            if (result.IsSuccess)
            {
                MessageBox.Show("User Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblUserName.Text = userName;
                btnUpdate.Enabled = false;
                LoadUsers();
            }
            else
            {
                MessageBox.Show($"Error updating user: {result.ErrorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
