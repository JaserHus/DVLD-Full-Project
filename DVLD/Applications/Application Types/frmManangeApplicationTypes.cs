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

namespace DVLD.Applications.Application_Types
{
    public partial class frmManangeApplicationTypes : Form
    {
        private DataTable _dtApplicationType;
        public frmManangeApplicationTypes()
        {
            InitializeComponent();
        }

        private void _showApplicationTypes()
        {
            _dtApplicationType = clsApplicationTypes.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtApplicationType;
            dgvApplicationTypes.ReadOnly = true; 

            int countRecord = _dtApplicationType.Rows.Count;
            if (countRecord > 0)
            {
                dgvApplicationTypes.Columns["ApplicationTypeID"].HeaderText = "ID";
                dgvApplicationTypes.Columns["ApplicationTypeID"].Width = 110;

                dgvApplicationTypes.Columns["ApplicationTypeTitle"].HeaderText = "Title";
                dgvApplicationTypes.Columns["ApplicationTypeTitle"].Width = 400;

                dgvApplicationTypes.Columns["ApplicationFees"].HeaderText = "Fees";
                dgvApplicationTypes.Columns["ApplicationFees"].Width = 100;
                lblRecords.Text = countRecord.ToString();
            } 





        }
        private void frmManangeApplicationTypes_Load(object sender, EventArgs e)
        {
            _showApplicationTypes();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateApplicationType frm = new frmUpdateApplicationType((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _showApplicationTypes();

        }

        private void lblManageApplicationTypesTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
