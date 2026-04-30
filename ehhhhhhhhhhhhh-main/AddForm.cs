using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AddForm : Form
    {
        //public static Members[] allMembers = new Members[100];
        //public static int CurrentCount = 0;
        DashForm dashForm;
        string strStatus;
        public AddForm(DashForm dashForm)
        {
            InitializeComponent();
            this.dashForm = dashForm;
        }

        private void AddForm_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAge.Text) || string.IsNullOrWhiteSpace(txtWeight.Text))
                {
                    MessageBox.Show("!!!");
                    return;
                }
                int months = 0;
                if (cmbPlan.Text == "Monthly") months = 1;
                else if (cmbPlan.Text == "Quarterly") months = 3;
                else if (cmbPlan.Text == "Yearly") months = 12;
                else months = 1;
                DateTime expire = DateTime.Now.AddMonths(months);
                //strname,strage,strphone, strgender,strplan,strweight,strdweight, strheight,strhealthprom,traintype
                Members newMember = new Members(
                    txtName.Text,
                    int.Parse(txtAge.Text),
                    txtPhone.Text,
                    cmbGenderMmeber.Text,
                    cmbPlan.Text,
                    int.Parse(txtWeight.Text),
                    int.Parse(txtDWeight.Text),
                    int.Parse(txtHeight.Text),
                    txtHealthProb.Text,
                    cmbTraintype.Text,
                    expire, "Active"
                );


                if (Global.CurrentCountM < Global.allMembers.Length)
                {
                    Global.allMembers[Global.CurrentCountM] = newMember;
                    Global.CurrentCountM++;
                    newMember.AddToBalance();
                    Members.AddMember();
                    GymFileManager.SaveAllMembers();
                    
                    GymFileManager.SaveBalance();
                    MessageBox.Show("Added!");
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Gym is full");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            //int Id;
            //string strname = txtName.Text;
            //int strage = int.Parse(txtAge.Text);
            //string strplan = cmbPlan.Text;
            //int strheight = int.Parse(txtHeight.Text);
            //int strweight = int.Parse(txtWeight.Text);
            //int strdweight = int.Parse(txtDWeight.Text);
            //string strhealthProm = txtHealthProb.Text;
            //string traintype = cmbTraintype.Text;
            //string strphone = txtPhone.Text;
            //string strgender = cmbGenderMmeber.Text;
            //string strStatus;


            //if (Global.CurrentCountM < Global.allMembers.Length)
            //{
            //    Members newm = new Members( strname,  strage,  strphone,  strgender,  strplan,  strweight, strdweight,  strheight,  strhealthProm,  traintype);

            //    newm.Name = strname;
            //    newm.Age = strage;
            //    newm.Plan = strplan;
            //    newm.Strheight = strheight;
            //    newm.Weight = strweight;
            //    newm.Strdweight = strdweight;
            //    newm.Strhealthprom = strhealthProm;
            //    newm.Traintype = traintype;
            //    newm.Phone = strphone;
            //    newm.Gender = strgender;
            //    Global.allMembers[Global.CurrentCountM] = newm;
            //    Global.CurrentCountM++;
            //    MessageBox.Show("Member added succesfully ");
            //    //DashForm.Instance.dataGridViewDash.Rows.Add(Global.allMembers[Global.CurrentCountM]);

            //}
            //else
            //{
            //    MessageBox.Show("Number of gym members completed !");
            //}

            int monthsToAdd = 0;
            if (cmbPlan.Text == "Monthly") monthsToAdd = 1;
            else if (cmbPlan.Text == "Quarterly") monthsToAdd = 3;
            else if (cmbPlan.Text == "Yearly") monthsToAdd = 12;

            DateTime expiryDate = DateTime.Now.AddMonths(monthsToAdd);
            if (expiryDate < DateTime.Now)
            {
                strStatus = "Expired";
            }
            else { strStatus = "Active"; }
            //object[] Data = { strname, strplan, expiryDate, strStatus }; // Add id don forget !!!!!!

            //DashForm.Instance.dataGridViewDash.Rows.Add(Data);

            //object[] privateData = { strname, strage, strplan, strheight, strweight, strdweight, strhealthProm };
            //DashForm.Instance.dataGridViewDash.Rows.Add(privateData);
            //Details.Instance.dataGridViewDetails.Rows.Add(privateData);



            //this.Hide();
            //this.DialogResult = DialogResult.OK;
            //this.Close();


            //DashForm.NavigateTo(this, new Details(privateData));


        }
        
    


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value > DateTime.Now)
            {
                MessageBox.Show("Invalid Date!");
            }
        }
        private void ClearFields()
        {

            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            txtHeight.Clear();
            txtWeight.Clear();
            txtDWeight.Clear();
            txtHealthProb.Clear();
            cmbGenderMmeber.SelectedIndex = -1;
            cmbPlan.SelectedIndex = -1;
            cmbTraintype.SelectedIndex = -1;


        }


        private void button5_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new DashForm());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new Coaches());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new Details());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new OurTeam());
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
            this.Close();
        }

        private void members_btn_Click(object sender, EventArgs e)
        {

        }

        private void cmbGenderMmeber_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
