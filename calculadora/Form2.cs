using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculadora
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n1 = int.Parse(textnum1.Text);
            int n2 = int.Parse(textnum2.Text);
            int n3 = int.Parse(textnum3.Text);
            int suma = n1 + n2;
            MessageBox.Show("El resultado de la resta es " + suma);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int n1 = int.Parse(textnum1.text);
            int n2 = int.Parse(textnum2.text);
            int n3 = int.Parse(textnum3.text);
            int resta = n1 - n2;
            MessageBox.Show("el resultado de la resta es " + resta);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            float n1 = float.Parse(textnum1.text);
            float n2 = float.Parse(textnum2.text);
            float n3 = float.Parse(textnum3.text);
        }
    }
}
