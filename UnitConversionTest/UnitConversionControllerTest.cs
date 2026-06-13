namespace UnitConversionTest
{
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Mvc;
    using UnitConversionAPI.Controllers;
    using UnitConversionApi.Business.Services;
    using UnitConversionApi.Models.Contracts;
    using UnitConversionApi.Models;
    using Xunit;

    public class UnitConversionControllerTest
    {
        [Fact]
        public void Convert_Get_ReturnsOkWithConversionResult()
        {
            // Arrange
            var service = new FakeConversionService();
            var controller = new ConversionController(service);
            var request = new ConversionRequest { value = 2.5, From = "m", To = "cm" };

            // Act
            var action = controller.Convert(request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(action.Result);
            var result = Assert.IsType<ConversionResult>(ok.Value);
            Assert.Equal(2.5, result.Value);
            Assert.Equal("m", result.From);
            Assert.Equal("cm", result.To);
            Assert.Equal(5.0, result.Result);
        }

        [Fact]
        public void Convert_Post_ReturnsOkWithConversionResult()
        {
            // Arrange
            var service = new FakeConversionService();
            var controller = new ConversionController(service);
            var request = new ConversionRequest { value = 3, From = "km", To = "m" };

            // Act
            var action = controller.ConvertFromBody(request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(action.Result);
            var result = Assert.IsType<ConversionResult>(ok.Value);
            Assert.Equal(3, result.Value);
            Assert.Equal("km", result.From);
            Assert.Equal("m", result.To);
            Assert.Equal(3000, result.Result);
        }

        // Simple fake implementation used only for controller tests
        private sealed class FakeConversionService : IUnitConversionService
        {
            public ConversionResult Convert(double value, string from, string to)
            {
                // very small deterministic fake conversion logic for tests:
                // m -> cm : *2 (for first test)
                // km -> m : *1000 (for second test)
                double result = value;
                if (from == "m" && to == "cm") result = value * 2;
                if (from == "km" && to == "m") result = value * 1000;
                return new ConversionResult(value, from, to, result, "length");
            }

            public IReadOnlyCollection<UnitInfo> GetUnits(UnitCategory? category = null) => new UnitInfo[0];

            public IReadOnlyCollection<string> GetCategories() => new string[0];
        }
    }
}
