using MapPlanningAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.IO;

namespace MapPlanningAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize] // Uncomment to require authentication for all endpoints
    public class ParcelsController : ControllerBase
    {
        private readonly IParcelService _parcelService;

        public ParcelsController(IParcelService parcelService)
        {
            _parcelService = parcelService;
        }

        [HttpGet("{ada}/{parsel}")]
        public async Task<IActionResult> GetParcel(int ada, int parsel)
        {
            var parcel = await _parcelService.GetParcelAsync(ada, parsel);

            if (parcel == null)
            {
                return NotFound($"Parcel not found for Ada: {ada}, Parsel: {parsel}");
            }

            // Simple GeoJSON serialization of the geometry
            var geoJsonWriter = new GeoJsonWriter();
            var geometryGeoJson = geoJsonWriter.Write(parcel.Geometry);

            var response = new
            {
                parcel.Id,
                parcel.CityBlock,
                parcel.ParcelNo,
                parcel.Area,
                Geometry = geometryGeoJson // Returns the geometry as a GeoJSON string/object
            };

            return Ok(response);
        }
    }
}
