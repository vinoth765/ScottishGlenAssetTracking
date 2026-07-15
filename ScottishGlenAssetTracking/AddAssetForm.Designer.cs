namespace ScottishGlenAssetTracking
{
    partial class AddAssetForm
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
            this.addAssetHeadingLabel = new System.Windows.Forms.Label();
            this.addAssetInstructionLabel = new System.Windows.Forms.Label();
            this.systemNameLabel = new System.Windows.Forms.Label();
            this.systemNameTextBox = new System.Windows.Forms.TextBox();
            this.manufacturerLabel = new System.Windows.Forms.Label();
            this.manufacturerTextBox = new System.Windows.Forms.TextBox();
            this.modelLabel = new System.Windows.Forms.Label();
            this.modelTextBox = new System.Windows.Forms.TextBox();
            this.assetTypeLabel = new System.Windows.Forms.Label();
            this.assetTypeComboBox = new System.Windows.Forms.ComboBox();
            this.ipAddressLabel = new System.Windows.Forms.Label();
            this.ipAddressTextBox = new System.Windows.Forms.TextBox();
            this.purchaseDateLabel = new System.Windows.Forms.Label();
            this.purchaseDatePicker = new System.Windows.Forms.DateTimePicker();
            this.notesLabel = new System.Windows.Forms.Label();
            this.notesTextBox = new System.Windows.Forms.TextBox();
            this.employeeLabel = new System.Windows.Forms.Label();
            this.employeeComboBox = new System.Windows.Forms.ComboBox();
            this.saveAssetButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.detectHardwareButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // addAssetHeadingLabel
            // 
            this.addAssetHeadingLabel.AutoSize = true;
            this.addAssetHeadingLabel.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addAssetHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.addAssetHeadingLabel.Location = new System.Drawing.Point(30, 25);
            this.addAssetHeadingLabel.Name = "addAssetHeadingLabel";
            this.addAssetHeadingLabel.Size = new System.Drawing.Size(211, 37);
            this.addAssetHeadingLabel.TabIndex = 0;
            this.addAssetHeadingLabel.Text = "Add New Asset";
            // 
            // addAssetInstructionLabel
            // 
            this.addAssetInstructionLabel.AutoSize = true;
            this.addAssetInstructionLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addAssetInstructionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.addAssetInstructionLabel.Location = new System.Drawing.Point(34, 70);
            this.addAssetInstructionLabel.Name = "addAssetInstructionLabel";
            this.addAssetInstructionLabel.Size = new System.Drawing.Size(387, 17);
            this.addAssetInstructionLabel.TabIndex = 1;
            this.addAssetInstructionLabel.Text = "Enter the asset details below. Required fields must be completed";
            // 
            // systemNameLabel
            // 
            this.systemNameLabel.AutoSize = true;
            this.systemNameLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.systemNameLabel.Location = new System.Drawing.Point(33, 149);
            this.systemNameLabel.Name = "systemNameLabel";
            this.systemNameLabel.Size = new System.Drawing.Size(97, 17);
            this.systemNameLabel.TabIndex = 2;
            this.systemNameLabel.Text = "System Name *";
            // 
            // systemNameTextBox
            // 
            this.systemNameTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.systemNameTextBox.Location = new System.Drawing.Point(178, 146);
            this.systemNameTextBox.Name = "systemNameTextBox";
            this.systemNameTextBox.Size = new System.Drawing.Size(380, 25);
            this.systemNameTextBox.TabIndex = 3;
            // 
            // manufacturerLabel
            // 
            this.manufacturerLabel.AutoSize = true;
            this.manufacturerLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturerLabel.Location = new System.Drawing.Point(33, 194);
            this.manufacturerLabel.Name = "manufacturerLabel";
            this.manufacturerLabel.Size = new System.Drawing.Size(95, 17);
            this.manufacturerLabel.TabIndex = 4;
            this.manufacturerLabel.Text = "Manufacturer *";
            // 
            // manufacturerTextBox
            // 
            this.manufacturerTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturerTextBox.Location = new System.Drawing.Point(178, 191);
            this.manufacturerTextBox.Name = "manufacturerTextBox";
            this.manufacturerTextBox.Size = new System.Drawing.Size(380, 25);
            this.manufacturerTextBox.TabIndex = 5;
            // 
            // modelLabel
            // 
            this.modelLabel.AutoSize = true;
            this.modelLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modelLabel.Location = new System.Drawing.Point(33, 239);
            this.modelLabel.Name = "modelLabel";
            this.modelLabel.Size = new System.Drawing.Size(55, 17);
            this.modelLabel.TabIndex = 6;
            this.modelLabel.Text = "Model *";
            // 
            // modelTextBox
            // 
            this.modelTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modelTextBox.Location = new System.Drawing.Point(178, 236);
            this.modelTextBox.Name = "modelTextBox";
            this.modelTextBox.Size = new System.Drawing.Size(380, 25);
            this.modelTextBox.TabIndex = 7;
            // 
            // assetTypeLabel
            // 
            this.assetTypeLabel.AutoSize = true;
            this.assetTypeLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetTypeLabel.Location = new System.Drawing.Point(33, 284);
            this.assetTypeLabel.Name = "assetTypeLabel";
            this.assetTypeLabel.Size = new System.Drawing.Size(79, 17);
            this.assetTypeLabel.TabIndex = 8;
            this.assetTypeLabel.Text = "Asset Type *";
            // 
            // assetTypeComboBox
            // 
            this.assetTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.assetTypeComboBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetTypeComboBox.FormattingEnabled = true;
            this.assetTypeComboBox.Items.AddRange(new object[] {
            "Desktop",
            "Laptop",
            "Server",
            "Printer",
            "Network Device",
            "Other"});
            this.assetTypeComboBox.Location = new System.Drawing.Point(178, 281);
            this.assetTypeComboBox.Name = "assetTypeComboBox";
            this.assetTypeComboBox.Size = new System.Drawing.Size(380, 25);
            this.assetTypeComboBox.TabIndex = 9;
            // 
            // ipAddressLabel
            // 
            this.ipAddressLabel.AutoSize = true;
            this.ipAddressLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ipAddressLabel.Location = new System.Drawing.Point(33, 329);
            this.ipAddressLabel.Name = "ipAddressLabel";
            this.ipAddressLabel.Size = new System.Drawing.Size(79, 17);
            this.ipAddressLabel.TabIndex = 10;
            this.ipAddressLabel.Text = "IP Address *";
            // 
            // ipAddressTextBox
            // 
            this.ipAddressTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ipAddressTextBox.Location = new System.Drawing.Point(178, 326);
            this.ipAddressTextBox.Name = "ipAddressTextBox";
            this.ipAddressTextBox.Size = new System.Drawing.Size(380, 25);
            this.ipAddressTextBox.TabIndex = 11;
            // 
            // purchaseDateLabel
            // 
            this.purchaseDateLabel.AutoSize = true;
            this.purchaseDateLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseDateLabel.Location = new System.Drawing.Point(33, 374);
            this.purchaseDateLabel.Name = "purchaseDateLabel";
            this.purchaseDateLabel.Size = new System.Drawing.Size(91, 17);
            this.purchaseDateLabel.TabIndex = 12;
            this.purchaseDateLabel.Text = "Purchase Date";
            // 
            // purchaseDatePicker
            // 
            this.purchaseDatePicker.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.purchaseDatePicker.Location = new System.Drawing.Point(178, 371);
            this.purchaseDatePicker.Name = "purchaseDatePicker";
            this.purchaseDatePicker.ShowCheckBox = true;
            this.purchaseDatePicker.Size = new System.Drawing.Size(380, 25);
            this.purchaseDatePicker.TabIndex = 13;
            // 
            // notesLabel
            // 
            this.notesLabel.AutoSize = true;
            this.notesLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notesLabel.Location = new System.Drawing.Point(33, 419);
            this.notesLabel.Name = "notesLabel";
            this.notesLabel.Size = new System.Drawing.Size(43, 17);
            this.notesLabel.TabIndex = 14;
            this.notesLabel.Text = "Notes";
            // 
            // notesTextBox
            // 
            this.notesTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notesTextBox.Location = new System.Drawing.Point(178, 416);
            this.notesTextBox.MaximumSize = new System.Drawing.Size(380, 80);
            this.notesTextBox.MinimumSize = new System.Drawing.Size(380, 80);
            this.notesTextBox.Multiline = true;
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.notesTextBox.Size = new System.Drawing.Size(380, 80);
            this.notesTextBox.TabIndex = 15;
            // 
            // employeeLabel
            // 
            this.employeeLabel.AutoSize = true;
            this.employeeLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeLabel.Location = new System.Drawing.Point(33, 514);
            this.employeeLabel.Name = "employeeLabel";
            this.employeeLabel.Size = new System.Drawing.Size(131, 17);
            this.employeeLabel.TabIndex = 16;
            this.employeeLabel.Text = "Assigned Employee *";
            // 
            // employeeComboBox
            // 
            this.employeeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.employeeComboBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeComboBox.FormattingEnabled = true;
            this.employeeComboBox.Items.AddRange(new object[] {
            "Desktop",
            "Laptop",
            "Server",
            "Printer",
            "Network Device",
            "Other"});
            this.employeeComboBox.Location = new System.Drawing.Point(178, 511);
            this.employeeComboBox.Name = "employeeComboBox";
            this.employeeComboBox.Size = new System.Drawing.Size(380, 25);
            this.employeeComboBox.TabIndex = 17;
            // 
            // saveAssetButton
            // 
            this.saveAssetButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.saveAssetButton.FlatAppearance.BorderSize = 0;
            this.saveAssetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveAssetButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveAssetButton.ForeColor = System.Drawing.Color.White;
            this.saveAssetButton.Location = new System.Drawing.Point(298, 553);
            this.saveAssetButton.Name = "saveAssetButton";
            this.saveAssetButton.Size = new System.Drawing.Size(125, 40);
            this.saveAssetButton.TabIndex = 18;
            this.saveAssetButton.Text = "Save Asset";
            this.saveAssetButton.UseVisualStyleBackColor = false;
            this.saveAssetButton.Click += new System.EventHandler(this.saveAssetButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cancelButton.FlatAppearance.BorderSize = 0;
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelButton.ForeColor = System.Drawing.Color.White;
            this.cancelButton.Location = new System.Drawing.Point(433, 553);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(125, 40);
            this.cancelButton.TabIndex = 19;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = false;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // detectHardwareButton
            // 
            this.detectHardwareButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.detectHardwareButton.FlatAppearance.BorderSize = 0;
            this.detectHardwareButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.detectHardwareButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.detectHardwareButton.ForeColor = System.Drawing.Color.White;
            this.detectHardwareButton.Location = new System.Drawing.Point(378, 106);
            this.detectHardwareButton.Name = "detectHardwareButton";
            this.detectHardwareButton.Size = new System.Drawing.Size(180, 35);
            this.detectHardwareButton.TabIndex = 20;
            this.detectHardwareButton.Text = "Detect This Computer";
            this.detectHardwareButton.UseVisualStyleBackColor = false;
            this.detectHardwareButton.Click += new System.EventHandler(this.detectHardwareButton_Click);
            // 
            // AddAssetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(634, 611);
            this.Controls.Add(this.detectHardwareButton);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveAssetButton);
            this.Controls.Add(this.employeeComboBox);
            this.Controls.Add(this.employeeLabel);
            this.Controls.Add(this.notesTextBox);
            this.Controls.Add(this.notesLabel);
            this.Controls.Add(this.purchaseDatePicker);
            this.Controls.Add(this.purchaseDateLabel);
            this.Controls.Add(this.ipAddressTextBox);
            this.Controls.Add(this.ipAddressLabel);
            this.Controls.Add(this.assetTypeComboBox);
            this.Controls.Add(this.assetTypeLabel);
            this.Controls.Add(this.modelTextBox);
            this.Controls.Add(this.modelLabel);
            this.Controls.Add(this.manufacturerTextBox);
            this.Controls.Add(this.manufacturerLabel);
            this.Controls.Add(this.systemNameTextBox);
            this.Controls.Add(this.systemNameLabel);
            this.Controls.Add(this.addAssetInstructionLabel);
            this.Controls.Add(this.addAssetHeadingLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(650, 650);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(650, 650);
            this.Name = "AddAssetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add New Asset";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label addAssetHeadingLabel;
        private System.Windows.Forms.Label addAssetInstructionLabel;
        private System.Windows.Forms.Label systemNameLabel;
        private System.Windows.Forms.TextBox systemNameTextBox;
        private System.Windows.Forms.Label manufacturerLabel;
        private System.Windows.Forms.TextBox manufacturerTextBox;
        private System.Windows.Forms.Label modelLabel;
        private System.Windows.Forms.TextBox modelTextBox;
        private System.Windows.Forms.Label assetTypeLabel;
        private System.Windows.Forms.ComboBox assetTypeComboBox;
        private System.Windows.Forms.Label ipAddressLabel;
        private System.Windows.Forms.TextBox ipAddressTextBox;
        private System.Windows.Forms.Label purchaseDateLabel;
        private System.Windows.Forms.DateTimePicker purchaseDatePicker;
        private System.Windows.Forms.Label notesLabel;
        private System.Windows.Forms.TextBox notesTextBox;
        private System.Windows.Forms.Label employeeLabel;
        private System.Windows.Forms.ComboBox employeeComboBox;
        private System.Windows.Forms.Button saveAssetButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button detectHardwareButton;
    }
}