namespace ScottishGlenAssetTracking
{
    partial class MainForm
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
            this.navigationPanel = new System.Windows.Forms.Panel();
            this.employeesButton = new System.Windows.Forms.Button();
            this.assetsButton = new System.Windows.Forms.Button();
            this.dashboardButton = new System.Windows.Forms.Button();
            this.titleLabel = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.departmentsSummaryPanel = new System.Windows.Forms.Panel();
            this.totalDepartmentsLabel = new System.Windows.Forms.Label();
            this.departmentsCardTitleLabel = new System.Windows.Forms.Label();
            this.employeesSummaryPanel = new System.Windows.Forms.Panel();
            this.totalEmployeesLabel = new System.Windows.Forms.Label();
            this.employeesCardTitleLabel = new System.Windows.Forms.Label();
            this.assetsSummaryPanel = new System.Windows.Forms.Panel();
            this.totalAssetsLabel = new System.Windows.Forms.Label();
            this.assetsCardTitleLabel = new System.Windows.Forms.Label();
            this.dashboardInstructionLabel = new System.Windows.Forms.Label();
            this.dashboardHeadingLabel = new System.Windows.Forms.Label();
            this.navigationPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.departmentsSummaryPanel.SuspendLayout();
            this.employeesSummaryPanel.SuspendLayout();
            this.assetsSummaryPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // navigationPanel
            // 
            this.navigationPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.navigationPanel.Controls.Add(this.employeesButton);
            this.navigationPanel.Controls.Add(this.assetsButton);
            this.navigationPanel.Controls.Add(this.dashboardButton);
            this.navigationPanel.Controls.Add(this.titleLabel);
            this.navigationPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.navigationPanel.Location = new System.Drawing.Point(0, 0);
            this.navigationPanel.MaximumSize = new System.Drawing.Size(220, 0);
            this.navigationPanel.MinimumSize = new System.Drawing.Size(220, 0);
            this.navigationPanel.Name = "navigationPanel";
            this.navigationPanel.Padding = new System.Windows.Forms.Padding(10, 20, 10, 10);
            this.navigationPanel.Size = new System.Drawing.Size(220, 563);
            this.navigationPanel.TabIndex = 0;
            // 
            // employeesButton
            // 
            this.employeesButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.employeesButton.FlatAppearance.BorderSize = 0;
            this.employeesButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.employeesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.employeesButton.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeesButton.ForeColor = System.Drawing.Color.White;
            this.employeesButton.Location = new System.Drawing.Point(10, 180);
            this.employeesButton.MaximumSize = new System.Drawing.Size(200, 50);
            this.employeesButton.MinimumSize = new System.Drawing.Size(200, 50);
            this.employeesButton.Name = "employeesButton";
            this.employeesButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.employeesButton.Size = new System.Drawing.Size(200, 50);
            this.employeesButton.TabIndex = 4;
            this.employeesButton.Text = "Employees";
            this.employeesButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.employeesButton.UseVisualStyleBackColor = true;
            this.employeesButton.Click += new System.EventHandler(this.employeesButton_Click);
            // 
            // assetsButton
            // 
            this.assetsButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.assetsButton.FlatAppearance.BorderSize = 0;
            this.assetsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.assetsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.assetsButton.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetsButton.ForeColor = System.Drawing.Color.White;
            this.assetsButton.Location = new System.Drawing.Point(10, 130);
            this.assetsButton.MaximumSize = new System.Drawing.Size(200, 50);
            this.assetsButton.MinimumSize = new System.Drawing.Size(200, 50);
            this.assetsButton.Name = "assetsButton";
            this.assetsButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.assetsButton.Size = new System.Drawing.Size(200, 50);
            this.assetsButton.TabIndex = 3;
            this.assetsButton.Text = " Assets";
            this.assetsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.assetsButton.UseVisualStyleBackColor = true;
            this.assetsButton.Click += new System.EventHandler(this.assetsButton_Click);
            // 
            // dashboardButton
            // 
            this.dashboardButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.dashboardButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboardButton.ForeColor = System.Drawing.Color.White;
            this.dashboardButton.Location = new System.Drawing.Point(10, 80);
            this.dashboardButton.MaximumSize = new System.Drawing.Size(200, 50);
            this.dashboardButton.MinimumSize = new System.Drawing.Size(200, 50);
            this.dashboardButton.Name = "dashboardButton";
            this.dashboardButton.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.dashboardButton.Size = new System.Drawing.Size(200, 50);
            this.dashboardButton.TabIndex = 2;
            this.dashboardButton.Text = "Dashboard";
            this.dashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dashboardButton.UseVisualStyleBackColor = true;
            this.dashboardButton.Click += new System.EventHandler(this.dashboardButton_Click);
            // 
            // titleLabel
            // 
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(10, 20);
            this.titleLabel.MaximumSize = new System.Drawing.Size(0, 60);
            this.titleLabel.MinimumSize = new System.Drawing.Size(0, 60);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(200, 60);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "ScottishGlen";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.contentPanel.Controls.Add(this.departmentsSummaryPanel);
            this.contentPanel.Controls.Add(this.employeesSummaryPanel);
            this.contentPanel.Controls.Add(this.assetsSummaryPanel);
            this.contentPanel.Controls.Add(this.dashboardInstructionLabel);
            this.contentPanel.Controls.Add(this.dashboardHeadingLabel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(220, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.contentPanel.Size = new System.Drawing.Size(1046, 563);
            this.contentPanel.TabIndex = 1;
            // 
            // departmentsSummaryPanel
            // 
            this.departmentsSummaryPanel.BackColor = System.Drawing.Color.White;
            this.departmentsSummaryPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.departmentsSummaryPanel.Controls.Add(this.totalDepartmentsLabel);
            this.departmentsSummaryPanel.Controls.Add(this.departmentsCardTitleLabel);
            this.departmentsSummaryPanel.Location = new System.Drawing.Point(605, 120);
            this.departmentsSummaryPanel.MaximumSize = new System.Drawing.Size(260, 130);
            this.departmentsSummaryPanel.MinimumSize = new System.Drawing.Size(260, 130);
            this.departmentsSummaryPanel.Name = "departmentsSummaryPanel";
            this.departmentsSummaryPanel.Size = new System.Drawing.Size(260, 130);
            this.departmentsSummaryPanel.TabIndex = 3;
            // 
            // totalDepartmentsLabel
            // 
            this.totalDepartmentsLabel.AutoSize = true;
            this.totalDepartmentsLabel.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalDepartmentsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.totalDepartmentsLabel.Location = new System.Drawing.Point(20, 55);
            this.totalDepartmentsLabel.Name = "totalDepartmentsLabel";
            this.totalDepartmentsLabel.Size = new System.Drawing.Size(43, 50);
            this.totalDepartmentsLabel.TabIndex = 1;
            this.totalDepartmentsLabel.Text = "5";
            // 
            // departmentsCardTitleLabel
            // 
            this.departmentsCardTitleLabel.AutoSize = true;
            this.departmentsCardTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.departmentsCardTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.departmentsCardTitleLabel.Location = new System.Drawing.Point(20, 20);
            this.departmentsCardTitleLabel.Name = "departmentsCardTitleLabel";
            this.departmentsCardTitleLabel.Size = new System.Drawing.Size(109, 21);
            this.departmentsCardTitleLabel.TabIndex = 0;
            this.departmentsCardTitleLabel.Text = "Departments";
            // 
            // employeesSummaryPanel
            // 
            this.employeesSummaryPanel.BackColor = System.Drawing.Color.White;
            this.employeesSummaryPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.employeesSummaryPanel.Controls.Add(this.totalEmployeesLabel);
            this.employeesSummaryPanel.Controls.Add(this.employeesCardTitleLabel);
            this.employeesSummaryPanel.Location = new System.Drawing.Point(320, 120);
            this.employeesSummaryPanel.MaximumSize = new System.Drawing.Size(260, 130);
            this.employeesSummaryPanel.MinimumSize = new System.Drawing.Size(260, 130);
            this.employeesSummaryPanel.Name = "employeesSummaryPanel";
            this.employeesSummaryPanel.Size = new System.Drawing.Size(260, 130);
            this.employeesSummaryPanel.TabIndex = 3;
            // 
            // totalEmployeesLabel
            // 
            this.totalEmployeesLabel.AutoSize = true;
            this.totalEmployeesLabel.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalEmployeesLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.totalEmployeesLabel.Location = new System.Drawing.Point(20, 55);
            this.totalEmployeesLabel.Name = "totalEmployeesLabel";
            this.totalEmployeesLabel.Size = new System.Drawing.Size(43, 50);
            this.totalEmployeesLabel.TabIndex = 1;
            this.totalEmployeesLabel.Text = "0";
            // 
            // employeesCardTitleLabel
            // 
            this.employeesCardTitleLabel.AutoSize = true;
            this.employeesCardTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeesCardTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.employeesCardTitleLabel.Location = new System.Drawing.Point(20, 20);
            this.employeesCardTitleLabel.Name = "employeesCardTitleLabel";
            this.employeesCardTitleLabel.Size = new System.Drawing.Size(135, 21);
            this.employeesCardTitleLabel.TabIndex = 0;
            this.employeesCardTitleLabel.Text = "Total Employees";
            // 
            // assetsSummaryPanel
            // 
            this.assetsSummaryPanel.BackColor = System.Drawing.Color.White;
            this.assetsSummaryPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.assetsSummaryPanel.Controls.Add(this.totalAssetsLabel);
            this.assetsSummaryPanel.Controls.Add(this.assetsCardTitleLabel);
            this.assetsSummaryPanel.Location = new System.Drawing.Point(35, 120);
            this.assetsSummaryPanel.MaximumSize = new System.Drawing.Size(260, 130);
            this.assetsSummaryPanel.MinimumSize = new System.Drawing.Size(260, 130);
            this.assetsSummaryPanel.Name = "assetsSummaryPanel";
            this.assetsSummaryPanel.Size = new System.Drawing.Size(260, 130);
            this.assetsSummaryPanel.TabIndex = 2;
            // 
            // totalAssetsLabel
            // 
            this.totalAssetsLabel.AutoSize = true;
            this.totalAssetsLabel.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalAssetsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.totalAssetsLabel.Location = new System.Drawing.Point(20, 55);
            this.totalAssetsLabel.Name = "totalAssetsLabel";
            this.totalAssetsLabel.Size = new System.Drawing.Size(43, 50);
            this.totalAssetsLabel.TabIndex = 1;
            this.totalAssetsLabel.Text = "0";
            // 
            // assetsCardTitleLabel
            // 
            this.assetsCardTitleLabel.AutoSize = true;
            this.assetsCardTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetsCardTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.assetsCardTitleLabel.Location = new System.Drawing.Point(20, 20);
            this.assetsCardTitleLabel.Name = "assetsCardTitleLabel";
            this.assetsCardTitleLabel.Size = new System.Drawing.Size(99, 21);
            this.assetsCardTitleLabel.TabIndex = 0;
            this.assetsCardTitleLabel.Text = "Total Assets";
            // 
            // dashboardInstructionLabel
            // 
            this.dashboardInstructionLabel.AutoSize = true;
            this.dashboardInstructionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboardInstructionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.dashboardInstructionLabel.Location = new System.Drawing.Point(34, 75);
            this.dashboardInstructionLabel.Name = "dashboardInstructionLabel";
            this.dashboardInstructionLabel.Size = new System.Drawing.Size(465, 20);
            this.dashboardInstructionLabel.TabIndex = 1;
            this.dashboardInstructionLabel.Text = "Use the navigation menu to manage company assets and employees.";
            // 
            // dashboardHeadingLabel
            // 
            this.dashboardHeadingLabel.AutoSize = true;
            this.dashboardHeadingLabel.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dashboardHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.dashboardHeadingLabel.Location = new System.Drawing.Point(30, 25);
            this.dashboardHeadingLabel.Name = "dashboardHeadingLabel";
            this.dashboardHeadingLabel.Size = new System.Drawing.Size(166, 40);
            this.dashboardHeadingLabel.TabIndex = 0;
            this.dashboardHeadingLabel.Text = "Dashboard";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1266, 563);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.navigationPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ScottishGlen Asset Tracking System";
            this.navigationPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.departmentsSummaryPanel.ResumeLayout(false);
            this.departmentsSummaryPanel.PerformLayout();
            this.employeesSummaryPanel.ResumeLayout(false);
            this.employeesSummaryPanel.PerformLayout();
            this.assetsSummaryPanel.ResumeLayout(false);
            this.assetsSummaryPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel navigationPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button dashboardButton;
        private System.Windows.Forms.Button assetsButton;
        private System.Windows.Forms.Button employeesButton;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Label dashboardInstructionLabel;
        private System.Windows.Forms.Label dashboardHeadingLabel;
        private System.Windows.Forms.Panel assetsSummaryPanel;
        private System.Windows.Forms.Label totalAssetsLabel;
        private System.Windows.Forms.Label assetsCardTitleLabel;
        private System.Windows.Forms.Panel employeesSummaryPanel;
        private System.Windows.Forms.Label totalEmployeesLabel;
        private System.Windows.Forms.Label employeesCardTitleLabel;
        private System.Windows.Forms.Panel departmentsSummaryPanel;
        private System.Windows.Forms.Label totalDepartmentsLabel;
        private System.Windows.Forms.Label departmentsCardTitleLabel;
    }
}

