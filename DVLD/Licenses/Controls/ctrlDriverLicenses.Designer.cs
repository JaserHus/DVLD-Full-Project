namespace DVLD.Licenses.Controls
{
    partial class ctrlDriverLicenses
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tbLocalLicenseHistory = new System.Windows.Forms.TabPage();
            this.lblrecordsCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvLocalLicensesList = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showLicenseInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tbInternationalLicenseHistory = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.gbDriverLicenseHistory = new System.Windows.Forms.GroupBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.dgvInternationalList = new System.Windows.Forms.DataGridView();
            this.lblinternationalRecords = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tbLocalLicenseHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicensesList)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.tbInternationalLicenseHistory.SuspendLayout();
            this.gbDriverLicenseHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalList)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tbLocalLicenseHistory);
            this.tabControl1.Controls.Add(this.tbInternationalLicenseHistory);
            this.tabControl1.Location = new System.Drawing.Point(6, 23);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1048, 266);
            this.tabControl1.TabIndex = 100;
            // 
            // tbLocalLicenseHistory
            // 
            this.tbLocalLicenseHistory.BackColor = System.Drawing.Color.White;
            this.tbLocalLicenseHistory.Controls.Add(this.lblrecordsCount);
            this.tbLocalLicenseHistory.Controls.Add(this.label2);
            this.tbLocalLicenseHistory.Controls.Add(this.label1);
            this.tbLocalLicenseHistory.Controls.Add(this.dgvLocalLicensesList);
            this.tbLocalLicenseHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLocalLicenseHistory.Location = new System.Drawing.Point(4, 27);
            this.tbLocalLicenseHistory.Name = "tbLocalLicenseHistory";
            this.tbLocalLicenseHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tbLocalLicenseHistory.Size = new System.Drawing.Size(1040, 235);
            this.tbLocalLicenseHistory.TabIndex = 0;
            this.tbLocalLicenseHistory.Text = "Local License History";
            // 
            // lblrecordsCount
            // 
            this.lblrecordsCount.AutoSize = true;
            this.lblrecordsCount.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblrecordsCount.ForeColor = System.Drawing.Color.Black;
            this.lblrecordsCount.Location = new System.Drawing.Point(95, 204);
            this.lblrecordsCount.Name = "lblrecordsCount";
            this.lblrecordsCount.Size = new System.Drawing.Size(32, 23);
            this.lblrecordsCount.TabIndex = 98;
            this.lblrecordsCount.Text = "[0]";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(6, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(259, 23);
            this.label2.TabIndex = 99;
            this.label2.Text = "Local Driving Licenses History: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(6, 204);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 23);
            this.label1.TabIndex = 97;
            this.label1.Text = "Records: ";
            // 
            // dgvLocalLicensesList
            // 
            this.dgvLocalLicensesList.AllowUserToAddRows = false;
            this.dgvLocalLicensesList.AllowUserToDeleteRows = false;
            this.dgvLocalLicensesList.AllowUserToOrderColumns = true;
            this.dgvLocalLicensesList.BackgroundColor = System.Drawing.Color.White;
            this.dgvLocalLicensesList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocalLicensesList.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvLocalLicensesList.Location = new System.Drawing.Point(10, 28);
            this.dgvLocalLicensesList.Margin = new System.Windows.Forms.Padding(4);
            this.dgvLocalLicensesList.Name = "dgvLocalLicensesList";
            this.dgvLocalLicensesList.ReadOnly = true;
            this.dgvLocalLicensesList.RowHeadersWidth = 51;
            this.dgvLocalLicensesList.RowTemplate.Height = 24;
            this.dgvLocalLicensesList.Size = new System.Drawing.Size(1025, 172);
            this.dgvLocalLicensesList.TabIndex = 96;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showLicenseInfoToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(217, 42);
            // 
            // showLicenseInfoToolStripMenuItem
            // 
            this.showLicenseInfoToolStripMenuItem.Image = global::DVLD.Properties.Resources.License_View_32;
            this.showLicenseInfoToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.showLicenseInfoToolStripMenuItem.Name = "showLicenseInfoToolStripMenuItem";
            this.showLicenseInfoToolStripMenuItem.Size = new System.Drawing.Size(216, 38);
            this.showLicenseInfoToolStripMenuItem.Text = "Show License Info ";
            this.showLicenseInfoToolStripMenuItem.Click += new System.EventHandler(this.showLicenseInfoToolStripMenuItem_Click);
            // 
            // tbInternationalLicenseHistory
            // 
            this.tbInternationalLicenseHistory.BackColor = System.Drawing.Color.White;
            this.tbInternationalLicenseHistory.Controls.Add(this.lblinternationalRecords);
            this.tbInternationalLicenseHistory.Controls.Add(this.label5);
            this.tbInternationalLicenseHistory.Controls.Add(this.dgvInternationalList);
            this.tbInternationalLicenseHistory.Controls.Add(this.label3);
            this.tbInternationalLicenseHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbInternationalLicenseHistory.Location = new System.Drawing.Point(4, 27);
            this.tbInternationalLicenseHistory.Name = "tbInternationalLicenseHistory";
            this.tbInternationalLicenseHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tbInternationalLicenseHistory.Size = new System.Drawing.Size(1040, 235);
            this.tbInternationalLicenseHistory.TabIndex = 1;
            this.tbInternationalLicenseHistory.Text = "International License History";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(6, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(251, 23);
            this.label3.TabIndex = 102;
            this.label3.Text = "International Licenses History:";
            // 
            // gbDriverLicenseHistory
            // 
            this.gbDriverLicenseHistory.Controls.Add(this.tabControl1);
            this.gbDriverLicenseHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDriverLicenseHistory.Location = new System.Drawing.Point(3, 18);
            this.gbDriverLicenseHistory.Name = "gbDriverLicenseHistory";
            this.gbDriverLicenseHistory.Size = new System.Drawing.Size(1056, 298);
            this.gbDriverLicenseHistory.TabIndex = 101;
            this.gbDriverLicenseHistory.TabStop = false;
            this.gbDriverLicenseHistory.Text = "Driver Licenses ";
            // 
            // dgvInternationalList
            // 
            this.dgvInternationalList.AllowUserToAddRows = false;
            this.dgvInternationalList.AllowUserToDeleteRows = false;
            this.dgvInternationalList.AllowUserToOrderColumns = true;
            this.dgvInternationalList.BackgroundColor = System.Drawing.Color.White;
            this.dgvInternationalList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInternationalList.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvInternationalList.Location = new System.Drawing.Point(8, 31);
            this.dgvInternationalList.Margin = new System.Windows.Forms.Padding(4);
            this.dgvInternationalList.Name = "dgvInternationalList";
            this.dgvInternationalList.ReadOnly = true;
            this.dgvInternationalList.RowHeadersWidth = 51;
            this.dgvInternationalList.RowTemplate.Height = 24;
            this.dgvInternationalList.Size = new System.Drawing.Size(1025, 172);
            this.dgvInternationalList.TabIndex = 103;
            // 
            // lblinternationalRecords
            // 
            this.lblinternationalRecords.AutoSize = true;
            this.lblinternationalRecords.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblinternationalRecords.ForeColor = System.Drawing.Color.Black;
            this.lblinternationalRecords.Location = new System.Drawing.Point(95, 209);
            this.lblinternationalRecords.Name = "lblinternationalRecords";
            this.lblinternationalRecords.Size = new System.Drawing.Size(32, 23);
            this.lblinternationalRecords.TabIndex = 105;
            this.lblinternationalRecords.Text = "[0]";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(6, 209);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 23);
            this.label5.TabIndex = 104;
            this.label5.Text = "Records: ";
            // 
            // ctrlDriverLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.gbDriverLicenseHistory);
            this.Name = "ctrlDriverLicenses";
            this.Size = new System.Drawing.Size(1067, 325);
            this.tabControl1.ResumeLayout(false);
            this.tbLocalLicenseHistory.ResumeLayout(false);
            this.tbLocalLicenseHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalLicensesList)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.tbInternationalLicenseHistory.ResumeLayout(false);
            this.tbInternationalLicenseHistory.PerformLayout();
            this.gbDriverLicenseHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInternationalList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbLocalLicenseHistory;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tbInternationalLicenseHistory;
        private System.Windows.Forms.DataGridView dgvLocalLicensesList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblrecordsCount;
        private System.Windows.Forms.GroupBox gbDriverLicenseHistory;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showLicenseInfoToolStripMenuItem;
        private System.Windows.Forms.DataGridView dgvInternationalList;
        private System.Windows.Forms.Label lblinternationalRecords;
        private System.Windows.Forms.Label label5;
    }
}
