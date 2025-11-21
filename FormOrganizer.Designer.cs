namespace OlympiadRegistrationApp
{
    partial class FormOrganizer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabByNomination = new System.Windows.Forms.TabPage();
            this.dgvByNomination = new System.Windows.Forms.DataGridView();
            this.tabByInstitution = new System.Windows.Forms.TabPage();
            this.dgvByInstitution = new System.Windows.Forms.DataGridView();
            this.tabSupervisors = new System.Windows.Forms.TabPage();
            this.dgvSupervisors = new System.Windows.Forms.DataGridView();
            this.tabLessThan3 = new System.Windows.Forms.TabPage();
            this.dgvLessThan3 = new System.Windows.Forms.DataGridView();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnRefreshReports = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabByNomination.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvByNomination)).BeginInit();
            this.tabByInstitution.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvByInstitution)).BeginInit();
            this.tabSupervisors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupervisors)).BeginInit();
            this.tabLessThan3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLessThan3)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabByNomination);
            this.tabControl1.Controls.Add(this.tabByInstitution);
            this.tabControl1.Controls.Add(this.tabSupervisors);
            this.tabControl1.Controls.Add(this.tabLessThan3);
            this.tabControl1.Location = new System.Drawing.Point(49, 35);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(680, 373);
            this.tabControl1.TabIndex = 0;
            // 
            // tabByNomination
            // 
            this.tabByNomination.Controls.Add(this.dgvByNomination);
            this.tabByNomination.Location = new System.Drawing.Point(4, 22);
            this.tabByNomination.Name = "tabByNomination";
            this.tabByNomination.Padding = new System.Windows.Forms.Padding(3);
            this.tabByNomination.Size = new System.Drawing.Size(672, 347);
            this.tabByNomination.TabIndex = 0;
            this.tabByNomination.Text = "По номинациям";
            this.tabByNomination.UseVisualStyleBackColor = true;
            // 
            // dgvByNomination
            // 
            this.dgvByNomination.AllowUserToAddRows = false;
            this.dgvByNomination.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvByNomination.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvByNomination.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvByNomination.Location = new System.Drawing.Point(3, 3);
            this.dgvByNomination.Name = "dgvByNomination";
            this.dgvByNomination.ReadOnly = true;
            this.dgvByNomination.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvByNomination.Size = new System.Drawing.Size(666, 341);
            this.dgvByNomination.TabIndex = 0;
            // 
            // tabByInstitution
            // 
            this.tabByInstitution.Controls.Add(this.dgvByInstitution);
            this.tabByInstitution.Location = new System.Drawing.Point(4, 22);
            this.tabByInstitution.Name = "tabByInstitution";
            this.tabByInstitution.Padding = new System.Windows.Forms.Padding(3);
            this.tabByInstitution.Size = new System.Drawing.Size(672, 347);
            this.tabByInstitution.TabIndex = 1;
            this.tabByInstitution.Text = "По учреждениям";
            this.tabByInstitution.UseVisualStyleBackColor = true;
            // 
            // dgvByInstitution
            // 
            this.dgvByInstitution.AllowUserToAddRows = false;
            this.dgvByInstitution.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvByInstitution.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvByInstitution.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvByInstitution.Location = new System.Drawing.Point(3, 3);
            this.dgvByInstitution.Name = "dgvByInstitution";
            this.dgvByInstitution.ReadOnly = true;
            this.dgvByInstitution.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvByInstitution.Size = new System.Drawing.Size(666, 341);
            this.dgvByInstitution.TabIndex = 0;
            // 
            // tabSupervisors
            // 
            this.tabSupervisors.Controls.Add(this.dgvSupervisors);
            this.tabSupervisors.Location = new System.Drawing.Point(4, 22);
            this.tabSupervisors.Name = "tabSupervisors";
            this.tabSupervisors.Size = new System.Drawing.Size(672, 347);
            this.tabSupervisors.TabIndex = 2;
            this.tabSupervisors.Text = "Руководители";
            this.tabSupervisors.UseVisualStyleBackColor = true;
            // 
            // dgvSupervisors
            // 
            this.dgvSupervisors.AllowUserToAddRows = false;
            this.dgvSupervisors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSupervisors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSupervisors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSupervisors.Location = new System.Drawing.Point(0, 0);
            this.dgvSupervisors.Name = "dgvSupervisors";
            this.dgvSupervisors.ReadOnly = true;
            this.dgvSupervisors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSupervisors.Size = new System.Drawing.Size(672, 347);
            this.dgvSupervisors.TabIndex = 0;
            // 
            // tabLessThan3
            // 
            this.tabLessThan3.Controls.Add(this.dgvLessThan3);
            this.tabLessThan3.Location = new System.Drawing.Point(4, 22);
            this.tabLessThan3.Name = "tabLessThan3";
            this.tabLessThan3.Size = new System.Drawing.Size(672, 347);
            this.tabLessThan3.TabIndex = 3;
            this.tabLessThan3.Text = "Мало участников";
            this.tabLessThan3.UseVisualStyleBackColor = true;
            // 
            // dgvLessThan3
            // 
            this.dgvLessThan3.AllowUserToAddRows = false;
            this.dgvLessThan3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLessThan3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLessThan3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLessThan3.Location = new System.Drawing.Point(0, 0);
            this.dgvLessThan3.Name = "dgvLessThan3";
            this.dgvLessThan3.ReadOnly = true;
            this.dgvLessThan3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLessThan3.Size = new System.Drawing.Size(672, 347);
            this.dgvLessThan3.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(662, 415);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 23);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "выйти";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnRefreshReports
            // 
            this.btnRefreshReports.Location = new System.Drawing.Point(132, 415);
            this.btnRefreshReports.Name = "btnRefreshReports";
            this.btnRefreshReports.Size = new System.Drawing.Size(75, 23);
            this.btnRefreshReports.TabIndex = 2;
            this.btnRefreshReports.Text = "Обновить отчёты";
            this.btnRefreshReports.UseVisualStyleBackColor = true;
            this.btnRefreshReports.Click += new System.EventHandler(this.btnRefreshReports_Click);
            // 
            // FormOrganizer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRefreshReports);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormOrganizer";
            this.Text = "FormOrganizer";
            this.Load += new System.EventHandler(this.FormOrganizer_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabByNomination.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvByNomination)).EndInit();
            this.tabByInstitution.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvByInstitution)).EndInit();
            this.tabSupervisors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupervisors)).EndInit();
            this.tabLessThan3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLessThan3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabByNomination;
        private System.Windows.Forms.TabPage tabByInstitution;
        private System.Windows.Forms.TabPage tabSupervisors;
        private System.Windows.Forms.TabPage tabLessThan3;
        private System.Windows.Forms.DataGridView dgvByNomination;
        private System.Windows.Forms.DataGridView dgvByInstitution;
        private System.Windows.Forms.DataGridView dgvSupervisors;
        private System.Windows.Forms.DataGridView dgvLessThan3;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnRefreshReports;
    }
}