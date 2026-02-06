using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prakt11_1_Turchanova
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
                string result = string.Format($"Студент: {stud.name}  \nрост: {stud.rost} \nвес: {stud.ves}" );
                stud.SetEat(stud.edd);
                result += string.Format($"\nвес после еды: {stud.GetVes():F2} \nрост: {stud.rost:F2}");

                MessageBox.Show(result);
            }
            catch
            {
                Console.WriteLine("Ошибка");
            }
        }
    }
}
