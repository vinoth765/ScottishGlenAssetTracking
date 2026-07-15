namespace ScottishGlenAssetTracking
{
    partial class AssetsForm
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
            this.assetsHeadingLabel = new System.Windows.Forms.Label();
            this.assetsInstructionLabel = new System.Windows.Forms.Label();
            this.assetsDataGridView = new System.Windows.Forms.DataGridView();
            this.addAssetButton = new System.Windows.Forms.Button();
            this.editAssetButton = new System.Windows.Forms.Button();
            this.deleteAssetButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.assetsDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // assetsHeadingLabel
            // 
            this.assetsHeadingLabel.AutoSize = true;
            this.assetsHeadingLabel.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetsHeadingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.assetsHeadingLabel.Location = new System.Drawing.Point(30, 25);
            this.assetsHeadingLabel.Name = "assetsHeadingLabel";
            this.assetsHeadingLabel.Size = new System.Drawing.Size(282, 40);
            this.assetsHeadingLabel.TabIndex = 0;
            this.assetsHeadingLabel.Text = "Asset Management";
            // 
            // assetsInstructionLabel
            // 
            this.assetsInstructionLabel.AutoSize = true;
            this.assetsInstructionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assetsInstructionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.assetsInstructionLabel.Location = new System.Drawing.Point(34, 75);
            this.assetsInstructionLabel.Name = "assetsInstructionLabel";
            this.assetsInstructionLabel.Size = new System.Drawing.Size(351, 20);
            this.assetsInstructionLabel.TabIndex = 1;
            this.assetsInstructionLabel.Text = "View, add, edit, or delete company hardware assets.";
            // 
            // assetsDataGridView
            // 
            this.assetsDataGridView.AllowUserToAddRows = false;
            this.assetsDataGridView.AllowUserToDeleteRows = false;
            this.assetsDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.assetsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.assetsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.assetsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.assetsDataGridView.Location = new System.Drawing.Point(35, 120);
            this.assetsDataGridView.MaximumSize = new System.Drawing.Size(920, 350);
            this.assetsDataGridView.MinimumSize = new System.Drawing.Size(920, 350);
            this.assetsDataGridView.MultiSelect = false;
            this.assetsDataGridView.Name = "assetsDataGridView";
            this.assetsDataGridView.ReadOnly = true;
            this.assetsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.assetsDataGridView.Size = new System.Drawing.Size(920, 350);
            this.assetsDataGridView.TabIndex = 2;
            // 
            // addAssetButton
            // 
            this.addAssetButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.addAssetButton.FlatAppearance.BorderSize = 0;
            this.addAssetButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.addAssetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addAssetButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addAssetButton.ForeColor = System.Drawing.Color.White;
            this.addAssetButton.Location = new System.Drawing.Point(35, 490);
            this.addAssetButton.Name = "addAssetButton";
            this.addAssetButton.Size = new System.Drawing.Size(130, 42);
            this.addAssetButton.TabIndex = 3;
            this.addAssetButton.Text = "Add Asset";
            this.addAssetButton.UseVisualStyleBackColor = false;
            this.addAssetButton.Click += new System.EventHandler(this.addAssetButton_Click);
            // 
            // editAssetButton
            // 
            this.editAssetButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.editAssetButton.FlatAppearance.BorderSize = 0;
            this.editAssetButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.editAssetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editAssetButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editAssetButton.ForeColor = System.Drawing.Color.White;
            this.editAssetButton.Location = new System.Drawing.Point(180, 490);
            this.editAssetButton.Name = "editAssetButton";
            this.editAssetButton.Size = new System.Drawing.Size(130, 42);
            this.editAssetButton.TabIndex = 4;
            this.editAssetButton.Text = "Edit Asset";
            this.editAssetButton.UseVisualStyleBackColor = false;
            this.editAssetButton.Click += new System.EventHandler(this.editAssetButton_Click);
            // 
            // deleteAssetButton
            // 
            this.deleteAssetButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.deleteAssetButton.FlatAppearance.BorderSize = 0;
            this.deleteAssetButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.deleteAssetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteAssetButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteAssetButton.ForeColor = System.Drawing.Color.White;
            this.deleteAssetButton.Location = new System.Drawing.Point(325, 490);
            this.deleteAssetButton.Name = "deleteAssetButton";
            this.deleteAssetButton.Size = new System.Drawing.Size(130, 42);
            this.deleteAssetButton.TabIndex = 5;
            this.deleteAssetButton.Text = "Delete Asset";
            this.deleteAssetButton.UseVisualStyleBackColor = false;
            this.deleteAssetButton.Click += new System.EventHandler(this.deleteAssetButton_Click);
            // 
            // AssetsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(981, 611);
            this.Controls.Add(this.deleteAssetButton);
            this.Controls.Add(this.editAssetButton);
            this.Controls.Add(this.addAssetButton);
            this.Controls.Add(this.assetsDataGridView);
            this.Controls.Add(this.assetsInstructionLabel);
            this.Controls.Add(this.assetsHeadingLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "AssetsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Asset Management";
            ((System.ComponentModel.ISupportInitialize)(this.assetsDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label assetsHeadingLabel;
        private System.Windows.Forms.Label assetsInstructionLabel;
        private System.Windows.Forms.DataGridView assetsDataGridView;
        private System.Windows.Forms.Button addAssetButton;
        private System.Windows.Forms.Button editAssetButton;
        private System.Windows.Forms.Button deleteAssetButton;
    }
}