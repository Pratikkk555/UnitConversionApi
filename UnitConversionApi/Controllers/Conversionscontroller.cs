using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;
using static UnitConversionApi.Models.Models;

namespace UnitConversionApi.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class ConversionsController : ControllerBase
{
    private readonly IUnitConversionService _service;
    private readonly ILogger<ConversionsController> _logger;

    public ConversionsController(IUnitConversionService service, ILogger<ConversionsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ConversionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ConversionResult> Convert([FromBody] ConversionRequest request)
    {
        try
        {
            var result = _service.Convert(request);
            _logger.LogInformation(
                "Converted {Value} {From} → {Output} {To}",
                request.Value, request.FromUnit, result.OutputValue, request.ToUnit);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid conversion request",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }


    [HttpGet]
    [ProducesResponseType(typeof(ConversionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ConversionResult> ConvertGet(
        [FromQuery] double value,
        [FromQuery] string from,
        [FromQuery] string to)
    {
        return Convert(new ConversionRequest { Value = value, FromUnit = from, ToUnit = to });
    }
}