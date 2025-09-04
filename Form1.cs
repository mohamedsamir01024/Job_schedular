using Job_schedular.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Job_schedular
{
    public partial class MainPage : Form
    {
       
        public MainPage()
        {
            InitializeComponent();
        }

        private void MainPage_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {


        }

        private void clickBtn_Click(object sender, EventArgs e)
        {
            inputPage inputForm = new inputPage();
            inputForm.Show();
            this.Hide();
        }

        private void pnum_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void pronum_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(pronum.Text, out int parsedValue))
            {
                SharedData.SharedPnum = parsedValue;
            }
            else
            {
                MessageBox.Show("Please enter a valid integer only");
            }

        }
    }
    public static class SharedData
    {
       public static int SharedPnum {  get; set; }
        public static string method { get; set; }
       
    }
}
