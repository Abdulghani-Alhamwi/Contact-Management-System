using System;
using System.Windows.Forms;
using ContactsBusinessLayer;
using System.Drawing;

namespace Contacts
{
    public partial class frmListContacts : Form
    {
        public frmListContacts()
        {
            InitializeComponent();

            dgvAllContacts.Font = new Font("Tahoma", 18);
        }

        private void _RefreshDataView()
        {
            dgvAllContacts.DataSource = clsContact.GetAllContacts();
        }
        private void frmListContacts_Load(object sender, EventArgs e)
        {
            _RefreshDataView();
        }

        private void btnAddNewContact_Click(object sender, EventArgs e)
        {
            frmAdd_EditContact frm = new frmAdd_EditContact(-1);
            frm.ShowDialog();
            _RefreshDataView();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_EditContact frm = new frmAdd_EditContact((int)dgvAllContacts.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
            _RefreshDataView();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show($"Are you sure you want to delete Contact with Id {(int)dgvAllContacts.CurrentRow.Cells[0].Value}","Delete Confirmation",MessageBoxButtons.OKCancel,MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsContact.DeleteContact((int)dgvAllContacts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Delete Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshDataView();
                }
                else
                    MessageBox.Show("Delete Failed", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
