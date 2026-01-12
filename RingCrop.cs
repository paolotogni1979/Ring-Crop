using System;
using System.Collections.Generic;
using System.Linq;
using VMS.TPS.Common.Model.API;

public class RingCrop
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
    public List<string> RingsCrop(StructureSet ss, List<string> ringId_list, string PTV_id, double crop_size)
    {
        
        // Find the PTV structure
        Structure ptv = ss.Structures.FirstOrDefault(s => s.Id == PTV_id);
        
        if (ptv == null || ptv.IsEmpty)
            throw new ApplicationException($"PTV '{PTV_id}' not found or empty.");

        // Create the crop SegmentVolume in memory
        Structure crop_str = ss.AddStructure("CONTROL", "Crop_str");
        crop_str.SegmentVolume = ptv.Margin(crop_size);
     
        List<Structure> rings = new List<Structure>();
        
        foreach(var ringId in ringId_list)
        {        
            Structure ring_str = ss.Structures.First(s => s.Id == ringId);
            ring_str.SegmentVolume = ring_str.SegmentVolume.And(crop_str.Not());
            //ring_str.Color = Colors.Cyan;
            rings.Add(ring_str);
        }

        //remove crop structure
        Structure structureToDelete = ss.Structures
            .Where(s => s.Id == crop_str.Id)
            .ToList()
            .FirstOrDefault();

        if (structureToDelete != null)
        {
            ss.RemoveStructure(structureToDelete);
        }

        return ringId_list;  // return cropped ring list
    }



}



