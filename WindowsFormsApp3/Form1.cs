using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            
            if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username and Password are required.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a Username.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a Password.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            MessageBox.Show("Login Successful!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form2 nextForm = new Form2();
            nextForm.Show();
            this.Hide();
        }


        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }
    }
    }
