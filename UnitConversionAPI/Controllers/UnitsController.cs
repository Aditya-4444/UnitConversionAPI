using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime;
using UnitConversionApi.Business.Services;
using UnitConversionApi.Models;
using UnitConversionApi.Models.Contracts;

namespace UnitConversionAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class UnitsController(IUnitConversionService conversionService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType<IReadOnlyCollection<UnitInfo>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public ActionResult<IReadOnlyCollection<UnitInfo>> GetUnits([FromQuery] UnitCategory? category)
        {
            var result = conversionService.GetUnits(category);
            return Ok(result);
        }

        [HttpGet("categories")]
        [ProducesResponseType<IReadOnlyCollection<UnitInfo>>(StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyCollection<string>> GetCategories()
        {
            var result = conversionService.GetCategories();
            return Ok(result);
        }
    }
}
