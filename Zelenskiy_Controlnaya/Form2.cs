using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Zelenskiy_Controlnaya.ModelEF;

namespace Zelenskiy_Controlnaya
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        Workers worker;
        private Form form2 = null;

        private void MoveToForm()
        {
            form2.Show();
            this.Hide();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            worker = Settings.worker;

            label3.Text = $"{worker.First_Name} {worker.Second_Name} {worker.Middle_Name}";
            label2.Text = worker.Role;

            switch (worker.Role)
            {
                case "Администратор":
                    button1.Text = "Показать Арендаторов";
                    form2 = new Form4();
                    break;
                case "Менеджер А":
                case "Менеджер С":
                    button1.Text = "Показать ТЦ";
                    form2 = new Form3();
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MoveToForm();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Settings.worker = null;
            form2 = new Form1();
            MoveToForm();
        }
    }
}
