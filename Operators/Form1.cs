using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Operators
{
    public partial class btnCalculate2 : Form
    {
        public btnCalculate2()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int a;
            int b;

            a = Convert.ToInt32(txtFirstNum.Text);
            b = Convert.ToInt32(txtSecondNum.Text);

            txtResult.Text = Convert.ToString(a != b);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool a;
            bool b; 

            a = Convert.ToBoolean(txtFirstValue.Text);
            b = Convert.ToBoolean(txtSecondValue.Text);

            txtResult2.Text = Convert.ToString(!(a && b));
        }
    }
}
