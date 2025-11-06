using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoteryPicker
{
    public partial class Form1 : Form
    {
        // max should be 50 so numbers range from 1 to 49
        int max = 50;
        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int num1, num2, num3, num4, num5, num6;

            // pick number 1
            num1 = rand.Next(1, max);

            // pick number 2
            num2 = rand.Next(1, max);
            while (num2 == num1)
            {
                num2 = rand.Next(1, max);
            }

            // pick number 3
            num3 = rand.Next(1, max);
            while (num3 == num1 || num3 == num2)
            {
                num3 = rand.Next(1, max);
            }

            // pick number 4
            num4 = rand.Next(1, max);
            while (num4 == num1 || num4 == num2 || num4 == num3)
            {
                num4 = rand.Next(1, max);
            }

            // pick number 5
            num5 = rand.Next(1, max);
            while (num5 == num1 || num5 == num2 || num5 == num3 || num5 == num4)
            {
                num5 = rand.Next(1, max);
            }

            // pick number 6
            num6 = rand.Next(1, max);
            while (num6 == num1 || num6 == num2 || num6 == num3 || num6 == num4 || num6 == num5)
            {
                num6 = rand.Next(1, max);
            }

            // Display 
            lblOutput.Text = $"{num1}  {num2}  {num3}  {num4}  {num5}  {num6}";
        }
    }
}
