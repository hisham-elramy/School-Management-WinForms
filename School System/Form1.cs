using School_System.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace School_System
{
    public partial class frmSchoolManagementSystem : Form
    {
        public frmSchoolManagementSystem()
        {
            InitializeComponent();
        }

        private void DesignListView() 
        {
            listView1.Columns.Add("Student ID", 80);
            listView1.Columns.Add("First Name", 100);
            listView1.Columns.Add("Last Name", 100);
            listView1.Columns.Add("Full Name", 200);
            listView1.Columns.Add("Email", 100);
            listView1.Columns.Add("Phone", 100);
            listView1.Columns.Add("Class ID", 80);

            listView1.View = View.Details;
        }

        private void ValidInput(TextBox TextBox1, CancelEventArgs e) 
        {
            if (string.IsNullOrEmpty(TextBox1.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TextBox1, "This Is Required");
                txtEnterEmail.Focus();
            }
            else 
            {
                e.Cancel = false;
                errorProvider1.SetError(TextBox1, "");
            }
        }

        private void txtEnterID_Validating(object sender, CancelEventArgs e)
        {
            ValidInput(txtEnterID, e);
        }

        private void txtEnterFirstName_Validating(object sender, CancelEventArgs e)
        {
            ValidInput(txtEnterFirstName, e);
        }

        private void txtEnterLastName_Validating(object sender, CancelEventArgs e)
        {
            ValidInput(txtEnterLastName, e);
        }

        private void txtEnterFullName_Validating(object sender, CancelEventArgs e)
        {
            ValidInput(txtEnterFullName, e);
        }

        private void txtEnterClassID_Validating(object sender, CancelEventArgs e)
        {
            ValidInput(txtEnterClassID, e);
        }

        private void txtEnterPhone_Validating(object sender, CancelEventArgs e)
        {
            ValidInput(txtEnterPhone, e);
        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            ValidInput(txtEnterEmail, e);
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void DisableAllTextBox() 
        {
            txtEnterID.Enabled = false;
            txtEnterFirstName.Enabled = false;
            txtEnterLastName.Enabled = false;
            txtEnterFullName.Enabled = false;
            txtEnterPhone.Enabled = false;
            txtEnterEmail.Enabled = false;
            txtEnterClassID.Enabled = false;
        }

        private void EnableAllTextBox() 
        {
            txtEnterID.Enabled = true;
            txtEnterFirstName.Enabled = true;
            txtEnterLastName.Enabled = true;
            txtEnterFullName.Enabled = true;
            txtEnterPhone.Enabled = true;
            txtEnterEmail.Enabled = true;
            txtEnterClassID.Enabled = true;
        }

        private void ClearAllTextBox() 
        {
            txtEnterID.Clear();
            txtEnterFirstName.Clear();
            txtEnterLastName.Clear();
            txtEnterFullName.Clear();
            txtEnterPhone.Clear();
            txtEnterEmail.Clear();
            txtEnterClassID.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (!CheckDataBeforeAdd()) 
            {
                MessageBox.Show("You Must Fill All Fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ListViewItem Item = new ListViewItem(txtEnterID.Text);


            Item.SubItems.Add(txtEnterFirstName.Text);
            Item.SubItems.Add(txtEnterLastName.Text);
            Item.SubItems.Add(txtEnterFullName.Text);
            Item.SubItems.Add(txtEnterEmail.Text);
            Item.SubItems.Add(txtEnterPhone.Text);
            Item.SubItems.Add(txtEnterClassID.Text);

            if (rbMale.Checked)
                Item.ImageIndex = 1;
            else 
                Item.ImageIndex = 0;

                listView1.Items.Add(Item);
            DisableAllTextBox();

            btnAdd.Enabled = false;
            AddNotify(txtEnterFullName.Text);
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox2.Image = Resources.boy;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox2.Image = Resources.girl;
        }

        private void AddNotify(string FullName) 
        {
            notifyIcon1.Icon = SystemIcons.Application;

            notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon1.BalloonTipText = "We Added " + FullName + " Successfully!";
            notifyIcon1.BalloonTipTitle = "School Management System";
            notifyIcon1.ShowBalloonTip(1000);
        }

        private void cbView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbView.SelectedItem.ToString() == "Details")

                listView1.View = View.Details;

            else if (cbView.SelectedItem.ToString() == "Large Icons")
                listView1.View = View.LargeIcon;

            else if (cbView.SelectedItem.ToString() == "Small Icons")
                listView1.View = View.SmallIcon;

            else if (cbView.SelectedItem.ToString() == "Tile")
                listView1.View = View.Tile;

            else if (cbView.SelectedItem.ToString() == "List")
                listView1.View = View.List;

            else
                listView1.View = View.Details;

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            EnableAllTextBox();
            ClearAllTextBox();

            btnAdd.Enabled = true;
            pictureBox2.Image = Resources.QuestionMark;
        }

        private void txtEnterFirstName_TextChanged(object sender, EventArgs e)
        {
            txtEnterFullName.Text = txtEnterFirstName.Text + " ";
        }

        private void txtEnterLastName_TextChanged(object sender, EventArgs e)
        {
            txtEnterFullName.Text = txtEnterFirstName.Text + " " + txtEnterLastName.Text;
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
            txtEnterID.Focus();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void IsStudentExist()
        {
            string StudentID = txtStudentIDCheck.Text;
            bool Found = false;

            foreach (ListViewItem Item in listView1.Items) 
            {
                if (Item.SubItems[0].Text == StudentID) 
                {
                    if (Item.ImageIndex == 0)
                        pictureBox3.Image = Resources.girl;
                    else
                        pictureBox3.Image = Resources.boy;

                    lblStudentIDAnswer.Text = Item.SubItems[0].Text;
                    lblFullNameAnswer.Text = Item.SubItems[3].Text;
                    lblEmailAnswer.Text = Item.SubItems[4].Text;
                    lblPhoneAnswer.Text = Item.SubItems[5].Text;
                    lblClassIDAnswer.Text = Item.SubItems[6].Text;

                    Found = true;
                }
            }

            if (!Found) 
            {
                MessageBox.Show("Student Not Exists", "No Student", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                pictureBox3.Image = Resources.QuestionMark;
                lblStudentIDAnswer.Text = "-";
                lblFullNameAnswer.Text = "-";
                lblEmailAnswer.Text = "-";
                lblPhoneAnswer.Text = "-";
                lblClassIDAnswer.Text = "-";
            }

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private bool CheckDataBeforeAdd() 
        {
            if (string.IsNullOrEmpty(txtEnterID.Text) || string.IsNullOrEmpty(txtEnterFirstName.Text) || string.IsNullOrEmpty(txtEnterLastName.Text) ||
                string.IsNullOrEmpty(txtEnterLastName.Text) || string.IsNullOrEmpty(txtEnterEmail.Text) || string.IsNullOrEmpty(txtEnterPhone.Text) ||
                string.IsNullOrEmpty(txtEnterClassID.Text)) 
            {
                return false;
            }

            if (!rbFemale.Checked && !rbMale.Checked) 
            {
                return false;
            }

            return true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStudentIDCheck.Text))
            {
                MessageBox.Show("You Must Enter Student ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
                IsStudentExist();
        }

        private void tbSchoolManagementSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Refresh();
        }

        private void frmSchoolManagementSystem_Load(object sender, EventArgs e)
        {
            DesignListView();

            pictureBox3.Image = Resources.QuestionMark;
            lblStudentIDAnswer.Text = "-";
            lblFullNameAnswer.Text = "-";
            lblEmailAnswer.Text = "-";
            lblPhoneAnswer.Text = "-";
            lblClassIDAnswer.Text = "-";
        }
    }
}
