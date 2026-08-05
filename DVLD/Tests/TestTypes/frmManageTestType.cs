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

namespace DVLD.Tests.TestTypes
{
    public partial class frmManageTestType : Form
    {
       private DataTable _dtTestType;

        public frmManageTestType()
        {
            InitializeComponent();
        }

        private void _showApplicationTypes()
        {
            _dtTestType = clsTestType.GetAllTestTypes();
            dgvTestType.DataSource = _dtTestType;
            dgvTestType.ReadOnly = true;

            int countRecord = _dtTestType.Rows.Count;
            if (countRecord > 0)
            {
                dgvTestType.Columns["TestTypeID"].HeaderText = "ID";
                dgvTestType.Columns["TestTypeID"].Width = 70;

                dgvTestType.Columns["TestTypeTitle"].HeaderText = "Title";
                dgvTestType.Columns["TestTypeTitle"].Width = 150;
                dgvTestType.Columns["TestTypeDescription"].HeaderText = "Description";
                dgvTestType.Columns["TestTypeDescription"].Width = 300;

                dgvTestType.Columns["TestTypeFees"].HeaderText = "Fees";
                dgvTestType.Columns["TestTypeFees"].Width = 70;
                lblRecords.Text = countRecord.ToString();
            }


        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageTestType_Load(object sender, EventArgs e)
        {
            _showApplicationTypes();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateTestType frm = new frmUpdateTestType((int)dgvTestType.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _showApplicationTypes();
        }
    }
}
