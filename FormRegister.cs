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
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FormRegister_Load(object sender, EventArgs e)
        {
            try
            {
                // === ПРОВЕРКА ПОДКЛЮЧЕНИЯ ===
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    MessageBox.Show("Подключение к БД: УСПЕШНО!", "Отладка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // === ЗАГРУЗКА УЧРЕЖДЕНИЙ ===
                DataTable institutions = DatabaseHelper.GetInstitutions();
                MessageBox.Show($"Учреждений загружено: {institutions.Rows.Count}", "Отладка");

                if (institutions.Rows.Count == 0)
                {
                    MessageBox.Show("В таблице EducationalInstitutions нет данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                cmbInstitution.DataSource = institutions;
                cmbInstitution.DisplayMember = "InstitutionName";
                cmbInstitution.ValueMember = "InstitutionID";

                // === ЗАГРУЗКА НОМИНАЦИЙ ===
                DataTable nominations = DatabaseHelper.GetNominations();
                MessageBox.Show($"Номинаций загружено: {nominations.Rows.Count}", "Отладка");

                if (nominations.Rows.Count == 0)
                {
                    MessageBox.Show("В таблице Nominations нет данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                cmbNomination.DataSource = nominations;
                cmbNomination.DisplayMember = "NominationName";
                cmbNomination.ValueMember = "NominationID";

                // Сбрасываем выбор
                cmbInstitution.SelectedIndex = -1;
                cmbNomination.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ОШИБКА ЗАГРУЗКИ:\n" + ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // валидация
            if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Заполните обязательные поля!", "Ошибка");
                return;
            }

            // === ПРОВЕРКА ComboBox ===
            if (cmbInstitution.SelectedValue == null)
            {
                MessageBox.Show("Выберите образовательное учреждение!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbNomination.SelectedValue == null)
            {
                MessageBox.Show("Выберите номинацию!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // === БЕЗОПАСНОЕ ПРЕОБРАЗОВАНИЕ ===
            int institutionId = Convert.ToInt32(cmbInstitution.SelectedValue);
            int nominationId = Convert.ToInt32(cmbNomination.SelectedValue);

            bool success = DatabaseHelper.RegisterParticipant(
                txtLastName.Text.Trim(),
                txtFirstName.Text.Trim(),
                txtMiddleName.Text.Trim(),
                (int)cmbInstitution.SelectedValue,
                txtSupervisor.Text.Trim(),
                (int)cmbNomination.SelectedValue,
                txtPhone.Text.Trim(),
                txtEmail.Text.Trim(),
                txtLogin.Text.Trim(),
                txtPassword.Text
            );

            if (success)
            {
                MessageBox.Show("Регистрация успешна!", "Успех");
                this.Close();
            }
            else
            {
                MessageBox.Show("Логин уже занят!", "Ошибка");
            }
        }
    }
}
