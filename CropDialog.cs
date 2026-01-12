using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using VMS.TPS.Common.Model.API;

namespace Crop_and_Rings
{
    public class CropDialog : Form
    {
        public ComboBox Combo1 { get; private set; }
        public ComboBox Combo2 { get; private set; }
        public ComboBox Combo3 { get; private set; }
        public ComboBox Combo4 { get; private set; }

        public TextBox Text1 { get; private set; }
        public TextBox Text2 { get; private set; }
        public TextBox Text3 { get; private set; }
        public TextBox Text4 { get; private set; }
        public TextBox Text5 { get; private set; }
        public TextBox Text6 { get; private set; }
        public Button Button_Crop { get; private set; }
        public Button Button_Close { get; private set; }

        public CropDialog(List<string> structureIds)
        {
            this.Text = "Crop Configuration";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Width = 400; // 330;
            this.Height = 350;

            Label labelRow1 = new Label { Text = "PTV High     :", Left = 20, Top = 45, Width = 80 };
            Label labelRow2 = new Label { Text = "PTV Interm 1 :", Left = 20, Top = 95, Width = 80 };
            Label labelRow3 = new Label { Text = "PTV Interm 2 :", Left = 20, Top = 145, Width = 80 };
            Label labelRow4 = new Label { Text = "PTV Low      :", Left = 20, Top = 195, Width = 80 };
            Label labelColumn1 = new Label { Text = "PTV :", Left = 130, Top = 15, Width = 60 };
            Label labelColumn2 = new Label { Text = "Margins :", Left = 230, Top = 15, Width = 60 };

            Combo1 = new ComboBox { Left = 100, Top = 40, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            Combo2 = new ComboBox { Left = 100, Top = 90, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            Combo3 = new ComboBox { Left = 100, Top = 140, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            Combo4 = new ComboBox { Left = 100, Top = 190, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };

            Text1 = new TextBox { Left = 230, Top = 65, Width = 30, Text = "3" };
            Text2 = new TextBox { Left = 230, Top = 115, Width = 30, Text = "3" };
            Text3 = new TextBox { Left = 230, Top = 165, Width = 30, Text = "3" };
            Text4 = new TextBox { Left = 265, Top = 65, Width = 30, Text = "5" };
            Text5 = new TextBox { Left = 290, Top = 165, Width = 30, Text = "5" };
            Text6 = new TextBox { Left = 315, Top = 115, Width = 30, Text = "5" };

            // Create buttons
            Button_Crop = new Button
            {
                Text = "Crop Structures",
                Left = 20,
                Top = 250,
                Width = 90,
                Height = 40
            };
            Button_Crop.Click += Button_Crop_Click;

            Button_Close = new Button
            {
                Text = "Close",
                Left = 130,
                Top = 250,
                Width = 90,
                Height = 40
            };
            Button_Close.Click += Button_Close_Click;

            // draw lines for margins
            AddBracketLabels(Combo1, Text1);
            AddBracketLabels(Combo2, Text2);
            AddBracketLabels(Combo3, Text3);
            AddBracketLabels(Combo1, Text4);
            AddBracketLabels(Combo2, Text5);
            AddBracketLabels(Combo1, Text6);

            AddBracketLabels_rev(Text1, Combo2);
            AddBracketLabels_rev(Text2, Combo3);
            AddBracketLabels_rev(Text3, Combo4);
            AddBracketLabels_rev(Text4, Combo3);
            AddBracketLabels_rev(Text5, Combo4);
            AddBracketLabels_rev(Text6, Combo4);

            // Sample items (replace with actual options)

            Combo1.Items.AddRange(structureIds.ToArray());
            this.Controls.Add(Combo1);
            Combo2.Items.AddRange(structureIds.ToArray());
            this.Controls.Add(Combo2);
            Combo3.Items.AddRange(structureIds.ToArray());
            this.Controls.Add(Combo3);
            Combo4.Items.AddRange(structureIds.ToArray());
            this.Controls.Add(Combo4);

            this.Controls.Add(labelRow1);
            this.Controls.Add(labelRow2);
            this.Controls.Add(labelRow3);
            this.Controls.Add(labelRow4);
            this.Controls.Add(labelColumn1);
            this.Controls.Add(labelColumn2);
            
            this.Controls.Add(Text1);
            this.Controls.Add(Text2);
            this.Controls.Add(Text3);
            this.Controls.Add(Text4);
            this.Controls.Add(Text5);
            this.Controls.Add(Text6);

            this.Controls.Add(Button_Crop);
            this.Controls.Add(Button_Close);
        }
        
        private void Button_Crop_Click(object sender, EventArgs e)
        {
            // Optional: validate input here
            this.DialogResult = DialogResult.OK; // closes the dialog
            this.Close();
        }
        
        private void Button_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddBracketLabels(Control left, Control right)
        {
            int yLeft = left.Top + left.Height/2 ;
            int yRight = right.Top;
            int xLeft = left.Right;
            int xRight = right.Left + right.Width/2;

            int midX = xRight; // + right.Width/2;
            int thickness = 2;

            // Horizontal from left
            Label h1 = new Label
            {
                BorderStyle = BorderStyle.FixedSingle,
                Left = xLeft,
                Top = yLeft,
                Width = midX - xLeft,
                Height = thickness
            };

            // Vertical
            Label v = new Label
            {
                BorderStyle = BorderStyle.FixedSingle,
                Left = midX,
                Top = Math.Min(yLeft, yRight),
                Width = thickness,
                Height = Math.Abs(yRight - yLeft)
            };


            this.Controls.Add(h1);
            this.Controls.Add(v);
            //this.Controls.Add(h2);

            h1.SendToBack();
            v.SendToBack();
            //h2.SendToBack();
        }
        private void AddBracketLabels_rev(Control right, Control left)
        {
            int yRight = right.Bottom;
            int yLeft = left.Top + left.Height / 2;

            int xRight = right.Left + right.Width / 2;
            int xLeft = left.Right;
          

            int midX = xRight; // + right.Width/2;
            int thickness = 2;

            // Horizontal from left
            Label h1 = new Label
            {
                BorderStyle = BorderStyle.FixedSingle,
                Left = xLeft,
                Top = yLeft,
                Width = midX - xLeft,
                Height = thickness
            };

            // Vertical
            Label v = new Label
            {
                BorderStyle = BorderStyle.FixedSingle,
                Left = midX,
                Top = Math.Min(yLeft, yRight),
                Width = thickness,
                Height = Math.Abs(yRight - yLeft)
            };

            // Horizontal to right
            //Label h2 = new Label
            //{
            //    BorderStyle = BorderStyle.FixedSingle,
            //    Left = midX,
            //    Top = yRight,
            //    Width = xRight - midX,
            //    Height = thickness
            //};

            this.Controls.Add(h1);
            this.Controls.Add(v);
            //this.Controls.Add(h2);

            h1.SendToBack();
            v.SendToBack();
            //h2.SendToBack();
        }

    }
}
