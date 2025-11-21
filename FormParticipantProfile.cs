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
    public partial class FormParticipantProfile : Form
    {
        public FormParticipantProfile()
        {
            InitializeComponent();
            this.Text = "Личный кабинет участника";
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        public string CurrentLogin { get; set; }
        private void FormParticipantProfile_Load(object sender, EventArgs e)
        {
            var user = DatabaseHelper.GetCurrentUserData(CurrentLogin);
            if (user != null)
            {
                txtLastName.Text = user["LastName"].ToString();
                txtFirstName.Text = user["FirstName"].ToString();
                txtMiddleName.Text = user["MiddleName"].ToString();
                txtInstitution.Text = user["InstitutionName"].ToString();
                txtSupervisor.Text = user["Supervisor"].ToString();
                txtNomination.Text = user["NominationName"].ToString();
                txtPhone.Text = user["Phone"].ToString();
                txtEmail.Text = user["Email"].ToString();
                txtLogin.Text = user["Login"].ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE Participants SET Phone = @phone, Email = @email WHERE Login = @login";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@login", CurrentLogin);
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Данные обновлены!", "Успех");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new FormLogin().Show();
        }
    }
}
