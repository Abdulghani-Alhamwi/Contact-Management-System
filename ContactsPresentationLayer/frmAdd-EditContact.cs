using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using ContactsBusinessLayer;

namespace Contacts
{
    public partial class frmAdd_EditContact : Form
    {
        public enum enMode {AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _ContactId;
        clsContact _Contact;

        private void _FillComboBoxWithCountries()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            foreach(DataRow Row in dtCountries.Rows)
            {
                cbCountries.Items.Add(Row["CountryName"]);
            }
        }
      public frmAdd_EditContact(int ContactId)
        {
            InitializeComponent();

            _ContactId = ContactId;

            if (_ContactId == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

        }

        private void _LoadData()
        {
            _FillComboBoxWithCountries();

            if (_Mode==enMode.AddNew)
            {
                lblAdd_EditContactTitle.Text = "Add New Contact";
                _Contact = new clsContact();
                cbCountries.SelectedIndex = 0;
                return;
            }

            _Contact = clsContact.Find(_ContactId);

            if (_Contact == null)
            {
                MessageBox.Show("Contact Is Not Found because that Contact ID is not exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // After executing this.Close() -> Run time compiler will continue executing the current method lines of code from the current method till it ends and even if the current method calls methods -> it will call them and execute them all and execution continue till the current method ends , so we should put return or throw an exception but not randomly in order to not consume from performance without benefit .
                // The execution stops after this.Close() -> when we use return or throw but not in a random way or an exception happens or when the method ends .
                this.Close();
                return;
            }

            lblAdd_EditContactTitle.Text = "Edit Contact";
            lblID.Text = "ID : " + _Contact.ID;
            txtFirstName.Text = _Contact.FirstName;
            txtLastName.Text = _Contact.LastName;
            txtEmail.Text = _Contact.Email;
            txtPhoneNumber.Text = _Contact.Phone;
            txtAddress.Text = _Contact.Address;


            dtpDateOfBirth.Value = _Contact.DateOfBirth;

            if (File.Exists(_Contact.ImagePath) && _Contact.ImagePath != "")
                // The Load Method automatically sets the ImageLocation property with the image path  , while if we were using the pictureBox1.Image = Image.FromFile(ImagePath) -> this wont set the Image Location automatically and we need to set it manually and using that way later on if we want to remove image -> putting the ImageLocation = null wont remove image because we loaded it using the Image Object .
                pbContact.Load(_Contact.ImagePath);

            if (pbContact.ImageLocation != null)
                llbAddPicture.Text = "Replace";
            else
                llbAddPicture.Text = "Add Picture";

           llbRemovePicture.Visible = (pbContact.ImageLocation != null);

            // The ComboBox FindString (SpecifiedString) Method -> returns the index of the first item in the comboBox that starts with the specified string .
            cbCountries.SelectedIndex = cbCountries.FindString(clsCountry.Find(_Contact.CountryID).CountryName);
        }
        private void frmAdd_EditContact_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void llbAddPicture_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ofdContactPicture.Filter = "Image Files |*.PNG;*.JPG;*.JPEG;*.GIF;*.BMP;";
            ofdContactPicture.FilterIndex = 1;// First Filter start from index 1 ,  Set filter to be .PNG at first.

            ofdContactPicture.RestoreDirectory = true; // To restore directory to the previouse directory that the Open file dialog is set to not to show from last opened directory from Open File Dialog -> Restore the current working directory in the Open file dilaog after it closes to its original directory .
            // openFileDialog1 -> Reset the directory in the open file dialog to the original directoppry after closing the open fiole dialog instead of staying at the directory that the user goes to.
            if (ofdContactPicture.ShowDialog() == DialogResult.OK)
            {
                pbContact.Load(ofdContactPicture.FileName);

                llbAddPicture.Text= "Replace";
                llbRemovePicture.Visible = true;
            }
        }

        private void llbRemovePicture_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbContact.ImageLocation = null;// removes the image path -> if the image was loaded by the Image Location -> it will be removed , an image can be put in the picture box by the image object and that is not the same way when we use the Load Method which loads the image to the picture box and sets the Image Location Property after set it to the image path .

            llbAddPicture.Text = "Add Picture";
            llbRemovePicture.Visible = false;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _FillContactWithData()
        {
            _Contact.FirstName = txtFirstName.Text;
            _Contact.LastName = txtLastName.Text;
            _Contact.Email = txtEmail.Text;
            _Contact.Phone = txtPhoneNumber.Text;
            _Contact.Address = txtAddress.Text;
            _Contact.DateOfBirth = dtpDateOfBirth.Value;

            _Contact.CountryID = clsCountry.Find(cbCountries.Text).ID;

            _Contact.ImagePath = (pbContact.ImageLocation != null) ? pbContact.ImageLocation : "";

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text != "" && txtLastName.Text!="" && txtEmail.Text!=""&& txtPhoneNumber.Text!=""&& txtAddress.Text!=""&& cbCountries.Text!="")
            {
                
                    _FillContactWithData();

                    if (_Contact.Save())
                    {
                        MessageBox.Show("Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _Mode = enMode.Update;
                        lblAdd_EditContactTitle.Text = "Edit Contact";
                        lblID.Text = "ID : " + _Contact.ID;
                    }                
                   else
                        MessageBox.Show("Save Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
    }
}
