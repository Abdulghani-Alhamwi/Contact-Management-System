namespace Contacts
{
    partial class frmAdd_EditContact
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
            this.lblAdd_EditContactTitle = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.cbCountries = new System.Windows.Forms.ComboBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.llbAddPicture = new System.Windows.Forms.LinkLabel();
            this.llbRemovePicture = new System.Windows.Forms.LinkLabel();
            this.pbContact = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.ofdContactPicture = new System.Windows.Forms.OpenFileDialog();
            this.pnlRespinsivness = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pbContact)).BeginInit();
            this.pnlRespinsivness.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAdd_EditContactTitle
            // 
            this.lblAdd_EditContactTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblAdd_EditContactTitle.AutoSize = true;
            this.lblAdd_EditContactTitle.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblAdd_EditContactTitle.Location = new System.Drawing.Point(241, 11);
            this.lblAdd_EditContactTitle.Name = "lblAdd_EditContactTitle";
            this.lblAdd_EditContactTitle.Size = new System.Drawing.Size(97, 33);
            this.lblAdd_EditContactTitle.TabIndex = 0;
            this.lblAdd_EditContactTitle.Text = "label1";
            this.lblAdd_EditContactTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblID
            // 
            this.lblID.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblID.Location = new System.Drawing.Point(42, 91);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(108, 29);
            this.lblID.TabIndex = 1;
            this.lblID.Text = "ID : ???";
            this.lblID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFirstName
            // 
            this.lblFirstName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblFirstName.Location = new System.Drawing.Point(42, 153);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(159, 29);
            this.lblFirstName.TabIndex = 1;
            this.lblFirstName.Text = "First Name :";
            this.lblFirstName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLastName
            // 
            this.lblLastName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblLastName.Location = new System.Drawing.Point(42, 215);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(156, 29);
            this.lblLastName.TabIndex = 1;
            this.lblLastName.Text = "Last Name :";
            this.lblLastName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(42, 277);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(95, 29);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email :";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblPhoneNumber.Location = new System.Drawing.Point(42, 339);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(207, 29);
            this.lblPhoneNumber.TabIndex = 1;
            this.lblPhoneNumber.Text = "Phone Number :";
            this.lblPhoneNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCountry
            // 
            this.lblCountry.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblCountry.AutoSize = true;
            this.lblCountry.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblCountry.Location = new System.Drawing.Point(42, 463);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(124, 29);
            this.lblCountry.TabIndex = 1;
            this.lblCountry.Text = "Country :";
            this.lblCountry.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblDateOfBirth.Location = new System.Drawing.Point(42, 401);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(184, 29);
            this.lblDateOfBirth.TabIndex = 1;
            this.lblDateOfBirth.Text = "Date Of Birth :";
            this.lblDateOfBirth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAddress
            // 
            this.lblAddress.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblAddress.Location = new System.Drawing.Point(42, 525);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(123, 29);
            this.lblAddress.TabIndex = 1;
            this.lblAddress.Text = "Address :";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtFirstName.Font = new System.Drawing.Font("Tahoma", 16F);
            this.txtFirstName.Location = new System.Drawing.Point(241, 150);
            this.txtFirstName.Multiline = true;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(258, 34);
            this.txtFirstName.TabIndex = 0;
            // 
            // txtLastName
            // 
            this.txtLastName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtLastName.Font = new System.Drawing.Font("Tahoma", 16F);
            this.txtLastName.Location = new System.Drawing.Point(241, 212);
            this.txtLastName.Multiline = true;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(258, 34);
            this.txtLastName.TabIndex = 1;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtEmail.Font = new System.Drawing.Font("Tahoma", 16F);
            this.txtEmail.Location = new System.Drawing.Point(241, 274);
            this.txtEmail.Multiline = true;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(258, 34);
            this.txtEmail.TabIndex = 2;
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtPhoneNumber.Font = new System.Drawing.Font("Tahoma", 16F);
            this.txtPhoneNumber.Location = new System.Drawing.Point(241, 336);
            this.txtPhoneNumber.Multiline = true;
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(258, 34);
            this.txtPhoneNumber.TabIndex = 3;
            // 
            // dtpDateOfBirth
            // 
            this.dtpDateOfBirth.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dtpDateOfBirth.Font = new System.Drawing.Font("Tahoma", 16F);
            this.dtpDateOfBirth.Location = new System.Drawing.Point(241, 399);
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            this.dtpDateOfBirth.Size = new System.Drawing.Size(368, 33);
            this.dtpDateOfBirth.TabIndex = 4;
            // 
            // cbCountries
            // 
            this.cbCountries.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cbCountries.Font = new System.Drawing.Font("Tahoma", 16F);
            this.cbCountries.FormattingEnabled = true;
            this.cbCountries.IntegralHeight = false;
            this.cbCountries.ItemHeight = 25;
            this.cbCountries.Location = new System.Drawing.Point(241, 461);
            this.cbCountries.Name = "cbCountries";
            this.cbCountries.Size = new System.Drawing.Size(188, 33);
            this.cbCountries.TabIndex = 5;
            // 
            // txtAddress
            // 
            this.txtAddress.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtAddress.Font = new System.Drawing.Font("Tahoma", 16F);
            this.txtAddress.Location = new System.Drawing.Point(241, 525);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(265, 94);
            this.txtAddress.TabIndex = 6;
            // 
            // llbAddPicture
            // 
            this.llbAddPicture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.llbAddPicture.AutoSize = true;
            this.llbAddPicture.Font = new System.Drawing.Font("Tahoma", 16F);
            this.llbAddPicture.Location = new System.Drawing.Point(377, 94);
            this.llbAddPicture.Name = "llbAddPicture";
            this.llbAddPicture.Size = new System.Drawing.Size(122, 27);
            this.llbAddPicture.TabIndex = 7;
            this.llbAddPicture.TabStop = true;
            this.llbAddPicture.Text = "Add Picture";
            this.llbAddPicture.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbAddPicture_LinkClicked);
            // 
            // llbRemovePicture
            // 
            this.llbRemovePicture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.llbRemovePicture.AutoSize = true;
            this.llbRemovePicture.Font = new System.Drawing.Font("Tahoma", 16F);
            this.llbRemovePicture.Location = new System.Drawing.Point(527, 94);
            this.llbRemovePicture.Name = "llbRemovePicture";
            this.llbRemovePicture.Size = new System.Drawing.Size(164, 27);
            this.llbRemovePicture.TabIndex = 7;
            this.llbRemovePicture.TabStop = true;
            this.llbRemovePicture.Text = "Remove Picture";
            this.llbRemovePicture.Visible = false;
            this.llbRemovePicture.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llbRemovePicture_LinkClicked);
            // 
            // pbContact
            // 
            this.pbContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbContact.Location = new System.Drawing.Point(533, 150);
            this.pbContact.Name = "pbContact";
            this.pbContact.Size = new System.Drawing.Size(158, 221);
            this.pbContact.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbContact.TabIndex = 7;
            this.pbContact.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(241, 694);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(163, 57);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(447, 694);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(163, 57);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ofdContactPicture
            // 
            this.ofdContactPicture.FileName = "openFile";
            this.ofdContactPicture.Filter = "(*.png;*.jpg)|*.png;*.jpg";
            // 
            // pnlRespinsivness
            // 
            this.pnlRespinsivness.AutoScroll = true;
            this.pnlRespinsivness.BackColor = System.Drawing.Color.Silver;
            this.pnlRespinsivness.Controls.Add(this.btnClose);
            this.pnlRespinsivness.Controls.Add(this.pbContact);
            this.pnlRespinsivness.Controls.Add(this.btnSave);
            this.pnlRespinsivness.Controls.Add(this.llbRemovePicture);
            this.pnlRespinsivness.Controls.Add(this.llbAddPicture);
            this.pnlRespinsivness.Controls.Add(this.txtAddress);
            this.pnlRespinsivness.Controls.Add(this.cbCountries);
            this.pnlRespinsivness.Controls.Add(this.dtpDateOfBirth);
            this.pnlRespinsivness.Controls.Add(this.txtPhoneNumber);
            this.pnlRespinsivness.Controls.Add(this.txtEmail);
            this.pnlRespinsivness.Controls.Add(this.txtLastName);
            this.pnlRespinsivness.Controls.Add(this.txtFirstName);
            this.pnlRespinsivness.Controls.Add(this.lblDateOfBirth);
            this.pnlRespinsivness.Controls.Add(this.lblAddress);
            this.pnlRespinsivness.Controls.Add(this.lblCountry);
            this.pnlRespinsivness.Controls.Add(this.lblPhoneNumber);
            this.pnlRespinsivness.Controls.Add(this.lblEmail);
            this.pnlRespinsivness.Controls.Add(this.lblLastName);
            this.pnlRespinsivness.Controls.Add(this.lblFirstName);
            this.pnlRespinsivness.Controls.Add(this.lblID);
            this.pnlRespinsivness.Controls.Add(this.lblAdd_EditContactTitle);
            this.pnlRespinsivness.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRespinsivness.Location = new System.Drawing.Point(0, 0);
            this.pnlRespinsivness.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlRespinsivness.Name = "pnlRespinsivness";
            this.pnlRespinsivness.Size = new System.Drawing.Size(718, 794);
            this.pnlRespinsivness.TabIndex = 10;
            // 
            // frmAdd_EditContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(718, 794);
            this.Controls.Add(this.pnlRespinsivness);
            this.Name = "frmAdd_EditContact";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAdd_EditContact";
            this.Load += new System.EventHandler(this.frmAdd_EditContact_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbContact)).EndInit();
            this.pnlRespinsivness.ResumeLayout(false);
            this.pnlRespinsivness.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblAdd_EditContactTitle;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.ComboBox cbCountries;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.LinkLabel llbAddPicture;
        private System.Windows.Forms.LinkLabel llbRemovePicture;
        private System.Windows.Forms.PictureBox pbContact;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.OpenFileDialog ofdContactPicture;
        private System.Windows.Forms.Panel pnlRespinsivness;
    }
}