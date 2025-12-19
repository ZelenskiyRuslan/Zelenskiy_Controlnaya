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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        Model1 model = new Model1();
        private void Form4_Load(object sender, EventArgs e)
        {
            tenantsDataGridView.DataSource = model.Tenants.ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}
