using System;
using System.Drawing;

namespace BlueToque.GPSControl
{
    /// <summary>
    /// Derived from https://www.codeproject.com/Articles/788611/A-simple-Compass
    /// </summary>
    public class Compass
    {
        const int DEGREE_MARKER_DIVISIONS = 360;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="degree"></param>
        /// <param name="pitch"></param>
        /// <param name="maxpitch"></param>
        /// <param name="tilt"></param>
        /// <param name="maxtilt"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public static Bitmap DrawCompass(Size s, double degree, double pitch = 0, double maxpitch = 80, double tilt = 0, double maxtilt = 80)
        {
            if (s.Width * s.Height <= 0)
                return null;

            Bitmap result = new(s.Width, s.Height);
            using (Graphics g = Graphics.FromImage(result))
                DrawCompass(g, s, degree, pitch, maxpitch, tilt, maxtilt);

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="g"></param>
        /// <param name="s"></param>
        /// <param name="degree"></param>
        /// <param name="pitch"></param>
        /// <param name="maxpitch"></param>
        /// <param name="tilt"></param>
        /// <param name="maxtilt"></param>
        public static void DrawCompass(Graphics g, Size s, double degree, double pitch = 0, double maxpitch = 80, double tilt = 0, double maxtilt = 80)
        {
            if (s.Width * s.Height <= 0)
                return;

            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            double maxRadius = s.Width > s.Height ? s.Height / 2 : s.Width / 2;

            double sizeMultiplier = maxRadius / 200;
            double relativepitch = pitch / maxpitch;
            double relativetilt = tilt / maxtilt;

            double outerradius = (((maxRadius - sizeMultiplier * 60) / maxRadius) * maxRadius);
            double innerradius = (((maxRadius - sizeMultiplier * 90) / maxRadius) * maxRadius);
            double degreeRadius = outerradius + 37 * sizeMultiplier;
            double dirRadius = innerradius - 30 * sizeMultiplier;
            double triRadius = outerradius + 20 * sizeMultiplier;
            double pitchTiltRadius = innerradius * 0.55;

            using SolidBrush drawBrushWhite = new(Color.FromArgb(255, 244, 255));
            using SolidBrush drawBrushRed = new(Color.FromArgb(240, 255, 0, 0));
            using SolidBrush drawBrushOrange = new(Color.FromArgb(240, 255, 150, 0));
            using SolidBrush drawBrushBlue = new(Color.FromArgb(100, 0, 250, 255));
            using SolidBrush drawBrushWhiteGrey = new(Color.FromArgb(20, 255, 255, 255));
            using Font font2 = new("Arial", (float)(16 * sizeMultiplier));
            using Font font1 = new("Arial", (float)(14 * sizeMultiplier));
            using Pen penblue = new(Color.FromArgb(100, 0, 250, 255), ((int)(sizeMultiplier) < 4 ? 4 : (int)(sizeMultiplier)));
            using Pen penorange = new(Color.FromArgb(255, 150, 0), ((int)(sizeMultiplier) < 1 ? 1 : (int)(sizeMultiplier)));
            using Pen penred = new(Color.FromArgb(255, 0, 0), ((int)(sizeMultiplier) < 1 ? 1 : (int)(sizeMultiplier)));
            using Pen pen1 = new(Color.FromArgb(255, 255, 255), (int)(sizeMultiplier * 4));
            using Pen pen2 = new(Color.FromArgb(255, 255, 255), ((int)(sizeMultiplier) < 1 ? 1 : (int)(sizeMultiplier)));
            using Pen pen3 = new(Color.FromArgb(0, 255, 255, 255), ((int)(sizeMultiplier) < 1 ? 1 : (int)(sizeMultiplier)));

            // Calculate some image information.
            double sourcewidth = s.Width;
            double sourceheight = s.Height;

            int xcenterpoint = (int)(s.Width / 2);
            int ycenterpoint = (int)((s.Height / 2));// maxRadius; //TODO: 

            Point pA1 = new(xcenterpoint, ycenterpoint - (int)(sizeMultiplier * 45));
            Point pB1 = new(xcenterpoint - (int)(sizeMultiplier * 7), ycenterpoint - (int)(sizeMultiplier * 45));
            Point pC1 = new(xcenterpoint, ycenterpoint - (int)(sizeMultiplier * 90));
            Point pB2 = new(xcenterpoint + (int)(sizeMultiplier * 7), ycenterpoint - (int)(sizeMultiplier * 45));

            Point[] a2 = new Point[] { pA1, pB1, pC1 };
            Point[] a3 = new Point[] { pA1, pB2, pC1 };

            g.DrawPolygon(penred, a2);
            g.FillPolygon(drawBrushRed, a2);
            g.DrawPolygon(penred, a3);
            g.FillPolygon(drawBrushWhite, a3);

            double[] Cos = new double[360];
            double[] Sin = new double[360];

            //draw centercross
            g.DrawLine(pen2, new Point(((int)(xcenterpoint - (pitchTiltRadius - sizeMultiplier * 50))), ycenterpoint), new Point(((int)(xcenterpoint + (pitchTiltRadius - sizeMultiplier * 50))), ycenterpoint));
            g.DrawLine(pen2, new Point(xcenterpoint, (int)(ycenterpoint - (pitchTiltRadius - sizeMultiplier * 50))), new Point(xcenterpoint, ((int)(ycenterpoint + (pitchTiltRadius - sizeMultiplier * 50)))));

            //draw pitchtiltcross
            Point PitchTiltCenter = new((int)(xcenterpoint + pitchTiltRadius * relativetilt), (int)(ycenterpoint - pitchTiltRadius * relativepitch));
            int rad = (int)(sizeMultiplier * 8);
            int rad2 = (int)(sizeMultiplier * 25);

            Rectangle r = new((int)(PitchTiltCenter.X - rad2), (int)(PitchTiltCenter.Y - rad2), (int)(rad2 * 2), (int)(rad2 * 2));
            g.DrawEllipse(pen3, r);
            g.FillEllipse(drawBrushWhiteGrey, r);
            g.DrawLine(penorange, PitchTiltCenter.X - rad, PitchTiltCenter.Y, PitchTiltCenter.X + rad, PitchTiltCenter.Y);
            g.DrawLine(penorange, PitchTiltCenter.X, PitchTiltCenter.Y - rad, PitchTiltCenter.X, PitchTiltCenter.Y + rad);

            //prep here because need before and after for red triangle.
            for (int d = 0; d < 360; d++)
            {
                //   map[y] = new long[src.Width];
                double angleInRadians = ((((double)d) + 270d) - degree) / 180F * Math.PI;
                Cos[d] = Math.Cos(angleInRadians);
                Sin[d] = Math.Sin(angleInRadians);
            }


            for (int d = 0; d < 360; d++)
            {
                Point p1 = new((int)(outerradius * Cos[d]) + xcenterpoint, (int)(outerradius * Sin[d]) + ycenterpoint);
                Point p2 = new((int)(innerradius * Cos[d]) + xcenterpoint, (int)(innerradius * Sin[d]) + ycenterpoint);

                //Draw Degree labels
                if (d % 30 == 0)
                {
                    g.DrawLine(penblue, p1, p2);

                    Point p3 = new((int)(degreeRadius * Cos[d]) + xcenterpoint, (int)(degreeRadius * Sin[d]) + ycenterpoint);
                    SizeF s1 = g.MeasureString(d.ToString(), font1);
                    p3.X -= (int)(s1.Width / 2);
                    p3.Y -= (int)(s1.Height / 2);

                    g.DrawString(d.ToString(), font1, drawBrushWhite, p3);
                    Point pA = new((int)(triRadius * Cos[d]) + xcenterpoint, (int)(triRadius * Sin[d]) + ycenterpoint);

                    int width = (int)(sizeMultiplier * 3);
                    int dp = d + width > 359 ? d + width - 360 : d + width;
                    int dm = d - width < 0 ? d - width + 360 : d - width;

                    Point pB = new((int)((triRadius - (15 * sizeMultiplier)) * Cos[dm]) + xcenterpoint, (int)((triRadius - (15 * sizeMultiplier)) * Sin[dm]) + ycenterpoint);
                    Point pC = new((int)((triRadius - (15 * sizeMultiplier)) * Cos[dp]) + xcenterpoint, (int)((triRadius - (15 * sizeMultiplier)) * Sin[dp]) + ycenterpoint);

                    Pen p = penblue;
                    Brush b = drawBrushBlue;
                    if (d == 0)
                    {
                        p = penred;
                        b = drawBrushRed;
                    }
                    Point[] a = new Point[] { pA, pB, pC };

                    g.DrawPolygon(p, a);
                    g.FillPolygon(b, a);
                }
                else if (d % 2 == 0)
                    g.DrawLine(pen2, p1, p2);

                //draw N,E,S,W
                if (d % 90 == 0)
                {
                    string dir = (d == 0 ? "N" : (d == 90 ? "E" : (d == 180 ? "S" : "W")));
                    Point p4 = new((int)(dirRadius * Cos[d]) + xcenterpoint, (int)(dirRadius * Sin[d]) + ycenterpoint);
                    SizeF s2 = g.MeasureString(dir, font1);
                    p4.X -= (int)(s2.Width / 2);
                    p4.Y -= (int)(s2.Height / 2);


                    g.DrawString(dir, font1, d == 0 ? drawBrushRed : drawBrushBlue, p4);

                    //}
                    ////Draw red triangle at 0 degrees 
                    //if (d == 0)
                    //{
                }

            }

            //draw course

            //g.DrawLine(pen1, new Point(xcenterpoint, ycenterpoint - (int)innerradius), new Point(xcenterpoint, ycenterpoint - ((int)outerradius + (int)(sizeMultiplier * 50))));

            string deg = Math.Round(degree, 2).ToString("0.00") + "°";
            SizeF s3 = g.MeasureString(deg, font1);

            g.DrawString(deg, font2, drawBrushOrange, new Point(xcenterpoint - (int)(s3.Width / 2), ycenterpoint - (int)(sizeMultiplier * 40)));
        }
    }

}
