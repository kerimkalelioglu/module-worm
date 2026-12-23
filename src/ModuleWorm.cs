// Module Worm - worm (ZA, straight axial profile, lathe-cut) and worm wheel calculator.
// Single file, no installation, no internet connection required.
// Proportions per DIN 3975 / ISO 1122: ha = 1·m, hf = 1.2·m (c = 0.2·m), modules: DIN 780 / ISO 54.
//
// Copyright (C) 2026 kerimkalelioglu
// This program is free software: you can redistribute it and/or modify it under the
// terms of the GNU General Public License as published by the Free Software Foundation,
// either version 3 of the License, or (at your option) any later version.
// This program is distributed WITHOUT ANY WARRANTY. See the LICENSE file for details.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("Module Worm")]
[assembly: System.Reflection.AssemblyProduct("Module Worm")]
[assembly: System.Reflection.AssemblyCopyright("Copyright (C) 2026 kerimkalelioglu - GPL-3.0")]
[assembly: System.Reflection.AssemblyVersion("1.1.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.1.0.0")]

namespace ModuleWorm
{
    static class Modules
    {
        public static readonly double[] Series1 = { 0.2, 0.25, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1, 1.25, 1.5, 2, 2.5, 3, 4, 5, 6, 8, 10, 12, 16, 20, 25 };
        public static readonly double[] Series2 = { 0.22, 0.28, 0.35, 0.45, 0.55, 0.65, 0.75, 0.85, 0.95, 1.125, 1.375, 1.75, 2.25, 2.75, 3.5, 4.5, 5.5, 7, 9, 11, 14, 18, 22 };
    }

    class WormCalc
    {
        public double m, alphaDeg, alpha, da1;
        public int z1, z2;
        // worm
        public double px, pz, ha, hf, h, d1, df1, q, gamma, gammaDeg, sx, crest, rootW, mn, sn;
        // wheel
        public double d2, da2, df2, de2, a, i, rThroat, b2, b1;
        // lathe
        public double infeedDia, compound, dw, M3w;

        public WormCalc(double m, int z1, double da1, double alphaDeg, int z2)
        {
            this.m = m; this.z1 = z1; this.da1 = da1; this.alphaDeg = alphaDeg; this.z2 = z2;
            alpha = alphaDeg * Math.PI / 180;
            px = Math.PI * m;
            pz = z1 * px;
            ha = m;
            hf = 1.2 * m;
            h = ha + hf;
            d1 = da1 - 2 * ha;
            df1 = d1 - 2 * hf;
            q = d1 / m;
            gamma = Math.Atan(z1 * m / d1);
            gammaDeg = gamma * 180 / Math.PI;
            sx = px / 2;
            crest = px / 2 - 2 * ha * Math.Tan(alpha);     // tooth top land (axial)
            rootW = px / 2 - 2 * hf * Math.Tan(alpha);     // space width at root = tool tip width
            mn = m * Math.Cos(gamma);
            sn = sx * Math.Cos(gamma);

            d2 = z2 * m;
            da2 = d2 + 2 * ha;
            df2 = d2 - 2 * hf;
            de2 = da2 + m;                                 // outside diameter (approx.)
            a = (d1 + d2) / 2;
            i = (double)z2 / z1;
            rThroat = d1 / 2 - ha;                         // throat (gorge) radius of the wheel
            b2 = 0.75 * da1;                               // wheel face width (approx.)
            b1 = (z1 <= 2 ? 11 + 0.06 * z2 : 12.5 + 0.09 * z2) * m;   // worm length (approx.)

            infeedDia = 2 * h;
            compound = h / Math.Cos(alpha);
            dw = px / (2 * Math.Cos(alpha));               // best wire size
            M3w = d1 - px / (2 * Math.Tan(alpha)) + dw * (1 + 1 / Math.Sin(alpha));
        }
    }

    class DiagramPanel : Panel
    {
        public WormCalc Calc;
        public string Title = "";

        public DiagramPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Draw(e.Graphics, ClientRectangle);
        }

