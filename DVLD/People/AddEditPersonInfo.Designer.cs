namespace DVLD
{
    partial class AddEditPersonInfo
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPersonID = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRemoveImage = new System.Windows.Forms.LinkLabel();
            this.cbCountry = new System.Windows.Forms.ComboBox();
            this.lblSetImage = new System.Windows.Forms.LinkLabel();
            this.txtbPhoneNumber = new System.Windows.Forms.TextBox();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.rdbtnFemale = new System.Windows.Forms.RadioButton();
            this.rdbtnMale = new System.Windows.Forms.RadioButton();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblThirdName = new System.Windows.Forms.Label();
            this.lblSecondName = new System.Windows.Forms.Label();
            this.lbFirstName = new System.Windows.Forms.Label();
            this.txtbLastName = new System.Windows.Forms.TextBox();
            this.txtbThirdName = new System.Windows.Forms.TextBox();
            this.txtbSecondName = new System.Windows.Forms.TextBox();
            this.txtbAddress = new System.Windows.Forms.TextBox();
            this.txtbEmail = new System.Windows.Forms.TextBox();
            this.txtbNationalNo = new System.Windows.Forms.TextBox();
            this.txtbFirstName = new System.Windows.Forms.TextBox();
            this.lblNAtinalNo = new System.Windows.Forms.Label();
            this.lblGendar = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.PicPersonImage = new System.Windows.Forms.PictureBox();
            this.picCountry = new System.Windows.Forms.PictureBox();
            this.picPhone = new System.Windows.Forms.PictureBox();
            this.picDateOfBirth = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.picAddress = new System.Windows.Forms.PictureBox();
            this.picEmail = new System.Windows.Forms.PictureBox();
            this.picGender = new System.Windows.Forms.PictureBox();
            this.PicNationalNo = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicPersonImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCountry)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPhone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDateOfBirth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEmail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGender)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicNationalNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(92, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Person ID:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblPersonID
            // 
            this.lblPersonID.AutoSize = true;
            this.lblPersonID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonID.Location = new System.Drawing.Point(197, 83);
            this.lblPersonID.Name = "lblPersonID";
            this.lblPersonID.Size = new System.Drawing.Size(40, 20);
            this.lblPersonID.TabIndex = 2;
            this.lblPersonID.Text = "N/A";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblTitle.Location = new System.Drawing.Point(558, 54);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(209, 29);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Add New Person";
            // 
            // lblRemoveImage
            // 
            this.lblRemoveImage.AutoSize = true;
            this.lblRemoveImage.Location = new System.Drawing.Point(901, 346);
            this.lblRemoveImage.Name = "lblRemoveImage";
            this.lblRemoveImage.Size = new System.Drawing.Size(100, 16);
            this.lblRemoveImage.TabIndex = 81;
            this.lblRemoveImage.TabStop = true;
            this.lblRemoveImage.Text = "Remove Image";
            this.lblRemoveImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblRemoveImage_LinkClicked);
            // 
            // cbCountry
            // 
            this.cbCountry.FormattingEnabled = true;
            this.cbCountry.Location = new System.Drawing.Point(651, 225);
            this.cbCountry.Name = "cbCountry";
            this.cbCountry.Size = new System.Drawing.Size(164, 24);
            this.cbCountry.TabIndex = 78;
            // 
            // lblSetImage
            // 
            this.lblSetImage.AutoSize = true;
            this.lblSetImage.Location = new System.Drawing.Point(901, 311);
            this.lblSetImage.Name = "lblSetImage";
            this.lblSetImage.Size = new System.Drawing.Size(68, 16);
            this.lblSetImage.TabIndex = 76;
            this.lblSetImage.TabStop = true;
            this.lblSetImage.Text = "Set Image";
            this.lblSetImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblSetImage_LinkClicked);
            // 
            // txtbPhoneNumber
            // 
            this.txtbPhoneNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbPhoneNumber.Location = new System.Drawing.Point(651, 171);
            this.txtbPhoneNumber.Margin = new System.Windows.Forms.Padding(4);
            this.txtbPhoneNumber.Name = "txtbPhoneNumber";
            this.txtbPhoneNumber.Size = new System.Drawing.Size(164, 22);
            this.txtbPhoneNumber.TabIndex = 75;
            this.txtbPhoneNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbPhoneNumber_KeyPress);
            this.txtbPhoneNumber.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // dtpDateOfBirth
            // 
            this.dtpDateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateOfBirth.Location = new System.Drawing.Point(651, 111);
            this.dtpDateOfBirth.MaxDate = new System.DateTime(2026, 7, 20, 0, 0, 0, 0);
            this.dtpDateOfBirth.MinDate = new System.DateTime(2026, 7, 20, 0, 0, 0, 0);
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            this.dtpDateOfBirth.Size = new System.Drawing.Size(164, 22);
            this.dtpDateOfBirth.TabIndex = 74;
            this.dtpDateOfBirth.Value = new System.DateTime(2026, 7, 20, 0, 0, 0, 0);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(458, 107);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 25);
            this.label2.TabIndex = 70;
            this.label2.Text = "DateOFBirth:";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(458, 165);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(81, 25);
            this.lblPhone.TabIndex = 69;
            this.lblPhone.Text = "Phone:";
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountry.Location = new System.Drawing.Point(458, 224);
            this.lblCountry.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(95, 25);
            this.lblCountry.TabIndex = 68;
            this.lblCountry.Text = "Country:";
            // 
            // rdbtnFemale
            // 
            this.rdbtnFemale.AutoSize = true;
            this.rdbtnFemale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbtnFemale.Location = new System.Drawing.Point(362, 167);
            this.rdbtnFemale.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnFemale.Name = "rdbtnFemale";
            this.rdbtnFemale.Size = new System.Drawing.Size(85, 24);
            this.rdbtnFemale.TabIndex = 67;
            this.rdbtnFemale.Text = "Female";
            this.rdbtnFemale.UseVisualStyleBackColor = true;
            this.rdbtnFemale.CheckedChanged += new System.EventHandler(this.rdbtnFemale_CheckedChanged);
            // 
            // rdbtnMale
            // 
            this.rdbtnMale.AutoSize = true;
            this.rdbtnMale.Checked = true;
            this.rdbtnMale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbtnMale.Location = new System.Drawing.Point(240, 167);
            this.rdbtnMale.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnMale.Name = "rdbtnMale";
            this.rdbtnMale.Size = new System.Drawing.Size(66, 24);
            this.rdbtnMale.TabIndex = 66;
            this.rdbtnMale.TabStop = true;
            this.rdbtnMale.Text = "Male";
            this.rdbtnMale.UseVisualStyleBackColor = true;
            this.rdbtnMale.CheckedChanged += new System.EventHandler(this.rdbtnMale_CheckedChanged);
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastName.Location = new System.Drawing.Point(869, 12);
            this.lblLastName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(49, 25);
            this.lblLastName.TabIndex = 64;
            this.lblLastName.Text = "Last";
            // 
            // lblThirdName
            // 
            this.lblThirdName.AutoSize = true;
            this.lblThirdName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThirdName.Location = new System.Drawing.Point(670, 12);
            this.lblThirdName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThirdName.Name = "lblThirdName";
            this.lblThirdName.Size = new System.Drawing.Size(57, 25);
            this.lblThirdName.TabIndex = 63;
            this.lblThirdName.Text = "Third";
            // 
            // lblSecondName
            // 
            this.lblSecondName.AutoSize = true;
            this.lblSecondName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSecondName.Location = new System.Drawing.Point(459, 12);
            this.lblSecondName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSecondName.Name = "lblSecondName";
            this.lblSecondName.Size = new System.Drawing.Size(80, 25);
            this.lblSecondName.TabIndex = 62;
            this.lblSecondName.Text = "Second";
            // 
            // lbFirstName
            // 
            this.lbFirstName.AutoSize = true;
            this.lbFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFirstName.Location = new System.Drawing.Point(286, 12);
            this.lbFirstName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbFirstName.Name = "lbFirstName";
            this.lbFirstName.Size = new System.Drawing.Size(49, 25);
            this.lbFirstName.TabIndex = 61;
            this.lbFirstName.Text = "First";
            // 
            // txtbLastName
            // 
            this.txtbLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbLastName.Location = new System.Drawing.Point(821, 50);
            this.txtbLastName.Margin = new System.Windows.Forms.Padding(4);
            this.txtbLastName.Name = "txtbLastName";
            this.txtbLastName.Size = new System.Drawing.Size(164, 22);
            this.txtbLastName.TabIndex = 60;
            this.txtbLastName.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // txtbThirdName
            // 
            this.txtbThirdName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbThirdName.Location = new System.Drawing.Point(626, 52);
            this.txtbThirdName.Margin = new System.Windows.Forms.Padding(4);
            this.txtbThirdName.Name = "txtbThirdName";
            this.txtbThirdName.Size = new System.Drawing.Size(164, 22);
            this.txtbThirdName.TabIndex = 59;
            // 
            // txtbSecondName
            // 
            this.txtbSecondName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbSecondName.Location = new System.Drawing.Point(432, 52);
            this.txtbSecondName.Margin = new System.Windows.Forms.Padding(4);
            this.txtbSecondName.Name = "txtbSecondName";
            this.txtbSecondName.Size = new System.Drawing.Size(164, 22);
            this.txtbSecondName.TabIndex = 58;
            this.txtbSecondName.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // txtbAddress
            // 
            this.txtbAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbAddress.Location = new System.Drawing.Point(269, 289);
            this.txtbAddress.Margin = new System.Windows.Forms.Padding(4);
            this.txtbAddress.Multiline = true;
            this.txtbAddress.Name = "txtbAddress";
            this.txtbAddress.Size = new System.Drawing.Size(411, 106);
            this.txtbAddress.TabIndex = 57;
            this.txtbAddress.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // txtbEmail
            // 
            this.txtbEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbEmail.Location = new System.Drawing.Point(240, 224);
            this.txtbEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtbEmail.Name = "txtbEmail";
            this.txtbEmail.Size = new System.Drawing.Size(164, 22);
            this.txtbEmail.TabIndex = 56;
            this.txtbEmail.Validating += new System.ComponentModel.CancelEventHandler(this.txtEmail_Validating);
            // 
            // txtbNationalNo
            // 
            this.txtbNationalNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbNationalNo.Location = new System.Drawing.Point(240, 109);
            this.txtbNationalNo.Margin = new System.Windows.Forms.Padding(4);
            this.txtbNationalNo.Name = "txtbNationalNo";
            this.txtbNationalNo.Size = new System.Drawing.Size(164, 22);
            this.txtbNationalNo.TabIndex = 55;
            this.txtbNationalNo.Validating += new System.ComponentModel.CancelEventHandler(this.txtNationalNo_Validating);
            // 
            // txtbFirstName
            // 
            this.txtbFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbFirstName.Location = new System.Drawing.Point(240, 52);
            this.txtbFirstName.Margin = new System.Windows.Forms.Padding(4);
            this.txtbFirstName.Name = "txtbFirstName";
            this.txtbFirstName.Size = new System.Drawing.Size(164, 22);
            this.txtbFirstName.TabIndex = 54;
            this.txtbFirstName.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // lblNAtinalNo
            // 
            this.lblNAtinalNo.AutoSize = true;
            this.lblNAtinalNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNAtinalNo.Location = new System.Drawing.Point(56, 111);
            this.lblNAtinalNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNAtinalNo.Name = "lblNAtinalNo";
            this.lblNAtinalNo.Size = new System.Drawing.Size(137, 25);
            this.lblNAtinalNo.TabIndex = 48;
            this.lblNAtinalNo.Text = "National No: ";
            // 
            // lblGendar
            // 
            this.lblGendar.AutoSize = true;
            this.lblGendar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGendar.Location = new System.Drawing.Point(56, 169);
            this.lblGendar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGendar.Name = "lblGendar";
            this.lblGendar.Size = new System.Drawing.Size(90, 25);
            this.lblGendar.TabIndex = 47;
            this.lblGendar.Text = "Gender:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(56, 228);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(78, 25);
            this.lblEmail.TabIndex = 46;
            this.lblEmail.Text = "Email: ";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.Location = new System.Drawing.Point(56, 287);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(105, 25);
            this.lblAddress.TabIndex = 45;
            this.lblAddress.Text = "Address: ";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(56, 52);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(81, 25);
            this.lblName.TabIndex = 44;
            this.lblName.Text = "Name: ";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblRemoveImage);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.btnClose);
            this.groupBox1.Controls.Add(this.cbCountry);
            this.groupBox1.Controls.Add(this.PicPersonImage);
            this.groupBox1.Controls.Add(this.lblSetImage);
            this.groupBox1.Controls.Add(this.txtbPhoneNumber);
            this.groupBox1.Controls.Add(this.dtpDateOfBirth);
            this.groupBox1.Controls.Add(this.picCountry);
            this.groupBox1.Controls.Add(this.picPhone);
            this.groupBox1.Controls.Add(this.picDateOfBirth);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lblPhone);
            this.groupBox1.Controls.Add(this.lblCountry);
            this.groupBox1.Controls.Add(this.rdbtnFemale);
            this.groupBox1.Controls.Add(this.rdbtnMale);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.lblLastName);
            this.groupBox1.Controls.Add(this.lblThirdName);
            this.groupBox1.Controls.Add(this.lblSecondName);
            this.groupBox1.Controls.Add(this.lbFirstName);
            this.groupBox1.Controls.Add(this.txtbLastName);
            this.groupBox1.Controls.Add(this.txtbThirdName);
            this.groupBox1.Controls.Add(this.txtbSecondName);
            this.groupBox1.Controls.Add(this.txtbAddress);
            this.groupBox1.Controls.Add(this.txtbEmail);
            this.groupBox1.Controls.Add(this.txtbNationalNo);
            this.groupBox1.Controls.Add(this.txtbFirstName);
            this.groupBox1.Controls.Add(this.picAddress);
            this.groupBox1.Controls.Add(this.picEmail);
            this.groupBox1.Controls.Add(this.picGender);
            this.groupBox1.Controls.Add(this.PicNationalNo);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.lblNAtinalNo);
            this.groupBox1.Controls.Add(this.lblGendar);
            this.groupBox1.Controls.Add(this.lblEmail);
            this.groupBox1.Controls.Add(this.lblAddress);
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Location = new System.Drawing.Point(36, 134);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1112, 525);
            this.groupBox1.TabIndex = 82;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnSave
            // 
            this.btnSave.Image = global::DVLD.Properties.Resources.Save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(479, 411);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(151, 46);
            this.btnSave.TabIndex = 80;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(296, 411);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(151, 46);
            this.btnClose.TabIndex = 79;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // PicPersonImage
            // 
            this.PicPersonImage.Image = global::DVLD.Properties.Resources.Male_512;
            this.PicPersonImage.Location = new System.Drawing.Point(842, 107);
            this.PicPersonImage.Name = "PicPersonImage";
            this.PicPersonImage.Size = new System.Drawing.Size(207, 170);
            this.PicPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PicPersonImage.TabIndex = 77;
            this.PicPersonImage.TabStop = false;
            // 
            // picCountry
            // 
            this.picCountry.Image = global::DVLD.Properties.Resources.Country_32;
            this.picCountry.Location = new System.Drawing.Point(592, 218);
            this.picCountry.Margin = new System.Windows.Forms.Padding(4);
            this.picCountry.Name = "picCountry";
            this.picCountry.Size = new System.Drawing.Size(38, 44);
            this.picCountry.TabIndex = 73;
            this.picCountry.TabStop = false;
            // 
            // picPhone
            // 
            this.picPhone.Image = global::DVLD.Properties.Resources.Phone_32;
            this.picPhone.Location = new System.Drawing.Point(592, 158);
            this.picPhone.Margin = new System.Windows.Forms.Padding(4);
            this.picPhone.Name = "picPhone";
            this.picPhone.Size = new System.Drawing.Size(38, 49);
            this.picPhone.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPhone.TabIndex = 72;
            this.picPhone.TabStop = false;
            // 
            // picDateOfBirth
            // 
            this.picDateOfBirth.Image = global::DVLD.Properties.Resources.Calendar_32;
            this.picDateOfBirth.Location = new System.Drawing.Point(592, 107);
            this.picDateOfBirth.Margin = new System.Windows.Forms.Padding(4);
            this.picDateOfBirth.Name = "picDateOfBirth";
            this.picDateOfBirth.Size = new System.Drawing.Size(38, 49);
            this.picDateOfBirth.TabIndex = 71;
            this.picDateOfBirth.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DVLD.Properties.Resources.female;
            this.pictureBox2.Location = new System.Drawing.Point(314, 158);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(38, 49);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 65;
            this.pictureBox2.TabStop = false;
            // 
            // picAddress
            // 
            this.picAddress.Image = global::DVLD.Properties.Resources.Address_321;
            this.picAddress.Location = new System.Drawing.Point(194, 287);
            this.picAddress.Margin = new System.Windows.Forms.Padding(4);
            this.picAddress.Name = "picAddress";
            this.picAddress.Size = new System.Drawing.Size(38, 44);
            this.picAddress.TabIndex = 53;
            this.picAddress.TabStop = false;
            // 
            // picEmail
            // 
            this.picEmail.Image = global::DVLD.Properties.Resources.Email_32;
            this.picEmail.Location = new System.Drawing.Point(194, 218);
            this.picEmail.Margin = new System.Windows.Forms.Padding(4);
            this.picEmail.Name = "picEmail";
            this.picEmail.Size = new System.Drawing.Size(38, 44);
            this.picEmail.TabIndex = 52;
            this.picEmail.TabStop = false;
            // 
            // picGender
            // 
            this.picGender.Image = global::DVLD.Properties.Resources.male__1_;
            this.picGender.Location = new System.Drawing.Point(194, 158);
            this.picGender.Margin = new System.Windows.Forms.Padding(4);
            this.picGender.Name = "picGender";
            this.picGender.Size = new System.Drawing.Size(38, 49);
            this.picGender.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGender.TabIndex = 51;
            this.picGender.TabStop = false;
            // 
            // PicNationalNo
            // 
            this.PicNationalNo.Image = global::DVLD.Properties.Resources.Number_32;
            this.PicNationalNo.Location = new System.Drawing.Point(194, 107);
            this.PicNationalNo.Margin = new System.Windows.Forms.Padding(4);
            this.PicNationalNo.Name = "PicNationalNo";
            this.PicNationalNo.Size = new System.Drawing.Size(38, 49);
            this.PicNationalNo.TabIndex = 50;
            this.PicNationalNo.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLD.Properties.Resources.Person_32;
            this.pictureBox1.Location = new System.Drawing.Point(194, 48);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(38, 51);
            this.pictureBox1.TabIndex = 49;
            this.pictureBox1.TabStop = false;
            // 
            // AddEditPersonInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1209, 786);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPersonID);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "AddEditPersonInfo";
            this.Text = "AddEditPersonInfo";
            this.Load += new System.EventHandler(this.AddEditPersonInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicPersonImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCountry)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPhone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDateOfBirth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEmail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGender)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PicNationalNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPersonID;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.LinkLabel lblRemoveImage;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ComboBox cbCountry;
        private System.Windows.Forms.PictureBox PicPersonImage;
        private System.Windows.Forms.LinkLabel lblSetImage;
        private System.Windows.Forms.TextBox txtbPhoneNumber;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.PictureBox picCountry;
        private System.Windows.Forms.PictureBox picPhone;
        private System.Windows.Forms.PictureBox picDateOfBirth;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.RadioButton rdbtnFemale;
        private System.Windows.Forms.RadioButton rdbtnMale;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblThirdName;
        private System.Windows.Forms.Label lblSecondName;
        private System.Windows.Forms.Label lbFirstName;
        private System.Windows.Forms.TextBox txtbLastName;
        private System.Windows.Forms.TextBox txtbThirdName;
        private System.Windows.Forms.TextBox txtbSecondName;
        private System.Windows.Forms.TextBox txtbAddress;
        private System.Windows.Forms.TextBox txtbEmail;
        private System.Windows.Forms.TextBox txtbNationalNo;
        private System.Windows.Forms.TextBox txtbFirstName;
        private System.Windows.Forms.PictureBox picAddress;
        private System.Windows.Forms.PictureBox picEmail;
        private System.Windows.Forms.PictureBox picGender;
        private System.Windows.Forms.PictureBox PicNationalNo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblNAtinalNo;
        private System.Windows.Forms.Label lblGendar;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}