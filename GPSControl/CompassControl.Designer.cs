namespace BlueToque.GPSControl
{
    partial class CompassControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompassControl));
            this.myDeclinationLabel = new System.Windows.Forms.Label();
            this.myGauge = new BlueToque.GPSControl.AGauge();
            this.SuspendLayout();
            // 
            // myDeclinationLabel
            // 
            resources.ApplyResources(this.myDeclinationLabel, "myDeclinationLabel");
            this.myDeclinationLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.myDeclinationLabel.Name = "myDeclinationLabel";
            // 
            // myGauge
            // 
            resources.ApplyResources(this.myGauge, "myGauge");
            this.myGauge.BaseArcColor = System.Drawing.Color.Gray;
            this.myGauge.BaseArcRadius = 80;
            this.myGauge.BaseArcStart = 270;
            this.myGauge.BaseArcSweep = 360;
            this.myGauge.BaseArcWidth = 2;
            this.myGauge.Cap_Idx = ((byte)(3));
            this.myGauge.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.myGauge.CapPosition = new System.Drawing.Point(235, 117);
            this.myGauge.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(119, 0),
        new System.Drawing.Point(119, 230),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(235, 117),
        new System.Drawing.Point(0, 116)};
            this.myGauge.CapsText = new string[] {
        "N",
        "S",
        "",
        "E",
        "W"};
            this.myGauge.CapText = "E";
            this.myGauge.Center = new System.Drawing.Point(125, 125);
            this.myGauge.MaxValue = 359F;
            this.myGauge.MinValue = 0F;
            this.myGauge.Name = "myGauge";
            this.myGauge.NeedleColor1 = BlueToque.GPSControl.AGauge.NeedleColorEnum.Gray;
            this.myGauge.NeedleColor2 = System.Drawing.Color.Red;
            this.myGauge.NeedleRadius = 85;
            this.myGauge.NeedleType = 0;
            this.myGauge.NeedleWidth = 3;
            this.myGauge.Range_Idx = ((byte)(1));
            this.myGauge.RangeColor = System.Drawing.Color.Red;
            this.myGauge.RangeEnabled = false;
            this.myGauge.RangeEndValue = 400F;
            this.myGauge.RangeInnerRadius = 70;
            this.myGauge.RangeOuterRadius = 80;
            this.myGauge.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.LightGreen,
        System.Drawing.Color.Red,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.myGauge.RangesEnabled = new bool[] {
        false,
        false,
        false,
        false,
        false};
            this.myGauge.RangesEndValue = new float[] {
        360F,
        400F,
        0F,
        0F,
        0F};
            this.myGauge.RangesInnerRadius = new int[] {
        70,
        70,
        70,
        70,
        70};
            this.myGauge.RangesOuterRadius = new int[] {
        80,
        80,
        80,
        80,
        80};
            this.myGauge.RangesStartValue = new float[] {
        0F,
        300F,
        0F,
        0F,
        0F};
            this.myGauge.RangeStartValue = 300F;
            this.myGauge.ScaleLinesInterColor = System.Drawing.Color.Black;
            this.myGauge.ScaleLinesInterInnerRadius = 73;
            this.myGauge.ScaleLinesInterOuterRadius = 80;
            this.myGauge.ScaleLinesInterWidth = 1;
            this.myGauge.ScaleLinesMajorColor = System.Drawing.Color.Black;
            this.myGauge.ScaleLinesMajorInnerRadius = 70;
            this.myGauge.ScaleLinesMajorOuterRadius = 80;
            this.myGauge.ScaleLinesMajorStepValue = 30F;
            this.myGauge.ScaleLinesMajorWidth = 2;
            this.myGauge.ScaleLinesMinorColor = System.Drawing.Color.Gray;
            this.myGauge.ScaleLinesMinorInnerRadius = 75;
            this.myGauge.ScaleLinesMinorNumOf = 9;
            this.myGauge.ScaleLinesMinorOuterRadius = 80;
            this.myGauge.ScaleLinesMinorWidth = 1;
            this.myGauge.ScaleNumbersColor = System.Drawing.Color.Black;
            this.myGauge.ScaleNumbersFormat = null;
            this.myGauge.ScaleNumbersRadius = 95;
            this.myGauge.ScaleNumbersRotation = 0;
            this.myGauge.ScaleNumbersStartScaleLine = 0;
            this.myGauge.ScaleNumbersStepScaleLines = 1;
            this.myGauge.Value = 0F;
            // 
            // CompassControl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.myDeclinationLabel);
            this.Controls.Add(this.myGauge);
            this.Name = "CompassControl";
            this.ResumeLayout(false);

        }

        #endregion

        private AGauge myGauge;
        private System.Windows.Forms.Label myDeclinationLabel;
    }
}
