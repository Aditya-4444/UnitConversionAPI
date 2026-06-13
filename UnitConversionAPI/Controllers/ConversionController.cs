using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Business.Services;
using UnitConversionApi.Models.Contracts;

namespace UnitConversionAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public sealed class ConversionController(IUnitConversionService conversionService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType<ConversionResult>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public ActionResult<ConversionResult> Convert([FromQuery] ConversionRequest request)
        {
            var result = conversionService.Convert(request.value, request.From, request.To);
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType<ConversionResult>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public ActionResult<ConversionResult> ConvertFromBody([FromBody] ConversionRequest request)
        {
            var result = conversionService.Convert(request.value, request.From, request.To);
            return Ok(result);
        }
    }
}
