using DVLD.People;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DVLD.Users
{
    public partial class frmAddUpdateUser : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;


        private int _UserID = -1;
        clsUsers _User;

        public frmAddUpdateUser()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            _Mode = enMode.Update;
            ctrlPersonCardWithFilter1.FilterEnabled = false;
        }


        private void ResetUserInfo()
        {

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New User";
                _User = new clsUsers();

            }
            else
            {
                lblTitle.Text = "Update User";
            }

            txbUserName.Text = "";
            txtbPassword.Text = "";
            txtbConfirmPass.Text = "";
            checkIsActive.Checked = true;
        }




        private void _LoadUserInfo()
        {
           
            _User = clsUsers.FindUser(_UserID);
            if (_User == null)
            {
                MessageBox.Show("No User With User ID " + _UserID, " User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }


            lblUserID.Text = _User.UserID.ToString();
            txbUserName.Text = _User.UserName;
            txtbPassword.Text = _User.Password;
            txtbConfirmPass.Text = _User.Password;

            if (_User.IsActive == true)
            {
                checkIsActive.Checked = true;
            }
            else
                checkIsActive.Checked = false;
            // when choose user to update his information, this will fill the Person card 
            ctrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);

        }



        private bool _ValidateUserName()
        {
            bool isValid = true;

            if (string.IsNullOrEmpty(txbUserName.Text.Trim()))
            {
                isValid = false;
                errorProvider1.SetError(txbUserName, "UserName is Required");
                txbUserName.Focus();
            }
            else if (txbUserName.Text.Length < 4)
            {
                errorProvider1.SetError(txbUserName, "Username must be at least 4 characters.");
                isValid = false;
            }
            else
                errorProvider1.SetError(txbUserName, "");


            //in case New user, check first if it is valid then, check if the userName already exist.
            if (isValid)
            {
                if ( _Mode == enMode.AddNew)
                {
                    if (clsUsers.IsUserExistByUserName(txbUserName.Text.Trim()))
                    {
                        isValid = false;
                        errorProvider1.SetError(txbUserName, "UserName is Not vailiable, Choose another one");
                    }
                }
                else
                {
                    if (clsUsers.IsUserExistByUserName(txbUserName.Text.Trim(), _User.UserID))
                    {
                        isValid = false;
                        errorProvider1.SetError(txbUserName, "UserName is Not availiable, Choose another one");
                    }

                }
            }
                return isValid;
        }

        private bool _ValidatePassword()
        {
            bool isValid = true;

            string Password = txtbPassword.Text;
            string ConfirmPassword = txtbConfirmPass.Text;

           
            if (string.IsNullOrWhiteSpace(Password))
            {
                errorProvider1.SetError(txtbPassword, "Password is required.");
                txtbPassword.Focus();
                isValid = false;
            }
            else if (Password.Length < 4) // should not be less than 4 chars
            {
                errorProvider1.SetError(txtbPassword, "Password must be at least 4 characters.");
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtbPassword, "");
            }

            // Confirm Password
            if (string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                errorProvider1.SetError(txtbConfirmPass, "Please confirm the password.");
                isValid = false;
            }
            else if (Password != ConfirmPassword)
            {
                errorProvider1.SetError(txtbConfirmPass,  "Passwords do not match.");
                txtbConfirmPass.Focus();
                isValid = false;
            }
            else
            {
                errorProvider1.SetError(txtbConfirmPass, "");
            }
            return isValid;
        }

        private bool _ValidateUserInput()
        {
            bool UserNameValid = _ValidateUserName();
            bool PasswordValid = _ValidatePassword();

            return UserNameValid && PasswordValid;
         
         
        }
        private void btnClose_Click(object sender, EventArgs e)
        {



            this.Close();

        }

        private void ctrlPersonCardWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please select a person first.");
                return;
            }
            if(_Mode == enMode.AddNew && clsUsers.IsUserExistByPersonID(ctrlPersonCardWithFilter1.PersonID))
            {
                MessageBox.Show("The selected person already has a user account.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            tabControl1.SelectedTab = tbLoginInfo;
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!_ValidateUserInput())
            {
                MessageBox.Show("Please correct the highlighted errors.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tabControl1.SelectedTab = tbLoginInfo;

                return;
            }


            _User.UserName = txbUserName.Text.Trim();
            _User.PersonID = ctrlPersonCardWithFilter1.PersonID;
            _User.Password = txtbPassword.Text.Trim();

            _User.IsActive = checkIsActive.Checked;

            if (_User.Save())
            {
                lblUserID.Text = _User.UserID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update User";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            ResetUserInfo();

            if (_Mode == enMode.Update)
                _LoadUserInfo();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txbUserName_Validating(object sender, CancelEventArgs e)
        {
            
        }

        private void txbUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbPassword_TextChanged(object sender, EventArgs e)
        {
            txtbPassword.UseSystemPasswordChar = true;
        }

        private void txtbConfirmPass_TextChanged(object sender, EventArgs e)
        {
            txtbConfirmPass.UseSystemPasswordChar = true;
        }

        private void ctrlPersonCardWithFilter1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
