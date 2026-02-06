using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_work
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Student stud = new Student();
                stud.name = textBox1.Text;
                stud.rost = (double)numericUpDown1.Value;
                stud.ves = (double)numericUpDown2.Value;
                stud.edd = (double)numericUpDown3.Value;
                string result = string.Format("Студент: {0} \nрост: {1} \nвес: {2}", stud.name, stud.rost, stud.ves);
                stud.SetEat(stud.edd);
                label5.Text = stud.GetVes().ToString();
                result += string.Format("\nВес после еды: {0:F2} \nРост: {1:F2}", stud.GetVes(), stud.rost);
                MessageBox.Show(result);
            }
            catch
            {
                Console.WriteLine("Неверный формат данных");
            }
        }
    }
}
