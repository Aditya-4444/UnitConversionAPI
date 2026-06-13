using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConversionApi.Models;

public sealed record UnitDefinition
(
    string Symbol,
    string Name,
    UnitCategory Category,
    double FactorToBaseUnit,
    double OffsetToBaseUnit = 0d
)
{
    public IReadOnlyCollection<string> Aliases { get; init; } = Array.Empty<string>();
    public double ToBase(double value) => value * FactorToBaseUnit + OffsetToBaseUnit;
    public double FromBase(double baseValue) => (baseValue - OffsetToBaseUnit) / FactorToBaseUnit;
}
