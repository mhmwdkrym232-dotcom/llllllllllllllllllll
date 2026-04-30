using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WindowsFormsApp1
{
    public partial class Coaches : Form

    {
        DashForm dashForm;
        public Coaches()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAge.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            //{
            //    MessageBox.Show("Fill all fields!");
            //    return;
            //}
            //string strname = txtName.Text;
            //string strphone = txtAge.Text;
            //int strage = int.Parse(txtPhone.Text);
            //int exp_years=int.Parse(txtExperience.Text); 
            //string strgender= cmbGenderCoach.Text;
            //if (Global.CurrentCountC < Global.alltrainers.Length)
            //{
            //    Trainers newT = new Trainers(strname, strage, strphone, strgender, exp_years);
            //    newT.Exp_years = exp_years;
            //    newT.Name = strname;
            //    newT.Phone = strphone;
            //    newT.Gender = strgender;
            //    newT.Age = strage;
            //    Global.CurrentCountC++;
            //    Global.alltrainers[Global.CurrentCountC] = newT;
            //    MessageBox.Show("Coach was added succesfully!"); 

            //}
            //else 
            //{
            //    MessageBox.Show("number of coaches is completed!");

            //}
            //    //salary 
            //    object[]Data = { strname, strage, strphone, exp_years,strgender };
            //dataGridView1.Rows.Add(Data);
            ////GlobalVar.AddMember();
            
            try
            {
                
                Trainers newCoach = new Trainers(txtName.Text, int.Parse(txtAge.Text), txtPhone.Text, cmbGenderCoach.Text, int.Parse(txtExperience.Text),3000);


                if (Global.CurrentCountC < Global.alltrainers.Length)
                {
                    Global.alltrainers[Global.CurrentCountC] = newCoach;
                    Global.CurrentCountC++;
                    Person.TotalBalance -= 3000;
                    GymFileManager.SaveAllTrainers();
                    GymFileManager.SaveBalance();
                    RefreshGridView();
                    ClearFields();
                    MessageBox.Show("Added");
                }
            }
            catch (Exception ex) { MessageBox.Show("ERORR : " + ex.Message); }


        }
        public void RefreshGridView()
        {
            dataGridView1.Rows.Clear();
            for (int i = 0; i < Global.CurrentCountC; i++)
            {
                var coach = Global.alltrainers[i];
                //  Coach, Phone No, Age, Experience, Gender
                dataGridView1.Rows.Add(coach.Name, coach.Phone, coach.Age, coach.Exp_years, coach.Gender);
            }
        }
        private void ClearFields()
        {

            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            txtExperience.Clear();
            cmbGenderCoach.SelectedIndex = -1;

        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                var c = Global.alltrainers[index];


                c.Name = txtName.Text;
                c.Phone = txtPhone.Text;
                c.Age = int.Parse(txtAge.Text);
                c.Exp_years = int.Parse(txtExperience.Text);
                c.Gender = cmbGenderCoach.Text;


                GymFileManager.SaveAllTrainers();
                RefreshGridView();
                MessageBox.Show("UPDATED");
            }

            //if (dataGridView1.SelectedRows.Count > 0)
            //{
            //    int index = dataGridView1.SelectedRows[0].Index;


            //    for (int i = index; i < Global.CurrentCountC - 1; i++)
            //    {
            //        Global.alltrainers[i] = Global.alltrainers[i + 1];
            //    }

            //    Global.CurrentCountC--;
            //    GymFileManager.SaveAllTrainers();
            //    RefreshGridView();
            //    MessageBox.Show("REMOVED");
            //}
            //else { MessageBox.Show("CHOOSE COASHً"); }
            //if (dataGridView1.CurrentRow != null)
            //{
            //    dataGridView1.CurrentRow.Cells["ColName"].Value = txtName.Text;
            //    dataGridView1.CurrentRow.Cells["ColAge"].Value = txtAge.Text;
            //    dataGridView1.CurrentRow.Cells["colPhone"].Value = txtPhone.Text;
            //}
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;


                for (int i = index; i < Global.CurrentCountC - 1; i++)
                {
                    Global.alltrainers[i] = Global.alltrainers[i + 1];
                }

                Global.CurrentCountC--;
                GymFileManager.SaveAllTrainers();
                RefreshGridView();
                MessageBox.Show("REMOVED");
            }
            else { MessageBox.Show("CHOOSE COASHً"); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new Details());
        }

        private void button4_Click(object sender, EventArgs e)
        {
           
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Coaches_Load(object sender, EventArgs e)
        {
            GymFileManager.LoadAllTrainers();
            RefreshGridView();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new OurTeam());
        }

        private void members_btn_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new AddForm(this.dashForm)); 
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new DashForm());
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var coach = Global.alltrainers[e.RowIndex];
                txtName.Text = coach.Name;
                txtAge.Text = coach.Age.ToString();
                txtPhone.Text = coach.Phone;
                txtExperience.Text = coach.Exp_years.ToString();
                cmbGenderCoach.Text = coach.Gender;
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
