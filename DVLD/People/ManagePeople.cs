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

namespace DVLD.People
{
    public partial class ManagePeople : Form
    {
        private DataTable _dtPeople;
        public ManagePeople()
        {
            InitializeComponent();
        }


        private void _RefreshContactsList()
        {
          

            
            _dtPeople = clsPerson.GetAllPeople();

            dgvPeople.DataSource = _dtPeople;
            

            dgvPeople.Columns["PersonID"].HeaderText = "Person ID";
            dgvPeople.Columns["NationalNo"].HeaderText = "National No";
            dgvPeople.Columns["FirstName"].HeaderText = "First Name ";
            dgvPeople.Columns["SecondName"].HeaderText = "Second Name ";
            dgvPeople.Columns["ThirdName"].HeaderText = "Third Name";
            dgvPeople.Columns["LastName"].HeaderText = "Last Name";
            dgvPeople.Columns["DateOfBirth"].HeaderText = "Date of Birth";
            dgvPeople.Columns["CountryName"].HeaderText = "Nationality";

            dgvPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPeople.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPeople.ReadOnly = true;
            dgvPeople.AllowUserToAddRows = false;
            dgvPeople.AllowUserToDeleteRows = false;
            dgvPeople.RowHeadersVisible = false;

            lblRecordsCount.Text =_dtPeople.Rows.Count.ToString();

        }

       
        private void ManagePeople_Load(object sender, EventArgs e)
        {
            cbFindyBy.SelectedIndex = 0;
            _RefreshContactsList();
        }


        private void DesplaySearchResult()
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            AddEditPersonInfo frm = new AddEditPersonInfo();

            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditPersonInfo frm = new AddEditPersonInfo();

            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete Person [" + dgvPeople.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)

            {

                //Perform Delele and refresh
                if (clsPerson.DeletePerson((int)dgvPeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Successfully.");
                    _RefreshContactsList();
                }

                else
                    MessageBox.Show("Person is not deleted.");

            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditPersonInfo frm = new AddEditPersonInfo((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshContactsList();
        }

        private void dgvPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtbSearch_TextChanged(object sender, EventArgs e)
        {
            DataView dvPeople = _dtPeople.DefaultView;

            switch(cbFindyBy.Text)
            {
                case "None":
                    {
                        dvPeople.RowFilter = "";
                        break;
                    }
                case "Person ID":
                    {
                        if (txtbSearch.Text == "")
                            dvPeople.RowFilter = "";
                        else
                            dvPeople.RowFilter = $"PersonID = {txtbSearch.Text}";
                        break;
                    }
                case "National No":
                    {
                        dvPeople.RowFilter = $"NationalNo = {txtbSearch.Text}";
                     
                        break;
                    }
                case "First Name":
                    {
                        dvPeople.RowFilter = $"FirstName LIKE '{ txtbSearch.Text }%'";
                        break;
                    }
                case "Second Name":
                    {
                        dvPeople.RowFilter = $"SecondName LIKE '{ txtbSearch.Text }%'";
                        break;
                    }
                case "Thrid Name":
                    {
                        dvPeople.RowFilter = $"Third LIKE '{ txtbSearch.Text }%'";
                        break;
                    }
                case "Last Name":
                    {
                        dvPeople.RowFilter = $"LastName LIKE '{ txtbSearch.Text }%'";
                        break;
                    }

                case "Nationality":
                    {
                        dvPeople.RowFilter =$"Nationality LIKE '{ txtbSearch.Text }%'";
                        break;
                    }
                case "Phone":
                    dvPeople.RowFilter = $"Phone LIKE '{txtbSearch.Text}%'";
                    break;

                case "Email":
                    dvPeople.RowFilter = $"Email LIKE '{txtbSearch.Text}%'";
                    break;

            }
            dgvPeople.DataSource = dvPeople;
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo((int)dgvPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshContactsList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtbSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFindyBy.Text == "Person ID" ) // do not allow to enter chars if the filter is id
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;

            }
        }
    }
}
