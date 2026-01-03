namespace BlueToque.GPSControl
{
    partial class SatelliteListView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SatelliteListView));
            myDataGridView = new System.Windows.Forms.DataGridView();
            iDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            elevationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            azimuthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            powerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            satelliteListBindingSource = new System.Windows.Forms.BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)myDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)satelliteListBindingSource).BeginInit();
            SuspendLayout();
            // 
            // myDataGridView
            // 
            myDataGridView.AllowUserToAddRows = false;
            myDataGridView.AllowUserToDeleteRows = false;
            myDataGridView.AllowUserToResizeRows = false;
            myDataGridView.AutoGenerateColumns = false;
            myDataGridView.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            myDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            myDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            myDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { iDDataGridViewTextBoxColumn, elevationDataGridViewTextBoxColumn, azimuthDataGridViewTextBoxColumn, powerDataGridViewTextBoxColumn });
            myDataGridView.DataSource = satelliteListBindingSource;
            resources.ApplyResources(myDataGridView, "myDataGridView");
            myDataGridView.GridColor = System.Drawing.SystemColors.InactiveCaptionText;
            myDataGridView.MultiSelect = false;
            myDataGridView.Name = "myDataGridView";
            myDataGridView.ReadOnly = true;
            myDataGridView.RowHeadersVisible = false;
            myDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            myDataGridView.SelectionChanged += DataGridView_SelectionChanged;
            // 
            // iDDataGridViewTextBoxColumn
            // 
            iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            resources.ApplyResources(iDDataGridViewTextBoxColumn, "iDDataGridViewTextBoxColumn");
            iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            iDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // elevationDataGridViewTextBoxColumn
            // 
            elevationDataGridViewTextBoxColumn.DataPropertyName = "Elevation";
            resources.ApplyResources(elevationDataGridViewTextBoxColumn, "elevationDataGridViewTextBoxColumn");
            elevationDataGridViewTextBoxColumn.Name = "elevationDataGridViewTextBoxColumn";
            elevationDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // azimuthDataGridViewTextBoxColumn
            // 
            azimuthDataGridViewTextBoxColumn.DataPropertyName = "Azimuth";
            resources.ApplyResources(azimuthDataGridViewTextBoxColumn, "azimuthDataGridViewTextBoxColumn");
            azimuthDataGridViewTextBoxColumn.Name = "azimuthDataGridViewTextBoxColumn";
            azimuthDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // powerDataGridViewTextBoxColumn
            // 
            powerDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            powerDataGridViewTextBoxColumn.DataPropertyName = "Power";
            resources.ApplyResources(powerDataGridViewTextBoxColumn, "powerDataGridViewTextBoxColumn");
            powerDataGridViewTextBoxColumn.Name = "powerDataGridViewTextBoxColumn";
            powerDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // satelliteListBindingSource
            // 
            satelliteListBindingSource.DataSource = typeof(SatelliteList);
            // 
            // SatelliteListView
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            Controls.Add(myDataGridView);
            Name = "SatelliteListView";
            resources.ApplyResources(this, "$this");
            ((System.ComponentModel.ISupportInitialize)myDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)satelliteListBindingSource).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView myDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn elevationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn azimuthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn powerDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource satelliteListBindingSource;
    }
}
