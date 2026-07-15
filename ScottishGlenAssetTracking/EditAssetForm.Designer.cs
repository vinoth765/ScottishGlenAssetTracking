namespace ScottishGlenAssetTracking
{
    partial class EditAssetForm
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
            this.editAssetHeadingLabel = new System.Windows.Forms.Label();
            this.editAssetInstructionLabel = new System.Windows.Forms.Label();
            this.systemNameTextBox = new System.Windows.Forms.TextBox();
            this.systemNameLabel = new System.Windows.Forms.Label();
            this.manufacturerLabel = new System.Windows.Forms.Label();
            this.manufacturerTextBox = new System.Windows.Forms.TextBox();
            this.assetTypeComboBox = new System.Windows.Forms.ComboBox();
            this.assetTypeLabel = new System.Windows.Forms.Label();
            this.modelTextBox = new System.Windows.Forms.TextBox();
            this.modelLabel = new System.Windows.Forms.Label();
            this.employeeComboBox = new System.Windows.Forms.ComboBox();
            this.employeeLabel = new System.Windows.Forms.Label();
            this.notesTextBox = new System.Windows.Forms.TextBox();
            this.notesLabel = new System.Windows.Forms.Label();
            this.purchaseDatePicker = new System.Windows.Forms.DateTimePicker();
            this.purchaseDateLabel = new System.Windows.Forms.Label();
            this.ipAddressTextBox = new System.Windows.Forms.TextBox();
            this.ipAddressLabel = new System.Windows.Forms.Label();
            this.cancelButton = new System.Windows.Forms.Button();
            this.saveAssetButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // editAssetHeadingLabel
            // 
            this.editAssetHeadingLabel.AutoSize = true;
            this.editAssetHeadingLabel.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editAssetHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.editAssetHeadingLabel.Location = new System.Drawing.Point(30, 25);
            this.editAssetHeadingLabel.Name = "editAssetHeadingLabel";
            this.editAssetHeadingLabel.Size = new System.Drawing.Size(143, 37);
            this.editAssetHeadingLabel.TabIndex = 0;
            this.editAssetHeadingLabel.Text = "Edit Asset";
            // 
            // editAssetInstructionLabel
            // 
            this.editAssetInstructionLabel.AutoSize = true;
            this.editAssetInstructionLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editAssetInstructionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.editAssetInstructionLabel.Location = new System.Drawing.Point(34, 70);
            this.editAssetInstructionLabel.Name = "editAssetInstructionLabel";
            this.editAssetInstructionLabel.Size = new System.Drawing.Size(243, 17);
            this.editAssetInstructionLabel.TabIndex = 1;
            this.editAssetInstructionLabel.Text = "Update the selected asset details below.";
            // 
            // systemNameTextBox
            // 
            this.systemNameTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.systemNameTextBox.Location = new System.Drawing.Point(180, 112);
            this.systemNameTextBox.Name = "systemNameTextBox";
            this.systemNameTextBox.Size = new System.Drawing.Size(380, 25);
            this.systemNameTextBox.TabIndex = 5;
            // 
            // systemNameLabel
            // 
            this.systemNameLabel.AutoSize = true;
            this.systemNameLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.systemNameLabel.Location = new System.Drawing.Point(35, 115);
            this.systemNameLabel.Name = "systemNameLabel";
            this.systemNameLabel.Size = new System.Drawing.Size(97, 17);
            this.systemNameLabel.TabIndex = 4;
            this.systemNameLabel.Text = "System Name *";
            // 
            // manufacturerLabel
            // 
            this.manufacturerLabel.AutoSize = true;
            this.manufacturerLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturerLabel.Location = new System.Drawing.Point(35, 160);
            this.manufacturerLabel.Name = "manufacturerLabel";
            this.manufacturerLabel.Size = new System.Drawing.Size(95, 17);
            this.manufacturerLabel.TabIndex = 6;
            this.manufacturerLabel.Text = "Manufacturer *";
            // 
            // manufacturerTextBox
            // 
            this.manufacturerTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manufacturerTextBox.Location = new System.Drawing.Point(180, 157);
            this.manufacturerTextBox.Name = "manufacturerTextBox";
            this.manufacturerTextBox.Size = new System.Drawing.Size(380, 25);
            this.manufacturerTextBox.TabIndex = 7;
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
            this.assetTypeComboBox.Location = new System.Drawing.Point(180, 247);
            this.assetTypeComboBox.Name = "assetTypeComboBox";
            this.assetTypeComboBox.Size = new System.Drawing.Size(380, 25);
            this.assetTypeComboBox.TabIndex = 13;
            // 
            // assetTypeLabel
            // 
            this.assetTypeLabel.AutoSize = true;
            this.assetTypeLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetTypeLabel.Location = new System.Drawing.Point(35, 250);
            this.assetTypeLabel.Name = "assetTypeLabel";
            this.assetTypeLabel.Size = new System.Drawing.Size(79, 17);
            this.assetTypeLabel.TabIndex = 12;
            this.assetTypeLabel.Text = "Asset Type *";
            // 
            // modelTextBox
            // 
            this.modelTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modelTextBox.Location = new System.Drawing.Point(180, 202);
            this.modelTextBox.Name = "modelTextBox";
            this.modelTextBox.Size = new System.Drawing.Size(380, 25);
            this.modelTextBox.TabIndex = 11;
            // 
            // modelLabel
            // 
            this.modelLabel.AutoSize = true;
            this.modelLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modelLabel.Location = new System.Drawing.Point(35, 205);
            this.modelLabel.Name = "modelLabel";
            this.modelLabel.Size = new System.Drawing.Size(55, 17);
            this.modelLabel.TabIndex = 10;
            this.modelLabel.Text = "Model *";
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
            this.employeeComboBox.Location = new System.Drawing.Point(180, 477);
            this.employeeComboBox.Name = "employeeComboBox";
            this.employeeComboBox.Size = new System.Drawing.Size(380, 25);
            this.employeeComboBox.TabIndex = 25;
            // 
            // employeeLabel
            // 
            this.employeeLabel.AutoSize = true;
            this.employeeLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeLabel.Location = new System.Drawing.Point(35, 480);
            this.employeeLabel.Name = "employeeLabel";
            this.employeeLabel.Size = new System.Drawing.Size(131, 17);
            this.employeeLabel.TabIndex = 24;
            this.employeeLabel.Text = "Assigned Employee *";
            // 
            // notesTextBox
            // 
            this.notesTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notesTextBox.Location = new System.Drawing.Point(180, 382);
            this.notesTextBox.MaximumSize = new System.Drawing.Size(380, 80);
            this.notesTextBox.MinimumSize = new System.Drawing.Size(380, 80);
            this.notesTextBox.Multiline = true;
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.notesTextBox.Size = new System.Drawing.Size(380, 80);
            this.notesTextBox.TabIndex = 23;
            // 
            // notesLabel
            // 
            this.notesLabel.AutoSize = true;
            this.notesLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notesLabel.Location = new System.Drawing.Point(35, 385);
            this.notesLabel.Name = "notesLabel";
            this.notesLabel.Size = new System.Drawing.Size(43, 17);
            this.notesLabel.TabIndex = 22;
            this.notesLabel.Text = "Notes";
            // 
            // purchaseDatePicker
            // 
            this.purchaseDatePicker.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.purchaseDatePicker.Location = new System.Drawing.Point(180, 337);
            this.purchaseDatePicker.Name = "purchaseDatePicker";
            this.purchaseDatePicker.ShowCheckBox = true;
            this.purchaseDatePicker.Size = new System.Drawing.Size(380, 25);
            this.purchaseDatePicker.TabIndex = 21;
            // 
            // purchaseDateLabel
            // 
            this.purchaseDateLabel.AutoSize = true;
            this.purchaseDateLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseDateLabel.Location = new System.Drawing.Point(35, 340);
            this.purchaseDateLabel.Name = "purchaseDateLabel";
            this.purchaseDateLabel.Size = new System.Drawing.Size(91, 17);
            this.purchaseDateLabel.TabIndex = 20;
            this.purchaseDateLabel.Text = "Purchase Date";
            // 
            // ipAddressTextBox
            // 
            this.ipAddressTextBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ipAddressTextBox.Location = new System.Drawing.Point(180, 292);
            this.ipAddressTextBox.Name = "ipAddressTextBox";
            this.ipAddressTextBox.Size = new System.Drawing.Size(380, 25);
            this.ipAddressTextBox.TabIndex = 19;
            // 
            // ipAddressLabel
            // 
            this.ipAddressLabel.AutoSize = true;
            this.ipAddressLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ipAddressLabel.Location = new System.Drawing.Point(35, 295);
            this.ipAddressLabel.Name = "ipAddressLabel";
            this.ipAddressLabel.Size = new System.Drawing.Size(79, 17);
            this.ipAddressLabel.TabIndex = 18;
            this.ipAddressLabel.Text = "IP Address *";
            // 
            // cancelButton
            // 
            this.cancelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cancelButton.FlatAppearance.BorderSize = 0;
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelButton.ForeColor = System.Drawing.Color.White;
            this.cancelButton.Location = new System.Drawing.Point(435, 540);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(125, 40);
            this.cancelButton.TabIndex = 27;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = false;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // saveAssetButton
            // 
            this.saveAssetButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.saveAssetButton.FlatAppearance.BorderSize = 0;
            this.saveAssetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveAssetButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveAssetButton.ForeColor = System.Drawing.Color.White;
            this.saveAssetButton.Location = new System.Drawing.Point(300, 540);
            this.saveAssetButton.Name = "saveAssetButton";
            this.saveAssetButton.Size = new System.Drawing.Size(125, 40);
            this.saveAssetButton.TabIndex = 26;
            this.saveAssetButton.Text = "Update Asset";
            this.saveAssetButton.UseVisualStyleBackColor = false;
            this.saveAssetButton.Click += new System.EventHandler(this.saveAssetButton_Click);
            // 
            // EditAssetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(634, 611);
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
            this.Controls.Add(this.editAssetInstructionLabel);
            this.Controls.Add(this.editAssetHeadingLabel);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditAssetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Asset";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label editAssetHeadingLabel;
        private System.Windows.Forms.Label editAssetInstructionLabel;
        private System.Windows.Forms.TextBox systemNameTextBox;
        private System.Windows.Forms.Label systemNameLabel;
        private System.Windows.Forms.Label manufacturerLabel;
        private System.Windows.Forms.TextBox manufacturerTextBox;
        private System.Windows.Forms.ComboBox assetTypeComboBox;
        private System.Windows.Forms.Label assetTypeLabel;
        private System.Windows.Forms.TextBox modelTextBox;
        private System.Windows.Forms.Label modelLabel;
        private System.Windows.Forms.ComboBox employeeComboBox;
        private System.Windows.Forms.Label employeeLabel;
        private System.Windows.Forms.TextBox notesTextBox;
        private System.Windows.Forms.Label notesLabel;
        private System.Windows.Forms.DateTimePicker purchaseDatePicker;
        private System.Windows.Forms.Label purchaseDateLabel;
        private System.Windows.Forms.TextBox ipAddressTextBox;
        private System.Windows.Forms.Label ipAddressLabel;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button saveAssetButton;
    }
}