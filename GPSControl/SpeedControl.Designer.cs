namespace BlueToque.GPSControl
{
    partial class SpeedControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SpeedControl));
            this.mySpeedLabel = new System.Windows.Forms.Label();
            this.mySpeedGauge = new BlueToque.GPSControl.AGauge();
            this.SuspendLayout();
            // 
            // mySpeedLabel
            // 
            resources.ApplyResources(this.mySpeedLabel, "mySpeedLabel");
            this.mySpeedLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mySpeedLabel.Name = "mySpeedLabel";
            // 
            // mySpeedGauge
            // 
            resources.ApplyResources(this.mySpeedGauge, "mySpeedGauge");
            this.mySpeedGauge.BaseArcColor = System.Drawing.Color.Gray;
            this.mySpeedGauge.BaseArcRadius = 90;
            this.mySpeedGauge.BaseArcStart = 135;
            this.mySpeedGauge.BaseArcSweep = 270;
            this.mySpeedGauge.BaseArcWidth = 2;
            this.mySpeedGauge.Cap_Idx = ((byte)(1));
            this.mySpeedGauge.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.mySpeedGauge.CapPosition = new System.Drawing.Point(10, 10);
            this.mySpeedGauge.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.mySpeedGauge.CapsText = new string[] {
        "",
        "",
        "",
        "",
        ""};
            this.mySpeedGauge.CapText = "";
            this.mySpeedGauge.Center = new System.Drawing.Point(125, 125);
            this.mySpeedGauge.MaxValue = 180F;
            this.mySpeedGauge.MinValue = 0F;
            this.mySpeedGauge.Name = "mySpeedGauge";
            this.mySpeedGauge.NeedleColor1 = BlueToque.GPSControl.AGauge.NeedleColorEnum.Gray;
            this.mySpeedGauge.NeedleColor2 = System.Drawing.Color.DimGray;
            this.mySpeedGauge.NeedleRadius = 110;
            this.mySpeedGauge.NeedleType = 0;
            this.mySpeedGauge.NeedleWidth = 3;
            this.mySpeedGauge.Range_Idx = ((byte)(1));
            this.mySpeedGauge.RangeColor = System.Drawing.Color.Red;
            this.mySpeedGauge.RangeEnabled = false;
            this.mySpeedGauge.RangeEndValue = 350F;
            this.mySpeedGauge.RangeInnerRadius = 80;
            this.mySpeedGauge.RangeOuterRadius = 90;
            this.mySpeedGauge.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.LightGreen,
        System.Drawing.Color.Red,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.mySpeedGauge.RangesEnabled = new bool[] {
        true,
        false,
        false,
        false,
        false};
            this.mySpeedGauge.RangesEndValue = new float[] {
        180F,
        350F,
        0F,
        0F,
        0F};
            this.mySpeedGauge.RangesInnerRadius = new int[] {
        80,
        80,
        70,
        70,
        70};
            this.mySpeedGauge.RangesOuterRadius = new int[] {
        90,
        90,
        80,
        80,
        80};
            this.mySpeedGauge.RangesStartValue = new float[] {
        0F,
        300F,
        0F,
        0F,
        0F};
            this.mySpeedGauge.RangeStartValue = 300F;
            this.mySpeedGauge.ScaleLinesInterColor = System.Drawing.Color.Black;
            this.mySpeedGauge.ScaleLinesInterInnerRadius = 80;
            this.mySpeedGauge.ScaleLinesInterOuterRadius = 90;
            this.mySpeedGauge.ScaleLinesInterWidth = 1;
            this.mySpeedGauge.ScaleLinesMajorColor = System.Drawing.Color.Black;
            this.mySpeedGauge.ScaleLinesMajorInnerRadius = 80;
            this.mySpeedGauge.ScaleLinesMajorOuterRadius = 90;
            this.mySpeedGauge.ScaleLinesMajorStepValue = 20F;
            this.mySpeedGauge.ScaleLinesMajorWidth = 2;
            this.mySpeedGauge.ScaleLinesMinorColor = System.Drawing.Color.Gray;
            this.mySpeedGauge.ScaleLinesMinorInnerRadius = 85;
            this.mySpeedGauge.ScaleLinesMinorNumOf = 9;
            this.mySpeedGauge.ScaleLinesMinorOuterRadius = 90;
            this.mySpeedGauge.ScaleLinesMinorWidth = 1;
            this.mySpeedGauge.ScaleNumbersColor = System.Drawing.Color.Black;
            this.mySpeedGauge.ScaleNumbersFormat = null;
            this.mySpeedGauge.ScaleNumbersRadius = 105;
            this.mySpeedGauge.ScaleNumbersRotation = 0;
            this.mySpeedGauge.ScaleNumbersStartScaleLine = 0;
            this.mySpeedGauge.ScaleNumbersStepScaleLines = 1;
            this.mySpeedGauge.Value = 0F;
            // 
            // SpeedControl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.mySpeedLabel);
            this.Controls.Add(this.mySpeedGauge);
            this.Name = "SpeedControl";
            this.ResumeLayout(false);

        }

        #endregion

        private AGauge mySpeedGauge;
        private System.Windows.Forms.Label mySpeedLabel;
    }
}
