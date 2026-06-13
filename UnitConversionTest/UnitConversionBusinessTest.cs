using System;
using UnitConversionApi.Business.Services;
using UnitConversionApi.Business.Registry;
using UnitConversionApi.Business.Exceptions;
using UnitConversionApi.Models.Contracts;
using Xunit;

namespace UnitConversionTest
{
    public class UnitConversionBusinessTest
    {
        [Fact]
        public void Convert_Length_KmToM_ReturnsExpected()
        {
            // Arrange
            var service = new UnitConversionService(new HardcodedUnitRegistry());

            // Act
            var result = service.Convert(2, "km", "m");

            // Assert
            Assert.Equal(2, result.Value);
            Assert.Equal("km", result.From);
            Assert.Equal("m", result.To);
            Assert.Equal(2000d, result.Result);
        }

        [Fact]
        public void Convert_Temperature_CToF_ReturnsExpectedApproximately()
        {
            // Arrange
            var service = new UnitConversionService(new HardcodedUnitRegistry());

            // Act
            var result = service.Convert(100, "C", "F");

            // Assert: 100 C == 212 F
            Assert.Equal(212d, result.Result, 10);
        }

        [Fact]
        public void Convert_UnknownUnit_ThrowsUnknownUnitException()
        {
            var service = new UnitConversionService(new HardcodedUnitRegistry());
            Assert.Throws<UnknownUnitException>(() => service.Convert(1, "xyz", "m"));
            Assert.Throws<UnknownUnitException>(() => service.Convert(1, "m", "xyz"));
        }

        [Fact]
        public void Convert_IncompatibleUnits_ThrowsIncompatibleUnitsException()
        {
            var service = new UnitConversionService(new HardcodedUnitRegistry());
            Assert.Throws<IncompatibleUnitsException>(() => service.Convert(1, "m", "kg"));
        }
    }
}
