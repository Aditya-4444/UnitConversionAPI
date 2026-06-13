using System;
using System.Collections.Generic;
using System.Text;
using UnitConversionApi.Models;
using UnitConversionApi.Models.Contracts;

namespace UnitConversionApi.Business.Services
{
    public interface IUnitConversionService
    {
        ConversionResult Convert(double value, string from, string to);
        IReadOnlyCollection<UnitInfo> GetUnits(UnitCategory? category= null);
        IReadOnlyCollection<string> GetCategories();
    }
}
