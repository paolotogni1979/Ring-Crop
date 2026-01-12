using System;
using System.Windows.Forms;

namespace Crop_and_Rings
{
    public class StartDialog : Form
    {
        public Button Button_Crop { get; private set; }
        public Button Button_Rings { get; private set; }
        public Button Button_Close { get; private set; }

        public StartDialog()
        {
            this.Text = "Crop & Rings";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Width = 260;
            this.Height = 120;
                       
            
            // Create buttons
            Button_Crop = new Button
            {
                Text = "Crop Structures",
                Left = 20,
                Top = 25,
                Width = 90,
                Height = 40
            };
            Button_Crop.Click += Button_Crop_Click;

            Button_Rings = new Button
            {
                Text = "Create Rings",
                Left = 130,
                Top = 25,
                Width = 90,
                Height = 40
            };
            Button_Rings.Click += Button_Rings_Click;

            Button_Close = new Button
            {
                Text = "Close",
                Left = 240,
                Top = 250,
                Width = 90,
                Height = 40
            };
            Button_Close.Click += Button_Close_Click;


            this.Controls.Add(Button_Crop);
            this.Controls.Add(Button_Rings);
            this.Controls.Add(Button_Close);
        }
        
        private void Button_Crop_Click(object sender, EventArgs e)
        {
            // Optional: validate input here
            this.DialogResult = DialogResult.Yes; // closes the dialog
            this.Close();
        }
        private void Button_Rings_Click(object sender, EventArgs e)
        {
            // Optional: validate input here
            this.DialogResult = DialogResult.No; // closes the dialog
            this.Close();
        }

        private void Button_Close_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

    }
}
