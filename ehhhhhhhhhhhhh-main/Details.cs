using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Details : Form

    {
        DashForm dashForm;
        public Details(object[] privateData)
        {
            InitializeComponent();
            this.dataGridViewDetails.Rows.Add(privateData);
        }
        public Details()
        {
            InitializeComponent();
            
        }
        
        int selectedIndex = -1;
        public void RefreshGridView()
        {

            dataGridViewDetails.Rows.Clear();


            for (int i = 0; i < Global.CurrentCountM; i++)
            {

                var member = Global.allMembers[i];


                //نعدل في جريدفيو زيهم
                dataGridViewDetails.Rows.Add(
                    member.Name,           // العمود الأول
                    member.Age,            // العمود الثاني
                    member.Phone,          // العمود الثالث
                    member.Gender,         // العمود الرابع
                    member.Plan,           // العمود الخامس
                    member.Traintype       // العمود السادس
                );
            }
        }


        private void Details_Load(object sender, EventArgs e)
        {
            GymFileManager.LoadAllMembers();
            RefreshGridView();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

            string searchValue = txtName.Text.ToLower();

            foreach (DataGridViewRow row in dataGridViewDetails.Rows)
            {
                if (row.Cells["colName"].Value != null)
                {
                    if (row.Cells["colName"].Value.ToString().ToLower().Contains(searchValue))
                        row.Visible = true;
                    else
                        row.Visible = false;
                }
                else
                {
                    MessageBox.Show("Enter Name!");
                }
            }
        }

        private void dataGridViewDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridViewDetails.SelectedRows.Count > 0)
            {

                int index = dataGridViewDetails.SelectedRows[0].Index;


                for (int i = index; i < Global.CurrentCountM - 1; i++)
                {
                    Global.allMembers[i] = Global.allMembers[i + 1];
                }

                Global.CurrentCountM--;
                GymFileManager.SaveAllMembers();
                RefreshGridView();
                MessageBox.Show("Removed");
            }

            if (dataGridViewDetails.CurrentRow != null)
            {
                dataGridViewDetails.Rows.Remove(dataGridViewDetails.CurrentRow);
            }
            else
            {
                MessageBox.Show("Please select a row to delete!");
            }
        }
        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtEdit.Text = dataGridViewDetails.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtEdit.Text = dataGridViewDetails.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtEdit.Text = dataGridViewDetails.Rows[e.RowIndex].Cells[2].Value.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //if (selectedIndex != -1)
            //{
            //    members[selectedIndex] = new Members(
            //        cmbPlan.Text,
            //        int.Parse(txtWeight.Text),
            //        0, 0, "", "", "",
            //        txtName.Text,
            //        int.Parse(txtAge.Text),
            //        int.Parse(txtPhone.Text),
            //        "Male"
            //    );

            //    fileManager.SaveMembers(members);

            //    RefreshData();

            //    MessageBox.Show("Updated!"); //Do not REMOVE!!
            //}
            if (selectedIndex == -1)
            {
                MessageBox.Show("Select member first!");
                return;
            }

           

            //members[selectedIndex] = new Members(
            //         strplan: cmbPlan.Text, strweight: int.Parse(txtWeight.Text), strdweight:,strheight:,strhealthprom:,traintype:, txtName.Text,
            //        int.Parse(txtWeight.Text),
            //        int.Parse(txtDWeight.Text),
            //        int.Parse(txtHeight.Text),
            //        txtHealthProb.Text,
            //        cmbTraintype.Text,
            //        txtName.Text,

            //        int.Parse(txtAge.Text),
            //        txtPhone.Text,
            //        cmbGenderMmeber.Text
                    

            //);

            

            MessageBox.Show("Updated!");
            if (dataGridViewDetails.CurrentRow == null)
            {
                MessageBox.Show("Choose row first");
                return;
            }

            
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("choose column first");
                return;
            }

            
            string columnName = comboBox1.SelectedItem.ToString();

            
            int columnIndex = comboBox1.SelectedIndex;

            dataGridViewDetails.CurrentRow.Cells[columnIndex].Value = txtEdit.Text;

            
            MessageBox.Show("Changed succesfully");
            if (dataGridViewDetails.CurrentRow != null)
            {
                int index = dataGridViewDetails.CurrentRow.Index;

                //Members [index] = new Members(
                //    cmbPlan.Text,
                //    int.Parse(txtWeight.Text),
                //    0, 0, "", "", "",
                //    txtName.Text,
                //    int.Parse(txtAge.Text),
                //    int.Parse(txtPhone.Text),
                //    cmbGender.Text
                //);

                //File_mangement.SaveMembers(Members);//Do not Remove!!

                //RefreshData();

                MessageBox.Show("Updated!");
            }
        }

        private void members_btn_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new AddForm(this.dashForm)); 
        }

        private void button7_Click(object sender, EventArgs e)
        {

        //    string searchValue = txtName.Text.ToLower();

        //    foreach (DataGridViewRow row in dataGridViewDetails.Rows)
        //    {
        //        if (row.Cells["colName"].Value != null)
        //        {
        //            if (row.Cells["colName"].Value.ToString().ToLower().Contains(searchValue))
        //                row.Visible = true;
        //            else
        //                row.Visible = false;
        //        }
        //        else
        //        {
        //            MessageBox.Show("Enter Name!");
        //        }
        //    }

        //    string searchAge = txtAge.Text.ToLower();

        //    foreach (DataGridViewRow row in dataGridViewDetails.Rows)
        //    {
        //        if (row.Cells["colName"].Value != null)
        //        {
        //            if (row.Cells["colName"].Value.ToString().ToLower().Contains(searchAge))
        //                row.Visible = true;
        //            else
        //                row.Visible = false;
        //        }
        //        else
        //        {
        //            MessageBox.Show("Enter Name!");
        //        }
        //    }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new Coaches());
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new OurTeam());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            DashForm.NavigateTo(this, new DashForm());
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {

        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
