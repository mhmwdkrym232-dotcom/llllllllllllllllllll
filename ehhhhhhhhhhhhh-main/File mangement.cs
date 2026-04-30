using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace WindowsFormsApp1
{
    public static class GymFileManager
    {

        private static string membersFile = "members.txt";
        private static string trainersFile = "coshes.txt";


        public static void SaveAllMembers()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(membersFile, false))
                {
                    for (int i = 0; i < Global.CurrentCountM; i++)
                    {
                        sw.WriteLine(Global.allMembers[i].ToFileLine());
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error saving members: " + ex.Message); }
        }

        public static void LoadAllMembers()
        {
            if (!File.Exists(membersFile)) return;
            try
            {
                string[] lines = File.ReadAllLines(membersFile);
                Global.CurrentCountM = 0;
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] d = line.Split(',');

                    Members m = new Members(d[0], int.Parse(d[1]), d[2], d[3], d[4], int.Parse(d[5]), int.Parse(d[6]), int.Parse(d[7]), d[8], d[9], DateTime.Parse(d[10]), d[11]);
                    Global.allMembers[Global.CurrentCountM++] = m;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error: " + ex.Message);
            }
        }

        //  Trainers


        public static void SaveAllTrainers()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(trainersFile, false))
                {
                    for (int i = 0; i < Global.CurrentCountC; i++)
                    {
                        if (Global.alltrainers[i] != null)
                        {
                            sw.WriteLine(Global.alltrainers[i].ToFileLine());
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error saving trainers: " + ex.Message); }
        }

        public static void LoadAllTrainers()
        {
            if (!File.Exists(trainersFile)) return;
            try
            {
                string[] lines = File.ReadAllLines(trainersFile);
                Global.CurrentCountC = 0;
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] d = line.Split(',');

                    Trainers t = new Trainers(d[0], int.Parse(d[1]), d[2], d[3], int.Parse(d[4]), int.Parse(d[5]));
                    Global.alltrainers[Global.CurrentCountC++] = t;
                }
            }


            catch (Exception ex)
            {

                MessageBox.Show("Error: " + ex.Message);
            }
        }
            public static void SaveBalance()
            {

               File.WriteAllText("balance.txt", Person.TotalBalance.ToString());
            }

        public static void LoadBalance()
        {

            if (File.Exists("balance.txt"))
            {
                string val = File.ReadAllText("balance.txt");
                if (decimal.TryParse(val, out decimal res))
                {
                    Person.TotalBalance = res;
                }
            }
        }
    }
}

