using Microsoft.AspNetCore.Mvc;

namespace LocationTEch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VenuesController : ControllerBase
{
    private static readonly List<Venue> Venues = new List<Venue>
    {
        new Venue { ID = 1, Name = "Mansehra View Point", Lat = 34.3300, Lng = 73.1968, Type = "Tourist" },
        new Venue { ID = 2, Name = "Balakot River View Point", Lat = 34.5300, Lng = 73.3568, Type = "Restaurant" },
        new Venue { ID = 3, Name = "Abbottabad View Point", Lat = 34.4800, Lng = 73.4968, Type = "Tourist" },
        new Venue { ID = 4, Name = "Muzzaffarabad River View Point", Lat = 34.6300, Lng = 73.568, Type = "Restaurant" }
    };

    [HttpGet]
    public IActionResult GetVenues()
    {
        var formattedVenues = new
        {
            type = "FeatureCollection",
            features = Venues.Select(v => new
            {
                type = "Feature",
                geometry = new
                {
                    type = "Point",
                    coordinates = new[] { v.Lng, v.Lat }
                },
                properties = new
                {
                    v.ID, v.Name, v.Type
                }
            })
        };
        return Ok(formattedVenues);
    }

    [HttpGet("{id}")]
    public IActionResult GetVenueById(int id)
    {
        var venue = Venues.FirstOrDefault(v => v.ID == id);
        if (venue == null)
        {
            return NotFound(new { message = $"Venue with ID {id} not found." });
        }
        return Ok(venue);
    }
}

public class Venue
{
    public int ID { get; set; }
    public string Name { get; set; } = "";
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string Type { get; set; } = "";
}