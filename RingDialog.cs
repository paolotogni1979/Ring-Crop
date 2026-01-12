using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Forms;
using VMS.TPS.Common.Model.API;

namespace Crop_and_Rings
{
    public class RingDialog : Form
    {
        public ComboBox Combo1 { get; private set; }
        public ComboBox Combo2 { get; private set; }
        public TextBox Text1 { get; private set; }
        public TextBox Text2 { get; private set; }
        public TextBox Text3 { get; private set; }
        public TextBox Text4 { get; private set; }
        public TextBox Text5 { get; private set; }
        public TextBox Text6 { get; private set; }
        public Button Button_Rings { get; private set; }
        public Button Button_Close { get; private set; }

        public RingDialog(List<string> structureIds)
        {
            this.Text = "Ring Configuration";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Width = 620;
            this.Height = 250;

            
            Label labelRow1 = new Label { Text = "PTV High Dose :", Left = 20, Top = 45, Width = 60 };
            Label labelRow2 = new Label { Text = "PTV Low Dose :", Left = 20, Top = 95, Width = 60 };
            Label labelColumn1 = new Label { Text = "PTV :", Left = 130, Top = 15, Width = 60 };
            Label labelColumn2 = new Label { Text = "Outer :", Left = 310, Top = 15, Width = 60 };
            Label labelColumn3 = new Label { Text = "Margin :", Left = 420, Top = 15, Width = 60 };
            Label labelColumn4 = new Label { Text = "Inner :", Left = 520, Top = 15, Width = 60 };

            Combo1 = new ComboBox { Left = 90, Top = 40, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            Combo2 = new ComboBox { Left = 90, Top = 90, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };

            Text1 = new TextBox { Left = 270, Top = 40, Width = 100, Text = "10, 20" };
            Text2 = new TextBox { Left = 380, Top = 40, Width = 100, Text = "5" };
            Text3 = new TextBox { Left = 490, Top = 40, Width = 100, Text = "10" };

            Text4 = new TextBox { Left = 270, Top = 90, Width = 100, Text = "15, 35" };
            Text5 = new TextBox { Left = 380, Top = 90, Width = 100, Text = "5" };
            Text6 = new TextBox { Left = 490, Top = 90, Width = 100, Text = "10" };
            

            // Create buttons
            Button_Rings = new Button
            {
                Text = "Create Rings",
                Left = 200,
                Top = 150,
                Width = 100
            };
            Button_Rings.Click += Button_Rings_Click;

            Button_Close = new Button
            {
                Text = "Close",
                Left = 320,
                Top = 150,
                Width = 100
            };
            Button_Close.Click += Button_Close_Click;


            // Sample items (replace with actual options)

        Combo1.Items.AddRange(structureIds.ToArray());
        Combo2.Items.AddRange(structureIds.ToArray());

        this.Controls.Add(labelRow1);
        this.Controls.Add(labelRow2);
        this.Controls.Add(labelColumn1);
        this.Controls.Add(labelColumn2);
        this.Controls.Add(labelColumn3);
        this.Controls.Add(labelColumn4);
        this.Controls.Add(Combo1);
        this.Controls.Add(Combo2);
        this.Controls.Add(Text1); 
        this.Controls.Add(Text2);
        this.Controls.Add(Text3);
        this.Controls.Add(Text4);
        this.Controls.Add(Text5);
        this.Controls.Add(Text6);
        this.Controls.Add(Button_Rings);
        this.Controls.Add(Button_Close);
        }
        private void Button_Rings_Click(object sender, EventArgs e)
        {
            // Optional: validate input here
            this.DialogResult = DialogResult.OK; // closes the dialog
            this.Close();
        }
        private void Button_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
