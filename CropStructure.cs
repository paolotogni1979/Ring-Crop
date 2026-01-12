using System;
using System.Collections.Generic;
using System.Linq;
using VMS.TPS.Common.Model.API;

public class CropStructure
{
    //public Structure BODY { get; private set; }

    /// <summary>
    /// Creates multiple concentric rings around a structure.
    /// </summary>
    /// <param name="ss">The StructureSet containing the original structure</param>
    /// <param name="originalStructureName">The name of the original structure</param>
    /// <param name="ringSizes">Comma-separated string of distances (e.g., "5,15,35") in mm</param>
    /// <param name="margin"> Margin between PTV and first outer ring in mm</param>
    /// <returns>List of newly created ring structures</returns>
    public List<string> CropStruct(StructureSet ss, string str_hi, string str_lo, double margin)
    {

        // Find the PTV structure
        Structure Str_Lo = ss.Structures.FirstOrDefault(s => s.Id == str_lo);
        var color = Str_Lo.Color;  // get str color
        string type = Str_Lo.DicomType; //get str type
        Structure Str_Hi = ss.Structures.FirstOrDefault(s => s.Id == str_hi);


        if (Str_Lo == null || Str_Lo.IsEmpty)
            throw new ApplicationException($"Structure '{str_lo}' not found or empty.");
        if (Str_Hi == null || Str_Hi.IsEmpty)
            throw new ApplicationException($"Structure '{str_hi}' not found or empty.");

        // Create the crop SegmentVolume in memory
        Structure crop_str = ss.AddStructure("CONTROL", "Crop_str");
        crop_str.SegmentVolume = Str_Hi.Margin(margin);

        Structure Str_Lo_CROPPED = ss.AddStructure(type, str_lo + "_CROPPED"); // assign original type
        Str_Lo_CROPPED.Color = color; // assign original color
        Str_Lo_CROPPED.SegmentVolume = Str_Lo.SegmentVolume.And(crop_str.Not());


        // check if _ORIG structure already exist
        bool structureExists = ss.Structures.Any(s => s.Id.Equals(str_lo + "_ORIG", StringComparison.OrdinalIgnoreCase));

        if (structureExists)
        {
            Str_Lo.Id = str_lo + "_DELETE";
        }
        else
        {
            Str_Lo.Id = str_lo + "_ORIG";
        }

        // rename structures       
        Str_Lo_CROPPED.Id = Str_Lo_CROPPED.Id.Substring(0, Str_Lo_CROPPED.Id.Length - 8);
        
        //remove crop structure
        Structure structureToDelete = ss.Structures
                .Where(s => s.Id == "Crop_str")
                .ToList()
                .FirstOrDefault();

        if (structureToDelete != null)
        {
            ss.RemoveStructure(structureToDelete);
        }
        Structure structureToDelete2 = ss.Structures
                .Where(s => s.Id == str_lo + "_DELETE")
                .ToList()
                .FirstOrDefault();

        if (structureToDelete2 != null)
        {
            ss.RemoveStructure(structureToDelete2);
        }

        //if (Str_Lo_PLAN.Id.EndsWith("_PLAN_PLAN"))
        //{
        //    // remove Str_Lo structure
        //    structureToDelete = Str_Lo;

        //    if (structureToDelete != null)
        //    {
        //        ss.RemoveStructure(structureToDelete);
        //    }
        //    Str_Lo_PLAN.Id = Str_Lo_PLAN.Id.Substring(0, Str_Lo_PLAN.Id.Length - 5);
        //}

        List<string> RR = new List<string> { "Crop", "Struct" };
        return RR;
    }
}



