using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConversionApi.Business.Exceptions
{
    public sealed class UnknownUnitException(string unit) :
        Exception($"Unknown unit: '{unit}'. Use GET /api/v1/units to list the supported units.")
    {
        public string Unit { get; } = unit;
    }
}
