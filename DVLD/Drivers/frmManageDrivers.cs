using DVLD.Licenses;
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

namespace DVLD.Drivers
{
    public partial class frmManageDrivers : Form
    {
        private DataTable _dtDrivers;
        private DataView _dvDrivers;
        public frmManageDrivers()
        {
            InitializeComponent();
        }


        private void _LoadDriversList()
        {
            _dtDrivers = clsDriver.GetAllDrivers();

            dgvDriversList.DataSource = _dtDrivers;
            dgvDriversList.ReadOnly = true;

            int recordCount = _dtDrivers.Rows.Count;

            if (recordCount > 0)
            {
                dgvDriversList.Columns["DriverID"].HeaderText = "Driver ID";
                dgvDriversList.Columns["PersonID"].HeaderText = "Person ID";
                dgvDriversList.Columns["NationalNo"].HeaderText = "National No.";
                dgvDriversList.Columns["FullName"].HeaderText = "Full Name";
                dgvDriversList.Columns["CreatedDate"].HeaderText = "Created Date";

                dgvDriversList.Columns["NumberOfActiveLicenses"].HeaderText = "No.Active Licenses ";

                dgvDriversList.Columns["DriverID"].Width = 70;
                dgvDriversList.Columns["PersonID"].Width = 70;
                dgvDriversList.Columns["NationalNo"].Width = 100;
                dgvDriversList.Columns["CreatedDate"].Width = 140;
                dgvDriversList.Columns["NumberOfActiveLicenses"].Width = 110;
                dgvDriversList.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // take all remaining space 
            }

            lblrecordsCount.Text = recordCount.ToString();


        }
        private void frmManageDrivers_Load(object sender, EventArgs e)
        {
           
            _LoadDriversList();
            cbFilterBy.SelectedIndex = 0;
            txtbFilter.Visible = false;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtbFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "Driver ID") // do not allow to enter chars if the filter is id
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;

            }
        }

        private void txtbFilter_TextChanged(object sender, EventArgs e)
        {

            _dvDrivers = _dtDrivers.DefaultView;



            switch (cbFilterBy.Text)
            {
                case "None":
                    {
                        _dvDrivers.RowFilter = "";
                        break;
                    }
                case "Person ID":
                    {
                        if (txtbFilter.Text == "")
                            _dvDrivers.RowFilter = "";
                        else
                            _dvDrivers.RowFilter = $"Convert(PersonID, 'System.String') LIKE '{txtbFilter.Text}%'";
                        break;
                    }
                case "Driver ID":
                    {
                        if (txtbFilter.Text == "")
                            _dvDrivers.RowFilter = "";
                        else
                            _dvDrivers.RowFilter = $"Convert(DriverID, 'System.String') LIKE '{txtbFilter.Text}%'";
                        break;
                    }
                case "National No":
                    {
                        _dvDrivers.RowFilter = $"NationalNo LIKE '{txtbFilter.Text}%'";

                        break;
                    }
                case "Full Name":
                    {
                        _dvDrivers.RowFilter = $"FullName LIKE '{txtbFilter.Text}%'";
                        break;
                    }
                    dgvDriversList.DataSource = _dvDrivers;

                    lblrecordsCount.Text = _dvDrivers.Count.ToString();


            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtbFilter.Clear();
            txtbFilter.Visible = (cbFilterBy.Text != "None");
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo frm = new frmShowPersonInfo((int)dgvDriversList.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            _LoadDriversList();

        }

        private void personLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory((int)dgvDriversList.CurrentRow.Cells[1].Value);
                frm.ShowDialog();
            _LoadDriversList();
        }
    }
}
