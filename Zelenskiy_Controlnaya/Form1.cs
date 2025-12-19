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
using Zelenskiy_Controlnaya.Properties;

namespace Zelenskiy_Controlnaya
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Model1 model = new Model1();

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            Workers worker = model.Workers.ToList().FirstOrDefault(x =>
                              x.Login == textBox1.Text &&
                              x.Password == textBox2.Text);


            if (worker != null)
            {
                if (worker.Role == "Удален")
                {
                    MessageBox.Show("Пользователь удален!");
                    return;
                }
                Settings.worker = worker;

                Form2 form = new Form2();
                form.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Логин или пароль неверны!");
            }

        }
    }
}
