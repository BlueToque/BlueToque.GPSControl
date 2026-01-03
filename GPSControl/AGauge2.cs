// Copyright (C) 2007 A.J.Bauer
//
//  This software is provided as-is, without any express or implied
//  warranty.  In no event will the authors be held liable for any damages
//  arising from the use of this software.

//  Permission is granted to anyone to use this software for any purpose,
//  including commercial applications, and to alter it and redistribute it
//  freely, subject to the following restrictions:

//  1. The origin of this software must not be misrepresented; you must not
//     claim that you wrote the original software. if you use this software
//     in a product, an acknowledgment in the product documentation would be
//     appreciated but is not required.
//  2. Altered source versions must be plainly marked as such, and must not be
//     misrepresented as being the original software.
//  3. This notice may not be removed or altered from any source distribution.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BlueToque.GPSControl
{
    [ToolboxBitmap(typeof(AGauge), "AGauge.bmp"),
    DefaultEvent("ValueInRangeChanged"),
    Description("Displays a value on an analog gauge. Raises an event if the value enters one of the definable ranges.")]
    public partial class AGauge2 : Control
    {
        #region enum, var, delegate, event
        public enum NeedleColorEnum
        {
            Gray = 0,
            Red = 1,
            Green = 2,
            Blue = 3,
            Yellow = 4,
            Violet = 5,
            Magenta = 6
        };

        private const byte ZERO = 0;
        private const byte NUMOFCAPS = 5;
        private const byte NUMOFRANGES = 5;

        private float fontBoundY1;
        private float fontBoundY2;
        private Bitmap gaugeBitmap;
        private bool drawGaugeBackground = true;

        private float m_value;
        private readonly bool[] m_valueIsInRange = { false, false, false, false, false };
        private byte m_CapIdx = 1;
        private readonly string[] m_CapText = { "", "", "", "", "" };
        private Point m_Center = new(100, 100);
        private float m_MinValue = -100;
        private float m_MaxValue = 400;

        private Color m_BaseArcColor = Color.Gray;
        private int m_BaseArcRadius = 80;
        private int m_BaseArcStart = 135;
        private int m_BaseArcSweep = 270;
        private int m_BaseArcWidth = 2;

        private Color m_ScaleLinesInterColor = Color.Black;
        private int m_ScaleLinesInterInnerRadius = 73;
        private int m_ScaleLinesInterOuterRadius = 80;
        private int m_ScaleLinesInterWidth = 1;

        private int m_ScaleLinesMinorNumOf = 9;
        private Color m_ScaleLinesMinorColor = Color.Gray;
        private int m_ScaleLinesMinorInnerRadius = 75;
        private int m_ScaleLinesMinorOuterRadius = 80;
        private int m_ScaleLinesMinorWidth = 1;

        private float m_ScaleLinesMajorStepValue = 50.0f;
        private Color m_ScaleLinesMajorColor = Color.Black;
        private int m_ScaleLinesMajorInnerRadius = 70;
        private int m_ScaleLinesMajorOuterRadius = 80;
        private int m_ScaleLinesMajorWidth = 2;

        private byte m_RangeIdx;
        private int m_ScaleNumbersRadius = 95;
        private Color m_ScaleNumbersColor = Color.Black;
        private string m_ScaleNumbersFormat;
        private int m_ScaleNumbersStartScaleLine;
        private int m_ScaleNumbersStepScaleLines = 1;
        private int m_ScaleNumbersRotation = 0;

        private int m_NeedleType = 0;
        private int m_NeedleRadius = 80;
        private NeedleColorEnum m_NeedleColor1 = NeedleColorEnum.Gray;
        private Color m_NeedleColor2 = Color.DimGray;
        private int m_NeedleWidth = 2;

        public class ValueInRangeChangedEventArgs : EventArgs
        {
            public int valueInRange;

            public ValueInRangeChangedEventArgs(int valueInRange) => this.valueInRange = valueInRange;
        }

        public delegate void ValueInRangeChangedDelegate(object sender, ValueInRangeChangedEventArgs e);
        [Description("This event is raised if the value falls into a defined range.")]
        public event ValueInRangeChangedDelegate ValueInRangeChanged;
        #endregion

        #region hidden , overridden inherited properties

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new static bool AllowDrop
        {
            get => false;
            set
            {

            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new static bool AutoSize
        {
            get => false;
            set
            {

            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new static bool ForeColor
        {
            get => false;
            set
            {
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new static bool ImeMode
        {
            get => false;
            set
            {
            }
        }

        public override System.Drawing.Color BackColor
        {
            get => base.BackColor;
            set
            {
                base.BackColor = value;
                drawGaugeBackground = true;
                Refresh();
            }
        }
        public override System.Drawing.Font Font
        {
            get => base.Font;
            set
            {
                base.Font = value;
                drawGaugeBackground = true;
                Refresh();
            }
        }
        public override System.Windows.Forms.ImageLayout BackgroundImageLayout
        {
            get => base.BackgroundImageLayout;
            set
            {
                base.BackgroundImageLayout = value;
                drawGaugeBackground = true;
                Refresh();
            }
        }
        #endregion

        public AGauge2()
        {
            InitializeComponent();

            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }

        #region properties
        [Browsable(true),
        Category("AGauge"),
        Description("The value.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float Value
        {
            get => m_value;
            set
            {
                if (m_value != value)
                {
                    m_value = Math.Min(Math.Max(value, m_MinValue), m_MaxValue);

                    if (this.DesignMode)
                        drawGaugeBackground = true;

                    for (int counter = 0; counter < NUMOFRANGES - 1; counter++)
                    {
                        if ((RangesStartValue[counter] <= m_value)
                        && (m_value <= RangesEndValue[counter])
                        && (RangesEnabled[counter]))
                        {
                            if (!m_valueIsInRange[counter])
                                ValueInRangeChanged?.Invoke(this, new ValueInRangeChangedEventArgs(counter));
                        }
                        else
                        {
                            m_valueIsInRange[counter] = false;
                        }
                    }
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        RefreshProperties(RefreshProperties.All),
        Description("The caption index. set this to a value of 0 up to 4 to change the corresponding caption's properties.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public byte Cap_Idx
        {
            get => m_CapIdx;
            set
            {
                if ((m_CapIdx != value)
                && (0 <= value)
                && (value < 5))
                {
                    m_CapIdx = value;
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The color of the caption text.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        private Color CapColor
        {
            get => CapColors[m_CapIdx];
            set
            {
                if (CapColors[m_CapIdx] != value)
                {
                    CapColors[m_CapIdx] = value;
                    //CapColors = CapColors;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color[] CapColors { get; set; } = { Color.Black, Color.Black, Color.Black, Color.Black, Color.Black };

        [Browsable(true),
        Category("AGauge"),
        Description("The text of the caption.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string CapText
        {
            get => m_CapText[m_CapIdx];
            set
            {
                if (m_CapText[m_CapIdx] != value)
                {
                    m_CapText[m_CapIdx] = value;
                    CapsText = m_CapText;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string[] CapsText
        {
            get => m_CapText;
            set
            {
                for (int counter = 0; counter < 5; counter++)
                    m_CapText[counter] = value[counter];
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The position of the caption.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Point CapPosition
        {
            get => CapsPosition[m_CapIdx];
            set
            {
                if (CapsPosition[m_CapIdx] != value)
                {
                    CapsPosition[m_CapIdx] = value;
                    //CapsPosition = CapsPosition;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Point[] CapsPosition { get; set; } = { new(10, 10), new(10, 10), new(10, 10), new(10, 10), new(10, 10) };

        [Browsable(true),
        Category("AGauge"),
        Description("The center of the gauge (in the control's client area).")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Point Center
        {
            get => m_Center;
            set
            {
                if (m_Center != value)
                {
                    m_Center = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The minimum value to show on the scale.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float MinValue
        {
            get => m_MinValue;
            set
            {
                if ((m_MinValue != value)
                && (value < m_MaxValue))
                {
                    m_MinValue = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The maximum value to show on the scale.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float MaxValue
        {
            get => m_MaxValue;
            set
            {
                if ((m_MaxValue != value)
                && (value > m_MinValue))
                {
                    m_MaxValue = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The color of the base arc.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BaseArcColor
        {
            get => m_BaseArcColor;
            set
            {
                if (m_BaseArcColor != value)
                {
                    m_BaseArcColor = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The radius of the base arc.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BaseArcRadius
        {
            get => m_BaseArcRadius;
            set
            {
                if (m_BaseArcRadius != value)
                {
                    m_BaseArcRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The start angle of the base arc.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BaseArcStart
        {
            get => m_BaseArcStart;
            set
            {
                if (m_BaseArcStart != value)
                {
                    m_BaseArcStart = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The sweep angle of the base arc.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BaseArcSweep
        {
            get => m_BaseArcSweep;
            set
            {
                if (m_BaseArcSweep != value)
                {
                    m_BaseArcSweep = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The width of the base arc.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BaseArcWidth
        {
            get => m_BaseArcWidth;
            set
            {
                if (m_BaseArcWidth != value)
                {
                    m_BaseArcWidth = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The color of the inter scale lines which are the middle scale lines for an uneven number of minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ScaleLinesInterColor
        {
            get => m_ScaleLinesInterColor;
            set
            {
                if (m_ScaleLinesInterColor != value)
                {
                    m_ScaleLinesInterColor = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The inner radius of the inter scale lines which are the middle scale lines for an uneven number of minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesInterInnerRadius
        {
            get => m_ScaleLinesInterInnerRadius;
            set
            {
                if (m_ScaleLinesInterInnerRadius != value)
                {
                    m_ScaleLinesInterInnerRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The outer radius of the inter scale lines which are the middle scale lines for an uneven number of minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesInterOuterRadius
        {
            get => m_ScaleLinesInterOuterRadius;
            set
            {
                if (m_ScaleLinesInterOuterRadius != value)
                {
                    m_ScaleLinesInterOuterRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The width of the inter scale lines which are the middle scale lines for an uneven number of minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesInterWidth
        {
            get => m_ScaleLinesInterWidth;
            set
            {
                if (m_ScaleLinesInterWidth != value)
                {
                    m_ScaleLinesInterWidth = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The number of minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesMinorNumOf
        {
            get => m_ScaleLinesMinorNumOf;
            set
            {
                if (m_ScaleLinesMinorNumOf != value)
                {
                    m_ScaleLinesMinorNumOf = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The color of the minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ScaleLinesMinorColor
        {
            get => m_ScaleLinesMinorColor;
            set
            {
                if (m_ScaleLinesMinorColor != value)
                {
                    m_ScaleLinesMinorColor = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The inner radius of the minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesMinorInnerRadius
        {
            get => m_ScaleLinesMinorInnerRadius;
            set
            {
                if (m_ScaleLinesMinorInnerRadius != value)
                {
                    m_ScaleLinesMinorInnerRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The outer radius of the minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesMinorOuterRadius
        {
            get => m_ScaleLinesMinorOuterRadius;
            set
            {
                if (m_ScaleLinesMinorOuterRadius != value)
                {
                    m_ScaleLinesMinorOuterRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The width of the minor scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesMinorWidth
        {
            get => m_ScaleLinesMinorWidth;
            set
            {
                if (m_ScaleLinesMinorWidth != value)
                {
                    m_ScaleLinesMinorWidth = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The step value of the major scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float ScaleLinesMajorStepValue
        {
            get => m_ScaleLinesMajorStepValue;
            set
            {
                if ((m_ScaleLinesMajorStepValue != value) && (value > 0))
                {
                    m_ScaleLinesMajorStepValue = Math.Max(Math.Min(value, m_MaxValue), m_MinValue);
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }
        [Browsable(true),
        Category("AGauge"),
        Description("The color of the major scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ScaleLinesMajorColor
        {
            get => m_ScaleLinesMajorColor;
            set
            {
                if (m_ScaleLinesMajorColor != value)
                {
                    m_ScaleLinesMajorColor = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The inner radius of the major scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesMajorInnerRadius
        {
            get => m_ScaleLinesMajorInnerRadius;
            set
            {
                if (m_ScaleLinesMajorInnerRadius != value)
                {
                    m_ScaleLinesMajorInnerRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The outer radius of the major scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesMajorOuterRadius
        {
            get => m_ScaleLinesMajorOuterRadius;
            set
            {
                if (m_ScaleLinesMajorOuterRadius != value)
                {
                    m_ScaleLinesMajorOuterRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The width of the major scale lines.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleLinesMajorWidth
        {
            get => m_ScaleLinesMajorWidth;
            set
            {
                if (m_ScaleLinesMajorWidth != value)
                {
                    m_ScaleLinesMajorWidth = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        RefreshProperties(RefreshProperties.All),
        Description("The range index. set this to a value of 0 up to 4 to change the corresponding range's properties.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public byte Range_Idx
        {
            get => m_RangeIdx;
            set
            {
                if ((m_RangeIdx != value)
                && (0 <= value)
                && (value < NUMOFRANGES))
                {
                    m_RangeIdx = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("Enables or disables the range selected by Range_Idx.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool RangeEnabled
        {
            get => RangesEnabled[m_RangeIdx];
            set
            {
                if (RangesEnabled[m_RangeIdx] != value)
                {
                    RangesEnabled[m_RangeIdx] = value;
                    //RangesEnabled = RangesEnabled;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool[] RangesEnabled { get; set; } = { true, true, false, false, false };

        [Browsable(true),
        Category("AGauge"),
        Description("The color of the range.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color RangeColor
        {
            get => RangesColor[m_RangeIdx];
            set
            {
                if (RangesColor[m_RangeIdx] != value)
                {
                    RangesColor[m_RangeIdx] = value;
                    //RangesColor = RangesColor;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color[] RangesColor { get; set; } = { Color.LightGreen, Color.Red, Color.FromKnownColor(KnownColor.Control), Color.FromKnownColor(KnownColor.Control), Color.FromKnownColor(KnownColor.Control) };

        [Browsable(true),
        Category("AGauge"),
        Description("The start value of the range, must be less than RangeEndValue.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float RangeStartValue
        {
            get => RangesStartValue[m_RangeIdx];
            set
            {
                if ((RangesStartValue[m_RangeIdx] != value)
                && (value < RangesEndValue[m_RangeIdx]))
                {
                    RangesStartValue[m_RangeIdx] = value;
                    //RangesStartValue = RangesStartValue;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float[] RangesStartValue { get; set; } = { -100.0f, 300.0f, 0.0f, 0.0f, 0.0f };

        [Browsable(true),
        Category("AGauge"),
        Description("The end value of the range. Must be greater than RangeStartValue.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float RangeEndValue
        {
            get => RangesEndValue[m_RangeIdx];
            set
            {
                if ((RangesEndValue[m_RangeIdx] != value)
                && (RangesStartValue[m_RangeIdx] < value))
                {
                    RangesEndValue[m_RangeIdx] = value;
                    //RangesEndValue = RangesEndValue;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float[] RangesEndValue { get; set; } = { 300.0f, 400.0f, 0.0f, 0.0f, 0.0f };

        [Browsable(true),
        Category("AGauge"),
        Description("The inner radius of the range.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int RangeInnerRadius
        {
            get => RangesInnerRadius[m_RangeIdx];
            set
            {
                if (RangesInnerRadius[m_RangeIdx] != value)
                {
                    RangesInnerRadius[m_RangeIdx] = value;
                    //RangesInnerRadius = RangesInnerRadius;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int[] RangesInnerRadius { get; set; } = { 70, 70, 70, 70, 70 };

        [Browsable(true),
        Category("AGauge"),
        Description("The inner radius of the range.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int RangeOuterRadius
        {
            get => RangesOuterRadius[m_RangeIdx];
            set
            {
                if (RangesOuterRadius[m_RangeIdx] != value)
                {
                    RangesOuterRadius[m_RangeIdx] = value;
                    //RangesOuterRadius = RangesOuterRadius;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int[] RangesOuterRadius { get; set; } = { 80, 80, 80, 80, 80 };

        [Browsable(true),
        Category("AGauge"),
        Description("The radius of the scale numbers.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleNumbersRadius
        {
            get => m_ScaleNumbersRadius;
            set
            {
                if (m_ScaleNumbersRadius != value)
                {
                    m_ScaleNumbersRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The color of the scale numbers.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ScaleNumbersColor
        {
            get => m_ScaleNumbersColor;
            set
            {
                if (m_ScaleNumbersColor != value)
                {
                    m_ScaleNumbersColor = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The format of the scale numbers.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string ScaleNumbersFormat
        {
            get => m_ScaleNumbersFormat;
            set
            {
                if (m_ScaleNumbersFormat != value)
                {
                    m_ScaleNumbersFormat = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The number of the scale line to start writing numbers next to.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleNumbersStartScaleLine
        {
            get => m_ScaleNumbersStartScaleLine;
            set
            {
                if (m_ScaleNumbersStartScaleLine != value)
                {
                    m_ScaleNumbersStartScaleLine = Math.Max(value, 1);
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The number of scale line steps for writing numbers.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleNumbersStepScaleLines
        {
            get => m_ScaleNumbersStepScaleLines;
            set
            {
                if (m_ScaleNumbersStepScaleLines != value)
                {
                    m_ScaleNumbersStepScaleLines = Math.Max(value, 1);
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The angle relative to the tangent of the base arc at a scale line that is used to rotate numbers. set to 0 for no rotation or e.g. set to 90.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ScaleNumbersRotation
        {
            get => m_ScaleNumbersRotation;
            set
            {
                if (m_ScaleNumbersRotation != value)
                {
                    m_ScaleNumbersRotation = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The type of the needle, currently only type 0 and 1 are supported. Type 0 looks nicers but if you experience performance problems you might consider using type 1.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int NeedleType
        {
            get => m_NeedleType;
            set
            {
                if (m_NeedleType != value)
                {
                    m_NeedleType = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The radius of the needle.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int NeedleRadius
        {
            get => m_NeedleRadius;
            set
            {
                if (m_NeedleRadius != value)
                {
                    m_NeedleRadius = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The first color of the needle.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public NeedleColorEnum NeedleColor1
        {
            get => m_NeedleColor1;
            set
            {
                if (m_NeedleColor1 != value)
                {
                    m_NeedleColor1 = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The second color of the needle.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color NeedleColor2
        {
            get => m_NeedleColor2;
            set
            {
                if (m_NeedleColor2 != value)
                {
                    m_NeedleColor2 = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }

        [Browsable(true),
        Category("AGauge"),
        Description("The width of the needle.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int NeedleWidth
        {
            get => m_NeedleWidth;
            set
            {
                if (m_NeedleWidth != value)
                {
                    m_NeedleWidth = value;
                    drawGaugeBackground = true;
                    Refresh();
                }
            }
        }
        #endregion

        #region helper
        private void FindFontBounds()
        {
            //find upper and lower bounds for numeric characters
            int c1;
            int c2;
            bool boundfound;
            Bitmap b;
            Graphics g;
            SolidBrush backBrush = new(Color.White);
            SolidBrush foreBrush = new(Color.Black);
            SizeF boundingBox;

            b = new Bitmap(5, 5);
            g = Graphics.FromImage(b);
            boundingBox = g.MeasureString("0123456789", Font, -1, StringFormat.GenericTypographic);
            b = new Bitmap((int)(boundingBox.Width), (int)(boundingBox.Height));
            g = Graphics.FromImage(b);
            g.FillRectangle(backBrush, 0.0F, 0.0F, boundingBox.Width, boundingBox.Height);
            g.DrawString("0123456789", Font, foreBrush, 0.0F, 0.0F, StringFormat.GenericTypographic);

            fontBoundY1 = 0;
            fontBoundY2 = 0;
            c1 = 0;
            boundfound = false;
            while ((c1 < b.Height) && (!boundfound))
            {
                c2 = 0;
                while ((c2 < b.Width) && (!boundfound))
                {
                    if (b.GetPixel(c2, c1) != backBrush.Color)
                    {
                        fontBoundY1 = c1;
                        boundfound = true;
                    }
                    c2++;
                }
                c1++;
            }

            c1 = b.Height - 1;
            boundfound = false;
            while ((0 < c1) && (!boundfound))
            {
                c2 = 0;
                while ((c2 < b.Width) && (!boundfound))
                {
                    if (b.GetPixel(c2, c1) != backBrush.Color)
                    {
                        fontBoundY2 = c1;
                        boundfound = true;
                    }
                    c2++;
                }
                c1--;
            }
        }
        #endregion

        #region base member overrides
        /// <summary>
        /// override the paint background message
        /// </summary>
        /// <param name="pevent"></param>
        //protected override void OnPaintBackground(PaintEventArgs pevent)
        //{
        //}

        /// <summary>
        /// override the paint message
        /// </summary>
        /// <param name="pe"></param>
        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);

            // does not work well on small bitmaps?
            if ((Width < 10) || (Height < 10))
                return;

            #region draw gauge background
            if (drawGaugeBackground)
            {
                drawGaugeBackground = false;

                FindFontBounds();

                gaugeBitmap = new Bitmap(Width, Height, pe.Graphics);

                Graphics ggr = Graphics.FromImage(gaugeBitmap);
                ggr.FillRectangle(new SolidBrush(BackColor), ClientRectangle);

                #region draw background image
                if (BackgroundImage != null)
                {
                    switch (BackgroundImageLayout)
                    {
                        case ImageLayout.Center:
                            ggr.DrawImageUnscaled(BackgroundImage, Width / 2 - BackgroundImage.Width / 2, Height / 2 - BackgroundImage.Height / 2);
                            break;
                        case ImageLayout.None:
                            ggr.DrawImageUnscaled(BackgroundImage, 0, 0);
                            break;
                        case ImageLayout.Stretch:
                            ggr.DrawImage(BackgroundImage, 0, 0, Width, Height);
                            break;
                        case ImageLayout.Tile:
                            int pixelOffsetX = 0;
                            int pixelOffsetY = 0;
                            while (pixelOffsetX < Width)
                            {
                                pixelOffsetY = 0;
                                while (pixelOffsetY < Height)
                                {
                                    ggr.DrawImageUnscaled(BackgroundImage, pixelOffsetX, pixelOffsetY);
                                    pixelOffsetY += BackgroundImage.Height;
                                }
                                pixelOffsetX += BackgroundImage.Width;
                            }
                            break;
                        case ImageLayout.Zoom:
                            if ((float)(BackgroundImage.Width / Width) < (float)(BackgroundImage.Height / Height))
                            {
                                ggr.DrawImage(BackgroundImage, 0, 0, Height, Height);
                            }
                            else
                            {
                                ggr.DrawImage(BackgroundImage, 0, 0, Width, Width);
                            }
                            break;
                    }
                }
                #endregion

                ggr.SmoothingMode = SmoothingMode.HighQuality;
                ggr.PixelOffsetMode = PixelOffsetMode.HighQuality;

                GraphicsPath gp = new();

                float rangeStartAngle;
                float rangeSweepAngle;
                for (int counter = 0; counter < NUMOFRANGES; counter++)
                {
                    if (RangesEndValue[counter] > RangesStartValue[counter]
                    && RangesEnabled[counter])
                    {
                        rangeStartAngle = m_BaseArcStart + (RangesStartValue[counter] - m_MinValue) * m_BaseArcSweep / (m_MaxValue - m_MinValue);
                        rangeSweepAngle = (RangesEndValue[counter] - RangesStartValue[counter]) * m_BaseArcSweep / (m_MaxValue - m_MinValue);
                        gp.Reset();
                        gp.AddPie(new Rectangle(m_Center.X - RangesOuterRadius[counter], m_Center.Y - RangesOuterRadius[counter], 2 * RangesOuterRadius[counter], 2 * RangesOuterRadius[counter]), rangeStartAngle, rangeSweepAngle);
                        gp.Reverse();
                        gp.AddPie(new Rectangle(m_Center.X - RangesInnerRadius[counter], m_Center.Y - RangesInnerRadius[counter], 2 * RangesInnerRadius[counter], 2 * RangesInnerRadius[counter]), rangeStartAngle, rangeSweepAngle);
                        gp.Reverse();
                        ggr.SetClip(gp);
                        ggr.FillPie(new SolidBrush(RangesColor[counter]), new Rectangle(m_Center.X - RangesOuterRadius[counter], m_Center.Y - RangesOuterRadius[counter], 2 * RangesOuterRadius[counter], 2 * RangesOuterRadius[counter]), rangeStartAngle, rangeSweepAngle);
                    }
                }

                ggr.SetClip(ClientRectangle);
                if (m_BaseArcRadius > 0)
                {
                    ggr.DrawArc(new Pen(m_BaseArcColor, m_BaseArcWidth), new Rectangle(m_Center.X - m_BaseArcRadius, m_Center.Y - m_BaseArcRadius, 2 * m_BaseArcRadius, 2 * m_BaseArcRadius), m_BaseArcStart, m_BaseArcSweep);
                }

                string valueText = "";
                SizeF boundingBox;
                float countValue = 0;
                int counter1 = 0;
                while (countValue <= (m_MaxValue - m_MinValue))
                {
                    valueText = (m_MinValue + countValue).ToString(m_ScaleNumbersFormat);
                    ggr.ResetTransform();
                    boundingBox = ggr.MeasureString(valueText, Font, -1, StringFormat.GenericTypographic);

                    gp.Reset();
                    gp.AddEllipse(new Rectangle(m_Center.X - m_ScaleLinesMajorOuterRadius, m_Center.Y - m_ScaleLinesMajorOuterRadius, 2 * m_ScaleLinesMajorOuterRadius, 2 * m_ScaleLinesMajorOuterRadius));
                    gp.Reverse();
                    gp.AddEllipse(new Rectangle(m_Center.X - m_ScaleLinesMajorInnerRadius, m_Center.Y - m_ScaleLinesMajorInnerRadius, 2 * m_ScaleLinesMajorInnerRadius, 2 * m_ScaleLinesMajorInnerRadius));
                    gp.Reverse();
                    ggr.SetClip(gp);

                    ggr.DrawLine(new Pen(m_ScaleLinesMajorColor, m_ScaleLinesMajorWidth),
                    (float)(Center.X),
                    (float)(Center.Y),
                    (float)(Center.X + 2 * m_ScaleLinesMajorOuterRadius * Math.Cos((m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue)) * Math.PI / 180.0)),
                    (float)(Center.Y + 2 * m_ScaleLinesMajorOuterRadius * Math.Sin((m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue)) * Math.PI / 180.0)));

                    gp.Reset();
                    gp.AddEllipse(new Rectangle(m_Center.X - m_ScaleLinesMinorOuterRadius, m_Center.Y - m_ScaleLinesMinorOuterRadius, 2 * m_ScaleLinesMinorOuterRadius, 2 * m_ScaleLinesMinorOuterRadius));
                    gp.Reverse();
                    gp.AddEllipse(new Rectangle(m_Center.X - m_ScaleLinesMinorInnerRadius, m_Center.Y - m_ScaleLinesMinorInnerRadius, 2 * m_ScaleLinesMinorInnerRadius, 2 * m_ScaleLinesMinorInnerRadius));
                    gp.Reverse();
                    ggr.SetClip(gp);

                    if (countValue < (m_MaxValue - m_MinValue))
                    {
                        for (int counter2 = 1; counter2 <= m_ScaleLinesMinorNumOf; counter2++)
                        {
                            if (((m_ScaleLinesMinorNumOf % 2) == 1) && ((int)(m_ScaleLinesMinorNumOf / 2) + 1 == counter2))
                            {
                                gp.Reset();
                                gp.AddEllipse(new Rectangle(m_Center.X - m_ScaleLinesInterOuterRadius, m_Center.Y - m_ScaleLinesInterOuterRadius, 2 * m_ScaleLinesInterOuterRadius, 2 * m_ScaleLinesInterOuterRadius));
                                gp.Reverse();
                                gp.AddEllipse(new Rectangle(m_Center.X - m_ScaleLinesInterInnerRadius, m_Center.Y - m_ScaleLinesInterInnerRadius, 2 * m_ScaleLinesInterInnerRadius, 2 * m_ScaleLinesInterInnerRadius));
                                gp.Reverse();
                                ggr.SetClip(gp);

                                ggr.DrawLine(new Pen(m_ScaleLinesInterColor, m_ScaleLinesInterWidth),
                                (float)(Center.X),
                                (float)(Center.Y),
                                (float)(Center.X + 2 * m_ScaleLinesInterOuterRadius * Math.Cos((m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue) + counter2 * m_BaseArcSweep / (((float)((m_MaxValue - m_MinValue) / m_ScaleLinesMajorStepValue)) * (m_ScaleLinesMinorNumOf + 1))) * Math.PI / 180.0)),
                                (float)(Center.Y + 2 * m_ScaleLinesInterOuterRadius * Math.Sin((m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue) + counter2 * m_BaseArcSweep / (((float)((m_MaxValue - m_MinValue) / m_ScaleLinesMajorStepValue)) * (m_ScaleLinesMinorNumOf + 1))) * Math.PI / 180.0)));

                                gp.Reset();
                                gp.AddEllipse(new Rectangle(m_Center.X - m_ScaleLinesMinorOuterRadius, m_Center.Y - m_ScaleLinesMinorOuterRadius, 2 * m_ScaleLinesMinorOuterRadius, 2 * m_ScaleLinesMinorOuterRadius));
                                gp.Reverse();
                                gp.AddEllipse(new Rectangle(m_Center.X - m_ScaleLinesMinorInnerRadius, m_Center.Y - m_ScaleLinesMinorInnerRadius, 2 * m_ScaleLinesMinorInnerRadius, 2 * m_ScaleLinesMinorInnerRadius));
                                gp.Reverse();
                                ggr.SetClip(gp);
                            }
                            else
                            {
                                ggr.DrawLine(new Pen(m_ScaleLinesMinorColor, m_ScaleLinesMinorWidth),
                                (float)(Center.X),
                                (float)(Center.Y),
                                (float)(Center.X + 2 * m_ScaleLinesMinorOuterRadius * Math.Cos((m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue) + counter2 * m_BaseArcSweep / (((float)((m_MaxValue - m_MinValue) / m_ScaleLinesMajorStepValue)) * (m_ScaleLinesMinorNumOf + 1))) * Math.PI / 180.0)),
                                (float)(Center.Y + 2 * m_ScaleLinesMinorOuterRadius * Math.Sin((m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue) + counter2 * m_BaseArcSweep / (((float)((m_MaxValue - m_MinValue) / m_ScaleLinesMajorStepValue)) * (m_ScaleLinesMinorNumOf + 1))) * Math.PI / 180.0)));
                            }
                        }
                    }

                    ggr.SetClip(ClientRectangle);

                    if (m_ScaleNumbersRotation != 0)
                    {
                        ggr.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                        ggr.RotateTransform(90.0F + m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue));
                    }

                    ggr.TranslateTransform((float)(Center.X + m_ScaleNumbersRadius * Math.Cos((m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue)) * Math.PI / 180.0f)),
                                           (float)(Center.Y + m_ScaleNumbersRadius * Math.Sin((m_BaseArcStart + countValue * m_BaseArcSweep / (m_MaxValue - m_MinValue)) * Math.PI / 180.0f)),
                                           System.Drawing.Drawing2D.MatrixOrder.Append);


                    if (counter1 >= ScaleNumbersStartScaleLine - 1)
                    {
                        ggr.DrawString(valueText, Font, new SolidBrush(m_ScaleNumbersColor), -boundingBox.Width / 2, -fontBoundY1 - (fontBoundY2 - fontBoundY1 + 1) / 2, StringFormat.GenericTypographic);
                    }

                    countValue += m_ScaleLinesMajorStepValue;
                    counter1++;
                }

                ggr.ResetTransform();
                ggr.SetClip(ClientRectangle);

                if (m_ScaleNumbersRotation != 0)
                {
                    ggr.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
                }

                #region draw captions
                for (int counter = 0; counter < NUMOFCAPS; counter++)
                {
                    if (m_CapText[counter] != "")
                    {
                        ggr.DrawString(m_CapText[counter], Font, new SolidBrush(CapColors[counter]), CapsPosition[counter].X, CapsPosition[counter].Y, StringFormat.GenericTypographic);
                    }
                }
                #endregion
            }
            #endregion

            pe.Graphics.TranslateTransform(Center.X, Center.Y);
            pe.Graphics.RotateTransform(-Value);
            pe.Graphics.TranslateTransform(-Center.X, -Center.Y);
            pe.Graphics.DrawImageUnscaled(gaugeBitmap, 0, 0);

            pe.Graphics.ResetTransform();

            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            pe.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            //            Single brushAngle = (Int32)(m_BaseArcStart + (m_value - m_MinValue) * m_BaseArcSweep / (m_MaxValue - m_MinValue)) % 360;
            float brushAngle = (int)(m_BaseArcStart + (m_MinValue) * m_BaseArcSweep / (m_MaxValue - m_MinValue)) % 360;
            double needleAngle = brushAngle * Math.PI / 180;

            #region draw needle
            switch (m_NeedleType)
            {
                case 0:
                    PointF[] points = new PointF[3];
                    Brush brush1 = Brushes.White;
                    Brush brush2 = Brushes.White;
                    Brush brush3 = Brushes.White;
                    Brush brush4 = Brushes.White;

                    Brush brushBucket = Brushes.White;
                    int subcol = (int)(((brushAngle + 225) % 180) * 100 / 180);
                    int subcol2 = (int)(((brushAngle + 135) % 180) * 100 / 180);

                    pe.Graphics.FillEllipse(new SolidBrush(m_NeedleColor2), Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);
                    switch (m_NeedleColor1)
                    {
                        case NeedleColorEnum.Gray:
                            brush1 = new SolidBrush(Color.FromArgb(80 + subcol, 80 + subcol, 80 + subcol));
                            brush2 = new SolidBrush(Color.FromArgb(180 - subcol, 180 - subcol, 180 - subcol));
                            brush3 = new SolidBrush(Color.FromArgb(80 + subcol2, 80 + subcol2, 80 + subcol2));
                            brush4 = new SolidBrush(Color.FromArgb(180 - subcol2, 180 - subcol2, 180 - subcol2));
                            pe.Graphics.DrawEllipse(Pens.Gray, Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);
                            break;
                        case NeedleColorEnum.Red:
                            brush1 = new SolidBrush(Color.FromArgb(145 + subcol, subcol, subcol));
                            brush2 = new SolidBrush(Color.FromArgb(245 - subcol, 100 - subcol, 100 - subcol));
                            brush3 = new SolidBrush(Color.FromArgb(145 + subcol2, subcol2, subcol2));
                            brush4 = new SolidBrush(Color.FromArgb(245 - subcol2, 100 - subcol2, 100 - subcol2));
                            pe.Graphics.DrawEllipse(Pens.Red, Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);
                            break;
                        case NeedleColorEnum.Green:
                            brush1 = new SolidBrush(Color.FromArgb(subcol, 145 + subcol, subcol));
                            brush2 = new SolidBrush(Color.FromArgb(100 - subcol, 245 - subcol, 100 - subcol));
                            brush3 = new SolidBrush(Color.FromArgb(subcol2, 145 + subcol2, subcol2));
                            brush4 = new SolidBrush(Color.FromArgb(100 - subcol2, 245 - subcol2, 100 - subcol2));
                            pe.Graphics.DrawEllipse(Pens.Green, Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);
                            break;
                        case NeedleColorEnum.Blue:
                            brush1 = new SolidBrush(Color.FromArgb(subcol, subcol, 145 + subcol));
                            brush2 = new SolidBrush(Color.FromArgb(100 - subcol, 100 - subcol, 245 - subcol));
                            brush3 = new SolidBrush(Color.FromArgb(subcol2, subcol2, 145 + subcol2));
                            brush4 = new SolidBrush(Color.FromArgb(100 - subcol2, 100 - subcol2, 245 - subcol2));
                            pe.Graphics.DrawEllipse(Pens.Blue, Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);
                            break;
                        case NeedleColorEnum.Magenta:
                            brush1 = new SolidBrush(Color.FromArgb(subcol, 145 + subcol, 145 + subcol));
                            brush2 = new SolidBrush(Color.FromArgb(100 - subcol, 245 - subcol, 245 - subcol));
                            brush3 = new SolidBrush(Color.FromArgb(subcol2, 145 + subcol2, 145 + subcol2));
                            brush4 = new SolidBrush(Color.FromArgb(100 - subcol2, 245 - subcol2, 245 - subcol2));
                            pe.Graphics.DrawEllipse(Pens.Magenta, Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);
                            break;
                        case NeedleColorEnum.Violet:
                            brush1 = new SolidBrush(Color.FromArgb(145 + subcol, subcol, 145 + subcol));
                            brush2 = new SolidBrush(Color.FromArgb(245 - subcol, 100 - subcol, 245 - subcol));
                            brush3 = new SolidBrush(Color.FromArgb(145 + subcol2, subcol2, 145 + subcol2));
                            brush4 = new SolidBrush(Color.FromArgb(245 - subcol2, 100 - subcol2, 245 - subcol2));
                            pe.Graphics.DrawEllipse(Pens.Violet, Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);
                            break;
                        case NeedleColorEnum.Yellow:
                            brush1 = new SolidBrush(Color.FromArgb(145 + subcol, 145 + subcol, subcol));
                            brush2 = new SolidBrush(Color.FromArgb(245 - subcol, 245 - subcol, 100 - subcol));
                            brush3 = new SolidBrush(Color.FromArgb(145 + subcol2, 145 + subcol2, subcol2));
                            brush4 = new SolidBrush(Color.FromArgb(245 - subcol2, 245 - subcol2, 100 - subcol2));
                            pe.Graphics.DrawEllipse(Pens.Violet, Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);
                            break;
                    }

                    if (Math.Floor((float)(((brushAngle + 225) % 360) / 180.0)) == 0)
                    {
                        brushBucket = brush1;
                        brush1 = brush2;
                        brush2 = brushBucket;
                    }

                    if (Math.Floor((float)(((brushAngle + 135) % 360) / 180.0)) == 0)
                    {
                        brush4 = brush3;
                    }

                    points[0].X = (float)(Center.X + m_NeedleRadius * Math.Cos(needleAngle));
                    points[0].Y = (float)(Center.Y + m_NeedleRadius * Math.Sin(needleAngle));
                    points[1].X = (float)(Center.X - m_NeedleRadius / 20 * Math.Cos(needleAngle));
                    points[1].Y = (float)(Center.Y - m_NeedleRadius / 20 * Math.Sin(needleAngle));
                    points[2].X = (float)(Center.X - m_NeedleRadius / 5 * Math.Cos(needleAngle) + m_NeedleWidth * 2 * Math.Cos(needleAngle + Math.PI / 2));
                    points[2].Y = (float)(Center.Y - m_NeedleRadius / 5 * Math.Sin(needleAngle) + m_NeedleWidth * 2 * Math.Sin(needleAngle + Math.PI / 2));
                    pe.Graphics.FillPolygon(brush1, points);

                    points[2].X = (float)(Center.X - m_NeedleRadius / 5 * Math.Cos(needleAngle) + m_NeedleWidth * 2 * Math.Cos(needleAngle - Math.PI / 2));
                    points[2].Y = (float)(Center.Y - m_NeedleRadius / 5 * Math.Sin(needleAngle) + m_NeedleWidth * 2 * Math.Sin(needleAngle - Math.PI / 2));
                    pe.Graphics.FillPolygon(brush2, points);

                    points[0].X = (float)(Center.X - (m_NeedleRadius / 20 - 1) * Math.Cos(needleAngle));
                    points[0].Y = (float)(Center.Y - (m_NeedleRadius / 20 - 1) * Math.Sin(needleAngle));
                    points[1].X = (float)(Center.X - m_NeedleRadius / 5 * Math.Cos(needleAngle) + m_NeedleWidth * 2 * Math.Cos(needleAngle + Math.PI / 2));
                    points[1].Y = (float)(Center.Y - m_NeedleRadius / 5 * Math.Sin(needleAngle) + m_NeedleWidth * 2 * Math.Sin(needleAngle + Math.PI / 2));
                    points[2].X = (float)(Center.X - m_NeedleRadius / 5 * Math.Cos(needleAngle) + m_NeedleWidth * 2 * Math.Cos(needleAngle - Math.PI / 2));
                    points[2].Y = (float)(Center.Y - m_NeedleRadius / 5 * Math.Sin(needleAngle) + m_NeedleWidth * 2 * Math.Sin(needleAngle - Math.PI / 2));
                    pe.Graphics.FillPolygon(brush4, points);

                    points[0].X = (float)(Center.X - m_NeedleRadius / 20 * Math.Cos(needleAngle));
                    points[0].Y = (float)(Center.Y - m_NeedleRadius / 20 * Math.Sin(needleAngle));
                    points[1].X = (float)(Center.X + m_NeedleRadius * Math.Cos(needleAngle));
                    points[1].Y = (float)(Center.Y + m_NeedleRadius * Math.Sin(needleAngle));

                    pe.Graphics.DrawLine(new Pen(m_NeedleColor2), Center.X, Center.Y, points[0].X, points[0].Y);
                    pe.Graphics.DrawLine(new Pen(m_NeedleColor2), Center.X, Center.Y, points[1].X, points[1].Y);
                    break;
                case 1:
                    Point startPoint = new((int)(Center.X - m_NeedleRadius / 8 * Math.Cos(needleAngle)),
                                               (int)(Center.Y - m_NeedleRadius / 8 * Math.Sin(needleAngle)));
                    Point endPoint = new((int)(Center.X + m_NeedleRadius * Math.Cos(needleAngle)),
                                             (int)(Center.Y + m_NeedleRadius * Math.Sin(needleAngle)));

                    pe.Graphics.FillEllipse(new SolidBrush(m_NeedleColor2), Center.X - m_NeedleWidth * 3, Center.Y - m_NeedleWidth * 3, m_NeedleWidth * 6, m_NeedleWidth * 6);

                    switch (m_NeedleColor1)
                    {
                        case NeedleColorEnum.Gray:
                            pe.Graphics.DrawLine(new Pen(Color.DarkGray, m_NeedleWidth), Center.X, Center.Y, endPoint.X, endPoint.Y);
                            pe.Graphics.DrawLine(new Pen(Color.DarkGray, m_NeedleWidth), Center.X, Center.Y, startPoint.X, startPoint.Y);
                            break;
                        case NeedleColorEnum.Red:
                            pe.Graphics.DrawLine(new Pen(Color.Red, m_NeedleWidth), Center.X, Center.Y, endPoint.X, endPoint.Y);
                            pe.Graphics.DrawLine(new Pen(Color.Red, m_NeedleWidth), Center.X, Center.Y, startPoint.X, startPoint.Y);
                            break;
                        case NeedleColorEnum.Green:
                            pe.Graphics.DrawLine(new Pen(Color.Green, m_NeedleWidth), Center.X, Center.Y, endPoint.X, endPoint.Y);
                            pe.Graphics.DrawLine(new Pen(Color.Green, m_NeedleWidth), Center.X, Center.Y, startPoint.X, startPoint.Y);
                            break;
                        case NeedleColorEnum.Blue:
                            pe.Graphics.DrawLine(new Pen(Color.Blue, m_NeedleWidth), Center.X, Center.Y, endPoint.X, endPoint.Y);
                            pe.Graphics.DrawLine(new Pen(Color.Blue, m_NeedleWidth), Center.X, Center.Y, startPoint.X, startPoint.Y);
                            break;
                        case NeedleColorEnum.Magenta:
                            pe.Graphics.DrawLine(new Pen(Color.Magenta, m_NeedleWidth), Center.X, Center.Y, endPoint.X, endPoint.Y);
                            pe.Graphics.DrawLine(new Pen(Color.Magenta, m_NeedleWidth), Center.X, Center.Y, startPoint.X, startPoint.Y);
                            break;
                        case NeedleColorEnum.Violet:
                            pe.Graphics.DrawLine(new Pen(Color.Violet, m_NeedleWidth), Center.X, Center.Y, endPoint.X, endPoint.Y);
                            pe.Graphics.DrawLine(new Pen(Color.Violet, m_NeedleWidth), Center.X, Center.Y, startPoint.X, startPoint.Y);
                            break;
                        case NeedleColorEnum.Yellow:
                            pe.Graphics.DrawLine(new Pen(Color.Yellow, m_NeedleWidth), Center.X, Center.Y, endPoint.X, endPoint.Y);
                            pe.Graphics.DrawLine(new Pen(Color.Yellow, m_NeedleWidth), Center.X, Center.Y, startPoint.X, startPoint.Y);
                            break;
                    }
                    break;
            }
            #endregion
        }

        protected override void OnResize(EventArgs e)
        {
            drawGaugeBackground = true;
            Refresh();
        }
        #endregion

    }
}
