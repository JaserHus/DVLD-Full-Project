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
using static DVLD.AddEditPersonInfo;

namespace DVLD.People
{
    public partial class ctrlShowPersonInfo : UserControl
    {
        private clsPerson _person;
        private int _PersonID = -1;

        public int PersonID
        {
            get { return _PersonID; }
           
        }

        public clsPerson SelectedPersonInfo
        {
            get { return _person; }
        }

        public ctrlShowPersonInfo()
        {
            InitializeComponent();
        }

      public void LoadPersonData(int PersonID)
        {
            _person =clsPerson.FindPerson(PersonID);

            if (_person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person With Person ID [" +PersonID.ToString(), "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();

        }

        private void _LoadPersonImage()
        {
            if (!string.IsNullOrEmpty(_person.ImagePath) && File.Exists(_person.ImagePath))
            {
                picPersonImage.ImageLocation = _person.ImagePath;

            }
            else
            {

                if (_person.Gender == 1)
                {
                    picPersonImage.Image = Properties.Resources.Male_512;

                }
                else
                {
                    picPersonImage.Image = Properties.Resources.Female_512;

                }
            }
        }

        public void ResetPersonInfo()
        {
            lblEditPersonInfo.Enabled = false;
            _PersonID = -1;
            lblPersonID.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblFullName.Text = "[????]";
            lblGender.Text = "[????]";
            lblEmail.Text = "[????]";
            lblPhone.Text = "[????]";
            lblDateOfBirth.Text = "[????]";
            lblCountry.Text = "[????]";
            lblAddress.Text = "[????]";
            picPersonImage.Image = Resources.Male_512;

        }

        public void LoadPersonData(string NationalNo)
        {
            _person = clsPerson.FindPerson(NationalNo);
            if (_person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with National No. = " + NationalNo.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }

        private void _FillPersonInfo()
        {
            lblEditPersonInfo.Enabled = true;
            _PersonID = _person.PersonID;
            lblPersonID.Text = _person.PersonID.ToString();
            lblNationalNo.Text = _person.NationalNo;
            lblFullName.Text = $"{_person.FirstName} {_person.SecondName} {_person.ThirdName} {_person.LastName}";
            lblDateOfBirth.Text = _person.DateOfBirth.ToShortDateString();
            lblAddress.Text = _person.Address;
            lblEmail.Text = _person.Email;
            lblPhone.Text = _person.Phone;


            if (_person.Gender == 1)
            {
                lblGender.Text = "Male";
               
            }
            else
            {
                lblGender.Text = "Female";

            }

            clsCountry country = clsCountry.Find(_person.NationalityCountryID);
            lblCountry.Text = country.CountryName;
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void ctrlShowPersonInfo_Load(object sender, EventArgs e)
        {
          
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void lblNAtinalNo_Click(object sender, EventArgs e)
        {

        }

        private void Country_Click(object sender, EventArgs e)
        {

        }

        private void lblGendar_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void phone_Click(object sender, EventArgs e)
        {

        }

        private void lblEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddEditPersonInfo frm = new AddEditPersonInfo(_person.PersonID);
          
            frm.ShowDialog();
            LoadPersonData(_person.PersonID);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
