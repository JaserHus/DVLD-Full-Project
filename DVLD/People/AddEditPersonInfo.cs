using DVLD.Global_Classes;
using DVLD.Properties;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DVLD
{
    public partial class AddEditPersonInfo : Form
    {
        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, int PersonID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Female = 0, Male = 1 };
        private enMode _Mode;
        private int _PersonID = -1;
        clsPerson _Person;


        public AddEditPersonInfo()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public AddEditPersonInfo(int PersonID)
        {
            InitializeComponent();
          
            _Mode = enMode.Update;
            _PersonID = PersonID; 
        }


        private void _ResetDefualtValues()
        {
            //this will initialize the reset the defaule values
            _FillCountriesInComoboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Person"; 
                _Person = new clsPerson();
            }
            else
            {
                lblTitle.Text = "Update Person";
            }

            //set default image for the person.
            if (rdbtnMale.Checked)
                PicPersonImage.Image = Resources.Male_512;
            else
                PicPersonImage.Image = Resources.Female_512;

            
            lblRemoveImage.Visible = (PicPersonImage.ImageLocation != null);

            //we set the max date to 18 years from today, and set the default value the same.
           

            //should not allow adding age more than 100 years, because more than 100  is daying 
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);

            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;

            //this will set default country to Sadui Arabia
            cbCountry.SelectedIndex = cbCountry.FindString("Saudi Arabia");

            txtbFirstName.Text = "";
            txtbSecondName.Text = "";
            txtbThirdName.Text = "";
            txtbLastName.Text = "";
            txtbNationalNo.Text = "";
            rdbtnMale.Checked = true;
            txtbPhoneNumber.Text = "";
            txtbEmail.Text = "";
            txtbAddress.Text = "";


        }

        private void _FillCountriesInComoboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }
        }


      
         private void _LoadData()
         {

            _Person = clsPerson.FindPerson(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("No Person with ID = " + _PersonID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            //the following code will not be executed if the person was not found
            lblPersonID.Text = _PersonID.ToString();
            txtbFirstName.Text = _Person.FirstName;
            txtbSecondName.Text = _Person.SecondName;
            txtbThirdName.Text = _Person.ThirdName;
            txtbLastName.Text = _Person.LastName;
            txtbNationalNo.Text = _Person.NationalNo;
            dtpDateOfBirth.Value = _Person.DateOfBirth;

            if (_Person.Gender == 1)
                rdbtnMale.Checked = true;
            else
                rdbtnFemale.Checked = true;

            txtbAddress.Text = _Person.Address;
            txtbPhoneNumber.Text = _Person.Phone;
            txtbEmail.Text = _Person.Email;
            cbCountry.Text = clsCountry.Find(_Person.NationalityCountryID).CountryName;


            //load person image incase it was set.
            if (_Person.ImagePath != "")
            {
                PicPersonImage.ImageLocation = _Person.ImagePath;

            }

            
            lblRemoveImage.Visible = (_Person.ImagePath != "");

        }
        


        private void AddEditPersonInfo_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }




        private bool _HandlePersonImage()
        {

           

            //_Person.ImagePath contains the old Image, we check if it changed then we copy the new image
            if (_Person.ImagePath != PicPersonImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (PicPersonImage.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = PicPersonImage.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        PicPersonImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }


        
        private void label1_Click(object sender, EventArgs e)
        {

        }

       

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
          
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if (!_HandlePersonImage())
                return;

            int NationalityCountryID = clsCountry.Find(cbCountry.Text).ID;

            _Person.FirstName = txtbFirstName.Text.Trim();
            _Person.SecondName = txtbSecondName.Text.Trim();
            _Person.ThirdName = txtbThirdName.Text.Trim();
            _Person.LastName = txtbLastName.Text.Trim();
            _Person.NationalNo = txtbNationalNo.Text.Trim();
            _Person.Email = txtbEmail.Text.Trim();
            _Person.Phone = txtbPhoneNumber.Text.Trim();
            _Person.Address = txtbAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;

            if (rdbtnMale.Checked)
                _Person.Gender = (short)enGendor.Male;
            else
                _Person.Gender = (short)enGendor.Female;

            _Person.NationalityCountryID = NationalityCountryID;

            if (PicPersonImage.ImageLocation != null)
                _Person.ImagePath = PicPersonImage.ImageLocation;
            else
                _Person.ImagePath = "";

            if (_Person.Save())
            {
                lblPersonID.Text = _Person.PersonID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update Person";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void lblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                PicPersonImage.Load(selectedFilePath);
                PicPersonImage.Visible = true;
              
            }
        }

        private void lblRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PicPersonImage.ImageLocation = null;



            if (rdbtnMale.Checked)
                PicPersonImage.Image = Resources.Male_512;
            else
                PicPersonImage.Image = Resources.Female_512;

            lblRemoveImage.Visible = false;
        }

        private void rdbtnFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (PicPersonImage.ImageLocation == null)
                PicPersonImage.Image = Resources.Female_512;
        }

        private void rdbtnMale_CheckedChanged(object sender, EventArgs e)
        {
            if (PicPersonImage.ImageLocation == null)
                PicPersonImage.Image = Resources.Male_512;
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {

            // First: set AutoValidate property of your Form to EnableAllowFocusChange in designer 
            TextBox Temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }

        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            //no need to validate the email incase it's empty.
            if (txtbEmail.Text.Trim() == "")
                return;

            //validate email format
            if (!clsValidatoin.ValidateEmail(txtbEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbEmail, "Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(txtbEmail, null);
            }
            ;

        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtbNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbNationalNo, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtbNationalNo, null);
            }

            //Make sure the national number is not used by another person
            if (txtbNationalNo.Text.Trim() != _Person.NationalNo && clsPerson.ISPersonExist(txtbNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbNationalNo, "National Number is used for another person!");

            }
            else
            {
                errorProvider1.SetError(txtbNationalNo, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           Close();
        }

        private void txtbPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
         
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar) &&
                e.KeyChar != '+')
            {
                e.Handled = true;
            }

            // Allow only one '+' and only at the beginning
            if (e.KeyChar == '+' &&
                (txtbPhoneNumber.SelectionStart != 0 || txtbPhoneNumber.Text.Contains("+")))
            {
                e.Handled = true;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
    
}
