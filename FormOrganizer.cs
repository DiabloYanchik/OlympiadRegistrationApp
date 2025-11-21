using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OlympiadRegistrationApp
{
    public partial class FormOrganizer : Form
    {
        public FormOrganizer()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(240, 248, 255); // AliceBlue
            this.Font = new Font("Segoe UI", 10F);
            this.ForeColor = Color.Navy;
        }

        private void FormOrganizer_Load(object sender, EventArgs e)
        {
            LoadReport(dgvByNomination, "vw_ParticipantsByNomination");
            LoadReport(dgvByInstitution, "vw_ParticipantsByInstitution");
            LoadReport(dgvSupervisors, "vw_Supervisors");
            LoadReport(dgvLessThan3, "vw_NominationsLessThan3");
        }

        private void LoadReport(DataGridView dgv, string viewName)
        {
            try
            {
                DataTable dt = DatabaseHelper.GetReport(viewName);
                dgv.DataSource = dt;

                // Авторазмер колонок
                dgv.AutoResizeColumns();
                dgv.Columns[1].HeaderText = "Количество участников";

                // Подсветка строк с малым количеством
                if (viewName == "vw_NominationsLessThan3")
                {
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightPink;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отчёта: " + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new FormLogin().Show();
        }

        private void btnRefreshReports_Click(object sender, EventArgs e)
        {
            FormOrganizer_Load(sender, e);
            MessageBox.Show("Отчёты обновлены!", "Готово");
        }
    }
}
