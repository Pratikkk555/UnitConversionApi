using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;
using static UnitConversionApi.Models.Models;

namespace UnitConversionApi.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class UnitsController : ControllerBase
{
    private readonly IUnitConversionService _service;

    public UnitsController(IUnitConversionService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UnitInfo>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<UnitInfo>> GetUnits([FromQuery] string? category = null)
        => Ok(_service.GetSupportedUnits(category));

    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> GetCategories()
        => Ok(_service.GetCategories());
}