        static string F(double v) { return v.ToString("0.000", CultureInfo.InvariantCulture); }
        const string DIA = "\u00D8";

        public void Draw(Graphics g, Rectangle area)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);
            if (Calc == null) return;
            WormCalc c = Calc;
            float k = g.DpiX / 96f;

            // profile units: px = 1, y = 0 on the pitch line (d1), tooth 0 centered at x = 0
            double ta = Math.Tan(c.alpha);
            double yA = c.ha / c.px, yF = -c.hf / c.px;            // crest and root levels
            double cr = c.crest / c.px / 2, rw = c.rootW / c.px / 2; // half widths
            const double xMin = -0.75, xMax = 1.75;

            float left = area.Left + 260 * k, right = area.Right - 230 * k;
            float top = area.Top + 150 * k, bottom = area.Bottom - 250 * k;
            float s = (float)Math.Min((right - left) / (xMax - xMin), (bottom - top) / (yA - yF + 0.25));
            if (s < 20) s = 20;
            float cx = (left + right) / 2;
            float yPitch = top + (float)((yA + 0.1) * s) + ((bottom - top) - (float)((yA - yF + 0.25) * s)) / 2;

            Func<double, float> X = delegate(double xx) { return cx + (float)((xx - 0.5) * s); };
            Func<double, float> Y = delegate(double yy) { return yPitch - (float)(yy * s); };

            float xa = X(xMin), xb = X(xMax);
            float yAxis = Y(yF) + 110 * k, yDimEnd = yAxis + 50 * k;

            using (Font fTitle = new Font("Segoe UI", 20, FontStyle.Bold))
            using (Font fDim = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (Font fSmall = new Font("Segoe UI", 9))
            using (Pen thin = new Pen(Color.FromArgb(120, 120, 120), 1f * k))
            using (Pen bold = new Pen(Color.Black, 2.6f * k))
            using (Pen ext = new Pen(Color.FromArgb(90, 90, 90), 1f * k))
            using (Pen dashDot = new Pen(Color.FromArgb(70, 70, 70), 1f * k))
            using (Pen axisPen = new Pen(Color.FromArgb(40, 40, 40), 1.4f * k))
            using (Pen line = new Pen(Color.Black, 1.3f * k))
            using (Pen arrow1 = new Pen(Color.Black, 1.3f * k))
            using (Pen arrow2 = new Pen(Color.Black, 1.3f * k))
            using (SolidBrush wormFill = new SolidBrush(Color.FromArgb(214, 228, 245)))
            using (SolidBrush toolFill = new SolidBrush(Color.FromArgb(255, 214, 170)))
            {
                dashDot.DashPattern = new float[] { 12, 3, 2, 3 };
                axisPen.DashPattern = new float[] { 18, 4, 3, 4 };
                bold.LineJoin = LineJoin.Round;
                AdjustableArrowCap cap = new AdjustableArrowCap(4, 7, true);
                arrow1.CustomEndCap = cap;
                arrow2.CustomEndCap = cap; arrow2.CustomStartCap = cap;

                g.DrawString(Title, fTitle, Brushes.Black, area.Left + 14 * k, area.Top + 8 * k);

                // ---- axial profile (trapezoid teeth)
                List<PointF> prof = new List<PointF>();
                for (int t = -2; t <= 3; t++)
                {
                    prof.Add(new PointF(X(t - 0.5 + rw), Y(yF)));
                    prof.Add(new PointF(X(t - cr), Y(yA)));
                    prof.Add(new PointF(X(t + cr), Y(yA)));
                    prof.Add(new PointF(X(t + 0.5 - rw), Y(yF)));
                }
                RectangleF clip = new RectangleF(xa, Y(yA) - 40 * k, xb - xa, Y(yF) - Y(yA) + 80 * k);
                g.SetClip(clip);
                List<PointF> fill = new List<PointF>(prof);
                fill.Add(new PointF(prof[prof.Count - 1].X, Y(yF) + 35 * k));
                fill.Add(new PointF(prof[0].X, Y(yF) + 35 * k));
                g.FillPolygon(wormFill, fill.ToArray());

                // lathe tool in the space at x = 0.5 (ghost)
                PointF[] tool = {
                    new PointF(X(0.5 - rw), Y(yF)), new PointF(X(0.5 + rw), Y(yF)),
                    new PointF(X(0.5 + rw + (yA + 0.12 - yF) * ta), Y(yA + 0.12)),
                    new PointF(X(0.5 - rw - (yA + 0.12 - yF) * ta), Y(yA + 0.12)) };
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(90, toolFill.Color)))
                    g.FillPolygon(tb, tool);

                g.DrawLines(bold, prof.ToArray());
                g.ResetClip();

                // centerlines
                g.DrawLine(dashDot, X(0), Y(yA) - 110 * k, X(0), Y(yF) + 25 * k);
                g.DrawLine(dashDot, X(1), Y(yA) - 110 * k, X(1), Y(yF) + 25 * k);
                g.DrawLine(dashDot, X(0.5), Y(yA) + 5 * k, X(0.5), Y(yF) + 25 * k);

                // ---- axial pitch (top)
                float yP = Y(yA) - 95 * k;
                g.DrawLine(arrow2, X(0) + 1, yP, X(1) - 1, yP);
                TextH(g, "px = " + F(c.px), fDim, X(0.5), yP);
                if (c.z1 > 1)
                    g.DrawString("lead pz = " + c.z1 + " × px = " + F(c.pz), fDim, Brushes.Black, X(1) + 12 * k, yP - 10 * k);

                // ---- crest land (tooth 0) and root width = tool tip (space at 0.5)
                float yFlat = Y(yA) - 40 * k;
                FlatDim(g, ext, line, arrow1, fDim, X(-cr), X(cr), Y(yA), yFlat, k, "crest = " + F(c.crest), -1);
                FlatDim(g, ext, line, arrow1, fDim, X(0.5 - rw), X(0.5 + rw), Y(yF), yFlat, k, "tool tip = " + F(c.rootW), +1);

                // ---- tooth thickness on the pitch line (tooth 1)
                g.DrawLine(arrow2, X(1 - 0.25) + 1, Y(0), X(1 + 0.25) - 1, Y(0));
                TextH(g, "sx = " + F(c.sx), fDim, X(1), Y(0) - 14 * k);

                // ---- flank angle 2α in the space at 0.5 (apex below the root)
                double apexY = yF - rw / ta;
                float rr = (float)((yF - apexY + 0.18) * s);
                PointF apx = new PointF(X(0.5), Y(apexY));
                float sw = (float)(2 * c.alphaDeg);
                g.DrawArc(arrow2, apx.X - rr, apx.Y - rr, 2 * rr, 2 * rr, -90 - sw / 2, sw);
                TextH(g, (2 * c.alphaDeg).ToString("0.##", CultureInfo.InvariantCulture) + "°", fDim, X(0.5), apx.Y - rr - 12 * k);

                // ---- axis
                g.DrawLine(axisPen, xa - 250 * k, yAxis, xb + 230 * k, yAxis);
                string axisTxt = "WORM AXIS (not to scale)";
                SizeF axSz = g.MeasureString(axisTxt, fSmall);
                float txx = (xa + xb) / 2 - axSz.Width / 2;
                g.FillRectangle(Brushes.White, txx - 4 * k, yAxis - axSz.Height / 2, axSz.Width + 8 * k, axSz.Height);
                g.DrawString(axisTxt, fSmall, Brushes.DimGray, txx, yAxis - axSz.Height / 2);

                // ---- diameters (left)
                float xL1 = xa - 180 * k, xL2 = xa - 120 * k, xL3 = xa - 60 * k;
                g.DrawLine(ext, xL1 - 8 * k, Y(yA), xb + 160 * k, Y(yA));
                g.DrawLine(dashDot, xL2 - 8 * k, Y(0), xb + 110 * k, Y(0));
                g.DrawLine(ext, xL3 - 8 * k, Y(yF), xb + 160 * k, Y(yF));
                g.DrawLine(arrow2, xL1, Y(yA) + 1, xL1, yDimEnd);
                g.DrawLine(arrow2, xL2, Y(0) + 1, xL2, yDimEnd);
                g.DrawLine(arrow2, xL3, Y(yF) + 1, xL3, yDimEnd);
                TextV(g, "da1 = " + DIA + " " + F(c.da1), fDim, xL1, (Y(yA) + yAxis) / 2);
                TextV(g, "d1 = " + DIA + " " + F(c.d1), fDim, xL2, (Y(0) + yAxis) / 2);
                TextV(g, "df1 = " + DIA + " " + F(c.df1), fDim, xL3, (Y(yF) + yAxis) / 2);

                // ---- depths (right)
                float xR1 = xb + 45 * k, xR2 = xb + 100 * k, xR3 = xb + 155 * k;
                g.DrawLine(arrow2, xR1, Y(yA) + 1, xR1, Y(0) - 1);
                g.DrawLine(arrow2, xR2, Y(0) + 1, xR2, Y(yF) - 1);
                g.DrawLine(arrow2, xR3, Y(yA) + 1, xR3, Y(yF) - 1);
                TextV(g, "ha = " + F(c.ha), fDim, xR1, (Y(yA) + Y(0)) / 2);
                TextV(g, "hf = " + F(c.hf), fDim, xR2, (Y(0) + Y(yF)) / 2);
                TextV(g, "h = " + F(c.h), fDim, xR3, (Y(yA) + Y(yF)) / 2);

                // ---- legend
                float ly = area.Bottom - 30 * k, lx = area.Left + 14 * k;
                g.FillRectangle(wormFill, lx, ly, 22 * k, 14 * k); g.DrawRectangle(thin, lx, ly, 22 * k, 14 * k);
                g.DrawString("Worm, axial section", fSmall, Brushes.Black, lx + 28 * k, ly - 2 * k); lx += 165 * k;
                using (SolidBrush tb = new SolidBrush(Color.FromArgb(90, toolFill.Color)))
                    g.FillRectangle(tb, lx, ly, 22 * k, 14 * k);
                g.DrawRectangle(thin, lx, ly, 22 * k, 14 * k);
                g.DrawString("Lathe tool (tip width = space width at root)", fSmall, Brushes.Black, lx + 28 * k, ly - 2 * k); lx += 310 * k;
                g.DrawString("ZA worm (straight axial flanks)  ·  dimensions in mm  ·  not to scale",
                    fSmall, Brushes.Gray, lx, ly - 2 * k);

                if (c.df1 <= 0.5 * c.d1 || c.q < 6)
                    g.DrawString("Warning: very small worm diameter for this module (q = " + c.q.ToString("0.0", CultureInfo.InvariantCulture) + ")",
                        fDim, Brushes.Firebrick, area.Left + 14 * k, area.Top + 50 * k);
            }
        }

        static void FlatDim(Graphics g, Pen ext, Pen line, Pen arrow1, Font f, float x1, float x2,
                            float yFrom, float yDim, float k, string t, int side)
        {
            g.DrawLine(ext, x1, yFrom, x1, yDim - 8 * k);
            g.DrawLine(ext, x2, yFrom, x2, yDim - 8 * k);
            float a = 22 * k;
            g.DrawLine(line, x1, yDim, x2, yDim);
            g.DrawLine(arrow1, x1 - a, yDim, x1, yDim);
            g.DrawLine(arrow1, x2 + a, yDim, x2, yDim);
            SizeF sz = g.MeasureString(t, f);
            float tx = side < 0 ? x1 - a - sz.Width - 2 * k : x2 + a + 2 * k;
            g.FillRectangle(Brushes.White, tx, yDim - sz.Height / 2, sz.Width, sz.Height);
            g.DrawString(t, f, Brushes.Black, tx, yDim - sz.Height / 2);
        }

        static void TextH(Graphics g, string t, Font f, float x, float y)
        {
            SizeF sz = g.MeasureString(t, f);
            g.FillRectangle(Brushes.White, x - sz.Width / 2, y - sz.Height / 2, sz.Width, sz.Height);
            g.DrawString(t, f, Brushes.Black, x - sz.Width / 2, y - sz.Height / 2);
        }

        static void TextV(Graphics g, string t, Font f, float x, float y)
        {
            GraphicsState st = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(-90);
            SizeF sz = g.MeasureString(t, f);
            g.FillRectangle(Brushes.White, -sz.Width / 2 - 2, -sz.Height / 2, sz.Width + 4, sz.Height);
            g.DrawString(t, f, Brushes.Black, -sz.Width / 2, -sz.Height / 2);
            g.Restore(st);
        }
    }

    class MainForm : Form
    {
        ComboBox cbM, cbA;
        NumericUpDown nZ1, nZ2, nDa;
        Label lblInfo;
        DiagramPanel diagram;
        ListView list;

        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        static string N(double v) { return v.ToString("0.###", Inv); }
        static string F(double v) { return v.ToString("0.000", Inv); }

        public MainForm()
        {
            Text = "Module Worm (ISO / DIN 3975)";
            Font = new Font("Segoe UI", 10);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(1500, 950);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            FlowLayoutPanel bar = new FlowLayoutPanel();
            bar.Dock = DockStyle.Top; bar.Height = 52; bar.Padding = new Padding(8, 10, 8, 4);
            bar.WrapContents = false;

            bar.Controls.Add(MkLabel("Module m:"));
            cbM = new ComboBox(); cbM.Width = 110; cbM.DropDownStyle = ComboBoxStyle.DropDown; cbM.MaxDropDownItems = 30;
            List<double> all = new List<double>(Modules.Series1); all.AddRange(Modules.Series2); all.Sort();
            foreach (double v in all)
                cbM.Items.Add(N(v) + (Array.IndexOf(Modules.Series1, v) >= 0 ? "" : "   (series 2)"));
            bar.Controls.Add(cbM);

            bar.Controls.Add(MkLabel("  Starts z1:"));
            nZ1 = new NumericUpDown(); nZ1.Width = 55; nZ1.Minimum = 1; nZ1.Maximum = 8; nZ1.Value = 1;
            bar.Controls.Add(nZ1);

            bar.Controls.Add(MkLabel("  Tip dia. da1:"));
            nDa = new NumericUpDown(); nDa.Width = 85; nDa.Minimum = 1; nDa.Maximum = 2000; nDa.DecimalPlaces = 2;
            nDa.Increment = 0.5m; nDa.Value = 24;
            bar.Controls.Add(nDa);

            bar.Controls.Add(MkLabel("  α:"));
            cbA = new ComboBox(); cbA.Width = 60; cbA.DropDownStyle = ComboBoxStyle.DropDown;
            cbA.Items.AddRange(new object[] { "20", "14.5", "15", "25" });
            bar.Controls.Add(cbA);

            bar.Controls.Add(MkLabel("  Wheel teeth z2:"));
            nZ2 = new NumericUpDown(); nZ2.Width = 65; nZ2.Minimum = 10; nZ2.Maximum = 400; nZ2.Value = 30;
            bar.Controls.Add(nZ2);

            Button bCopy = new Button(); bCopy.Text = "Copy values"; bCopy.AutoSize = true;
            bCopy.Margin = new Padding(20, 1, 0, 0);
            bCopy.Click += delegate { CopyValues(); };
            bar.Controls.Add(bCopy);
            Button bSave = new Button(); bSave.Text = "Save image (PNG)"; bSave.AutoSize = true;
            bSave.Margin = new Padding(8, 1, 0, 0);
            bSave.Click += delegate { SavePng(); };
            bar.Controls.Add(bSave);

            lblInfo = MkLabel(""); lblInfo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblInfo.Margin = new Padding(16, 6, 0, 0);
            bar.Controls.Add(lblInfo);

            list = new ListView();
            list.Dock = DockStyle.Right; list.Width = 480;
            list.View = View.Details; list.FullRowSelect = true; list.GridLines = true;
            list.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            list.Columns.Add("Symbol", 75);
            list.Columns.Add("mm", 80, HorizontalAlignment.Right);
            list.Columns.Add("Description", 305);

            diagram = new DiagramPanel(); diagram.Dock = DockStyle.Fill;
            Controls.Add(diagram);
            Controls.Add(list);
            Controls.Add(bar);

            EventHandler upd = delegate { UpdateAll(); };
            cbM.SelectedIndexChanged += upd; cbM.TextUpdate += upd;
            cbA.SelectedIndexChanged += upd; cbA.TextUpdate += upd;
            nZ1.ValueChanged += upd; nZ2.ValueChanged += upd; nDa.ValueChanged += upd;
            nZ1.KeyUp += delegate { UpdateAll(); }; nZ2.KeyUp += delegate { UpdateAll(); }; nDa.KeyUp += delegate { UpdateAll(); };

            // command line: m z1 da1 z2 [alpha]
            string[] args = Environment.GetCommandLineArgs();
            cbM.Text = args.Length > 1 ? args[1] : "2";
            int iv; decimal dv;
            if (args.Length > 2 && int.TryParse(args[2], out iv)) nZ1.Value = Math.Max(1, Math.Min(8, iv));
            if (args.Length > 3 && decimal.TryParse(args[3], NumberStyles.Float, Inv, out dv)) nDa.Value = Math.Max(1, Math.Min(2000, dv));
            if (args.Length > 4 && int.TryParse(args[4], out iv)) nZ2.Value = Math.Max(10, Math.Min(400, iv));
            cbA.Text = args.Length > 5 ? args[5] : "20";
            UpdateAll();
        }

        static Label MkLabel(string t)
        {
            Label l = new Label(); l.Text = t; l.AutoSize = true; l.Margin = new Padding(3, 6, 3, 0);
            return l;
        }

        static double? ParseNum(string t)
        {
            if (t == null) return null;
            t = t.Trim().TrimStart('M', 'm').Trim().Replace(',', '.');
            int sp = t.IndexOf(' ');
            if (sp > 0) t = t.Substring(0, sp);
            double v;
            if (double.TryParse(t, NumberStyles.Float, Inv, out v) && v > 0) return v;
            return null;
        }

        void UpdateAll()
        {
            double? m = ParseNum(cbM.Text);
            double? a = ParseNum(cbA.Text);
            double da1 = (double)nDa.Value;
            list.Items.Clear();
            if (!m.HasValue || !a.HasValue || a.Value < 10 || a.Value > 30 || da1 - 4.4 * m.Value <= 0)
            {
                diagram.Calc = null; diagram.Invalidate();
                lblInfo.Text = (m.HasValue && da1 - 4.4 * m.Value <= 0) ? "da1 too small for this module" : "Enter valid values";
                lblInfo.ForeColor = Color.Firebrick;
                return;
            }
            WormCalc c = new WormCalc(m.Value, (int)nZ1.Value, da1, a.Value, (int)nZ2.Value);
            diagram.Calc = c;
            diagram.Title = "m " + N(c.m) + "  ·  z1 = " + c.z1 + "  ·  " + "\u00D8" + N(c.da1) + "   →   wheel z2 = " + c.z2 + "  (i = " + c.i.ToString("0.##", Inv) + ")";
            diagram.Invalidate();
            bool std = Array.IndexOf(Modules.Series1, m.Value) >= 0 || Array.IndexOf(Modules.Series2, m.Value) >= 0;
            lblInfo.Text = std ? "q = " + c.q.ToString("0.##", Inv) : "Non-standard module";
            lblInfo.ForeColor = std ? Color.DarkGreen : Color.DarkOrange;

            Row("m", c.m, "Axial module");
            RowS("z1", c.z1.ToString(), "Number of starts");
            RowS("α", N(c.alphaDeg) + "°", "Axial pressure angle (flank angle 2α = " + N(2 * c.alphaDeg) + "°)");
            Header("Worm");
            Row("da1", c.da1, "Tip diameter (blank)");
            Row("d1", c.d1, "Pitch (reference) diameter  = da1 − 2m");
            Row("df1", c.df1, "Root diameter  = d1 − 2.4m");
            RowS("q", c.q.ToString("0.###", Inv), "Diameter factor  = d1 / m");
            RowS("γ", c.gammaDeg.ToString("0.000", Inv) + "°", "Lead angle  = atan(z1·m / d1)");
            Row("px", c.px, "Axial pitch  = π·m");
            Row("pz", c.pz, "Lead  = z1·π·m");
            Row("ha", c.ha, "Addendum  = m");
            Row("hf", c.hf, "Dedendum  = 1.2·m");
            Row("h", c.h, "Whole depth  = 2.2·m");
            Row("sx", c.sx, "Axial tooth thickness on d1  = px/2");
            Row("sn", c.sn, "Normal tooth thickness  = sx·cos γ");
            Row("mn", c.mn, "Normal module  = m·cos γ");
            Row("crest", c.crest, "Top land width (axial)");
            Row("b1", c.b1, "Recommended worm thread length (approx.)");
            Header("Worm wheel");
            Row("d2", c.d2, "Pitch diameter  = z2·m");
            Row("da2", c.da2, "Throat diameter  = d2 + 2m");
            Row("de2", c.de2, "Outside diameter (approx.)  = da2 + m");
            Row("df2", c.df2, "Root diameter  = d2 − 2.4m");
            Row("rk", c.rThroat, "Throat (gorge) radius  = d1/2 − m");
            Row("b2", c.b2, "Face width (approx.)  ≈ 0.75·da1");
            Row("a", c.a, "Center distance  = (d1 + d2) / 2");
            RowS("i", c.i.ToString("0.###", Inv), "Ratio  = z2 / z1");
            Header("Lathe");
            Row("pz", c.pz, "Lead to set on the lathe");
            Row("tool tip", c.rootW, "Tool tip flat width  = px/2 − 2.4m·tan α");
            RowS("tool", N(2 * c.alphaDeg) + "°", "Tool included angle; side clearance > γ = " + c.gammaDeg.ToString("0.0", Inv) + "°");
            Row("2·h", c.infeedDia, "Total infeed on diameter");
            Row("h/cos α", c.compound, "Compound slide @" + N(c.alphaDeg) + "° total infeed");
            Row("dw", c.dw, "Best wire size  = px / (2·cos α)");
            Row("M", c.M3w, "Measurement over 3 wires (lead angle neglected)");
        }

        void Row(string sym, double v, string desc) { RowS(sym, F(v), desc); }

        void RowS(string sym, string v, string desc)
        {
            list.Items.Add(new ListViewItem(new string[] { sym, v, desc }));
        }

        void Header(string text)
        {
            list.Items.Add(new ListViewItem(new string[] { "", "", "" }));
            ListViewItem it = new ListViewItem(new string[] { "", "", text });
            it.Font = new Font(list.Font, FontStyle.Bold);
            list.Items.Add(it);
        }

        void CopyValues()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(diagram.Title);
            foreach (ListViewItem it in list.Items)
                if (it.SubItems[0].Text.Length == 0 && it.SubItems[2].Text.Length > 0)
                    sb.AppendLine().AppendLine(it.SubItems[2].Text);
                else if (it.SubItems[0].Text.Length > 0)
                    sb.AppendLine(it.SubItems[0].Text + "\t" + it.SubItems[1].Text + "\t" + it.SubItems[2].Text);
            Clipboard.SetText(sb.ToString());
        }

        void SavePng()
        {
            if (diagram.Calc == null) return;
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG image|*.png";
                dlg.FileName = "worm_m" + N(diagram.Calc.m) + "_z" + diagram.Calc.z1 + "_z" + diagram.Calc.z2 + ".png";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                Rectangle r = new Rectangle(0, 0, Math.Max(diagram.Width, 1100), Math.Max(diagram.Height, 800));
                using (Bitmap bmp = new Bitmap(r.Width, r.Height))
                {
                    using (Graphics g = Graphics.FromImage(bmp)) diagram.Draw(g, r);
                    bmp.Save(dlg.FileName, ImageFormat.Png);
                }
            }
        }
    }

    static class Program
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main()
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
