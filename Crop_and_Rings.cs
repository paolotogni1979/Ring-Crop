using Crop_and_Rings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Media;
using VMS.TPS.Common.Model.API;
using VMS.TPS.Common.Model.Types;


// TODO: Replace the following version attributes by creating AssemblyInfo.cs. You can do this in the properties of the Visual Studio project.
[assembly: AssemblyVersion("1.0.3.0")]
[assembly: AssemblyFileVersion("1.0.3.0")]
[assembly: AssemblyInformationalVersion("1.0")]

// TODO: Uncomment the following line if the script requires write access.
[assembly: ESAPIScript(IsWriteable = true)]

namespace VMS.TPS
{
  public class Script
  {
    public Script()
    {
    }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Execute(ScriptContext context /*, System.Windows.Window window, ScriptEnvironment environment*/)
        {

            // TODO : Add here the code that is called when the script is launched from Eclipse.

            // get open patient
            Patient patient = null;          
            if (context.Patient == null)
            {
                MessageBox.Show("No Patient open!");
                return;
            }
            else
            {
                patient = context.Patient;
            }

            // get active plan
            PlanningItem plan = null;
            if (context.PlanSetup != null)
            {
                plan = context.PlanSetup;
            }
            else
            {
                MessageBox.Show("No Plan open!");
                return;
            }

            StructureSet SS = plan.StructureSet;
            var structures = SS.Structures.ToList();  // Create List to use it in foreach without errors
            List<string> structureIds = structures.Select(s => s.Id).ToList();
            //DialogResult result = DialogResult.OK;

            /////////////////////////////////// Allow modifications //////////////////////////////////
            patient.BeginModifications();
            //////////////////////////////////////////////////////////////////////////////////////////

            // call Start Dialog Window
            var start_dialog = new StartDialog();
            var result = start_dialog.ShowDialog();
            
            if (result == DialogResult.Yes)   // Crop Structure
            {
                // call ring dialog window
                var crop_dialog = new CropDialog(structureIds);
                var res = crop_dialog.ShowDialog();

                string PTV_Hi  = crop_dialog.Combo1.SelectedItem?.ToString();
                string PTV_Int1 = crop_dialog.Combo2.SelectedItem?.ToString();
                string PTV_Int2 = crop_dialog.Combo3.SelectedItem?.ToString();
                string PTV_Low = crop_dialog.Combo4.SelectedItem?.ToString();

                double Margin_Hi_Int1  = Convert.ToDouble(crop_dialog.Text1.Text);
                double Margin_Int1_Int2 = Convert.ToDouble(crop_dialog.Text2.Text);
                double Margin_Int2_Low = Convert.ToDouble(crop_dialog.Text3.Text);
                double Margin_Hi_Int2 = Convert.ToDouble(crop_dialog.Text4.Text);
                double Margin_Int1_Low = Convert.ToDouble(crop_dialog.Text5.Text);
                double Margin_Hi_Low  = Convert.ToDouble(crop_dialog.Text6.Text);

                CropStructure crop_structure = new CropStructure();
                if (PTV_Hi != null && PTV_Int1 != null)
                {
                    crop_structure.CropStruct(SS, PTV_Hi, PTV_Int1, Margin_Hi_Int1);  // Crop
                }
                if (PTV_Int1!= null && PTV_Int2 != null)
                {
                    crop_structure.CropStruct(SS, PTV_Int1, PTV_Int2, Margin_Int1_Int2);  // Crop
                }
                if (PTV_Int2!= null && PTV_Low != null)
                {
                    crop_structure.CropStruct(SS, PTV_Int2, PTV_Low, Margin_Int2_Low);  // Crop
                }
                if (PTV_Hi != null && PTV_Int2 != null)
                {
                    crop_structure.CropStruct(SS, PTV_Hi, PTV_Int2, Margin_Hi_Int2);  // Crop
                }
                if (PTV_Int1 != null && PTV_Low != null)
                {
                    crop_structure.CropStruct(SS, PTV_Int1, PTV_Low, Margin_Int1_Low);  // Crop
                }
                if (PTV_Hi != null && PTV_Low != null)
                {
                    crop_structure.CropStruct(SS, PTV_Hi, PTV_Low, Margin_Hi_Low);  // Crop
                }

            }
            else if (result == DialogResult.No) // Ring Creator
            {
                // call ring dialog window
                var ring_dialog = new RingDialog(structureIds);
                var res = ring_dialog.ShowDialog();

                // get values from dialog
                var PTV_Hi = ring_dialog.Combo1.SelectedItem?.ToString();
                var PTV_Low = ring_dialog.Combo2.SelectedItem?.ToString();
                //var Rings_panev_Outer = dialog.Text1.Text;
                List<double> Rings_PTV_Hi_Outer = ring_dialog.Text1.Text
                    .Split(',')
                    .Select(double.Parse)
                    .ToList();
                var Margin_PTV_Hi = Convert.ToDouble(ring_dialog.Text2.Text);
                List<double> Rings_PTV_Hi_Inner = ring_dialog.Text3.Text
                    .Split(',')
                    .Select(double.Parse)
                    .ToList(); ;
                List<double> Rings_PTV_Low_Outer = ring_dialog.Text4.Text
                    .Split(',')
                    .Select(double.Parse)
                    .ToList(); ;
                var Margin_PTV_Low = Convert.ToDouble(ring_dialog.Text5.Text);
                List<double> Rings_PTV_Low_Inner = ring_dialog.Text6.Text
                    .Split(',')
                    .Select(double.Parse)
                    .ToList();

                // Create Rings
                RingCreator ring_creator = new RingCreator();
                List<string> PTV_Hi_Rings_Outer = new List<string>();
                List<string> PTV_Hi_Rings_Inner = new List<string>();
                List<string> PTV_Low_Rings_Outer = new List<string>();
                List<string> PTV_Low_Rings_Inner = new List<string>();

                if (PTV_Low != null)
                {
                    PTV_Low_Rings_Outer = ring_creator.CreateRings(SS, PTV_Low, Rings_PTV_Low_Outer, "outer", Margin_PTV_Low, Colors.MediumPurple);  // Rings PTV panev Outer
                    PTV_Low_Rings_Inner = ring_creator.CreateRings(SS, PTV_Low, Rings_PTV_Low_Inner, "inner", 0, Colors.DarkMagenta);  // Rings PTV panev Inner
                }
                if (PTV_Hi != null)
                {
                    PTV_Hi_Rings_Outer = ring_creator.CreateRings(SS, PTV_Hi, Rings_PTV_Hi_Outer, "outer", Margin_PTV_Hi, Colors.LightSkyBlue);  // Rings PTV prostata outer
                    PTV_Hi_Rings_Inner = ring_creator.CreateRings(SS, PTV_Hi, Rings_PTV_Hi_Inner, "inner", 0, Colors.DeepSkyBlue);  // Rings PTV prostata outer
                }

                // Crop Rings
                RingCrop ring_crop = new RingCrop();

                if (PTV_Hi != null)
                {
                    // get last ring size for cropping
                    double crop_size = Rings_PTV_Hi_Outer[Rings_PTV_Hi_Outer.Count - 1];
                    PTV_Low_Rings_Outer = ring_crop.RingsCrop(SS, PTV_Low_Rings_Outer, PTV_Hi, crop_size);  // Rings PTV panev Outer
                }

            }
            else 
            {
                //Close();
            }
        }
  }
}