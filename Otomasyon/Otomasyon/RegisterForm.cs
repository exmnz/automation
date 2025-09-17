using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Otomasyon
{
    public partial class RegisterForm : Form
    {
        
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void singup_loginBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void singup_btn_Click(object sender, EventArgs e)
        {
            try
            {
                User myUser = new User
                {
                    username = singup_username.Text,
                    password = singup_password.Text,
                };
                BusinessLogic businessLogic = new BusinessLogic();
                businessLogic.Add_User(myUser); 
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void signup_showPass_CheckedChanged(object sender, EventArgs e)
        {
            singup_password.PasswordChar = signup_showPass.Checked ? '\0' : '*';
        }
    }
}
