using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using VMS.TPS.Common.Model.API;

public class RingCreator
{
    public Structure BODY { get; private set; }

    /// <summary>
    /// Creates multiple concentric rings around a structure.
    /// </summary>
    /// <param name="ss">The StructureSet containing the original structure</param>
    /// <param name="originalStructureName">The name of the original structure</param>
    /// <param name="ringSizes">Comma-separated string of distances (e.g., "5,15,35") in mm</param>
    /// <param name="margin"> Margin between PTV and first outer ring in mm</param>
    /// <returns>List of newly created ring structures</returns>
    public List<string> CreateRings(StructureSet ss, string originalStructureId, List<double> ringSizes, string type, double margin, Color color)
    {

        List<string> ringId_list = new List<string>();
        List<Structure> rings = new List<Structure>();
        var structures = ss.Structures.ToList();  // Create List to use it in foreach without errors

        // create outer rings
        if (type == "outer")
        {
            List<double> dists = ringSizes;
            dists.Insert(0, margin);   // insert margin  at index 0
            foreach (double distance in dists)
            {
                string ringId = $"{originalStructureId}_Ring_out_{distance.ToString()}mm";
                ringId_list.Add(ringId);
                Structure ring = ss.AddStructure("CONTROL", ringId);
                
                // crop new structures outside the BODY
                foreach (var str in structures)
                {
                    if (str.Id == originalStructureId)
                    {
                        ring.SegmentVolume = str.Margin(distance);
                        // Crop rings outside body
                        Structure body = ss.Structures.First(s => s.Id == "BODY");
                        ring.SegmentVolume = ring.SegmentVolume.And(body);
                    }
                }
                rings.Add(ring);
            }

            // Crop Rings
            var Nr_rings = rings.Count();
            for (int ii = 1; ii < Nr_rings; ii++)
            {
                rings[Nr_rings - ii].SegmentVolume = rings[Nr_rings - ii].SegmentVolume.And(rings[Nr_rings - ii - 1].SegmentVolume.Not());
                rings[Nr_rings - ii].Color = color;
            }
            
            // delete first ring (margin)
            Structure structureToDelete = ss.Structures
                .Where(s => s.Id == rings[0].Id)
                .ToList()
                .FirstOrDefault();

            if (structureToDelete != null)
            {
                ss.RemoveStructure(structureToDelete);
            }

            ringId_list.RemoveAt(0); // remove the ring create for margin
        }
        else if (type == "inner")
        {
            
            List<double> dists = ringSizes;
            dists.Insert(0, 0);   // insert margin  at index 0
            foreach (double distance in dists)
            {
                string ringId = $"{originalStructureId}_R_in_{distance.ToString()}";
                ringId_list.Add(ringId);
                Structure ring = ss.AddStructure("CONTROL", ringId);
                foreach (var str in structures)
                {
                    if (str.Id == originalStructureId)
                    {
                        ring.SegmentVolume = str.Margin(-distance);
                        // Crop rings outside body
                        Structure body = ss.Structures.First(s => s.Id == "BODY");
                        ring.SegmentVolume = ring.SegmentVolume.And(body);
                    }
                }
                rings.Add(ring);
            }

            var Nr_rings = rings.Count();
            
            for (int ii = 0; ii < Nr_rings-1; ii++)
            {
                rings[ii].SegmentVolume = rings[ii].SegmentVolume.And(rings[ii + 1].SegmentVolume.Not());
                rings[ii].Color = color;
                Structure s = ss.Structures
                    .Where(x => x.Id == rings[ii].Id)
                    .ToList()
                    .FirstOrDefault();

                if (s != null)
                {
                    s.Id = $"{originalStructureId}_Ring_in_{ringSizes[ii + 1].ToString()}mm";
                }
            }
           
            // delete first ring (no margin)
            Structure structureToDelete = ss.Structures
                .Where(s => s.Id == rings[Nr_rings - 1].Id)
                .ToList()
                .FirstOrDefault();

            if (structureToDelete != null)
            {
                ss.RemoveStructure(structureToDelete);
            }
        }
        else { MessageBox.Show("Wrong Ring Type!"); }

        return ringId_list;
    }
}



