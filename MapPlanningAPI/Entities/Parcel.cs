using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;

namespace MapPlanningAPI.Entities
{
    public class Parcel
    {
        public int Id { get; set; }

        [Column("ada_no")]
        public int CityBlock { get; set; }

        [Column("parsel_no")]
        public int ParcelNo { get; set; }

        [Column("alan")]
        public decimal Area { get; set; }

        [Column("geom")]
        public Geometry Geometry { get; set; } = null!;
    }
}
