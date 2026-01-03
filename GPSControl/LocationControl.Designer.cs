namespace BlueToque.GPSControl
{
    partial class LocationControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LocationControl));
            this.myLatLonTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // myLatLonTextBox
            // 
            resources.ApplyResources(this.myLatLonTextBox, "myLatLonTextBox");
            this.myLatLonTextBox.Name = "myLatLonTextBox";
            this.myLatLonTextBox.ReadOnly = true;
            // 
            // LocationControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.myLatLonTextBox);
            resources.ApplyResources(this, "$this");
            this.Name = "LocationControl";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox myLatLonTextBox;
    }
}
