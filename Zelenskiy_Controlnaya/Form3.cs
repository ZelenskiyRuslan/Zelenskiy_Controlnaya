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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        Model1 model = new Model1();
        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
            this.Hide();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            mallDataGridView.DataSource = model.Mall.ToList();
        }
    }
}
