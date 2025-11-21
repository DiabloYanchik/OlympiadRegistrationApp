using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OlympiadRegistrationApp
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            
            //version 2
            if (DatabaseHelper.Login(login, password))
            {
                if (DatabaseHelper.IsUserOrganizer(login))
                {
                    new FormOrganizer().Show();
                }
                else
                {
                    var profile = new FormParticipantProfile();
                    profile.CurrentLogin = login;
                    profile.Show();
                }
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка");
            }
            //
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            new FormRegister().ShowDialog();
        }
    }
}
