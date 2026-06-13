using UnitConversionApi.Business.Exceptions;
using UnitConversionApi.Business.Registry;
using UnitConversionApi.Models;
using UnitConversionApi.Models.Contracts;

namespace UnitConversionApi.Business.Services;

public sealed class UnitConversionService(IUnitRegistry registry) : IUnitConversionService
{
    public ConversionResult Convert(double value, string from, string to)
    {
        var fromUnit = registry.Find(from) ?? throw new UnknownUnitException(from);
        var toUnit = registry.Find(to) ?? throw new UnknownUnitException(to);

        if (fromUnit.Category != toUnit.Category)
        {
            throw new IncompatibleUnitsException(fromUnit, toUnit);
        }

        var result = toUnit.FromBase(fromUnit.ToBase(value));
        return new ConversionResult(value, fromUnit.Symbol, toUnit.Symbol, RoundNoise(result), fromUnit.Category.ToString());
    }

    // Rounds to 15 significant digits to strip binary floating-point noise
    // (e.g. 100 C -> 211.99999999999997 F) without losing meaningful precision.
    private static double RoundNoise(double value) =>
        double.IsFinite(value) ? double.Parse(value.ToString("G15")) : value;

    public IReadOnlyCollection<UnitInfo> GetUnits(UnitCategory? category = null) =>
        registry.GetAll()
            .Where(u => category is null || u.Category == category)
            .Select(u => new UnitInfo(u.Symbol, u.Name, u.Category.ToString(), u.Aliases))
            .ToArray();

    public IReadOnlyCollection<string> GetCategories() =>
        Enum.GetNames<UnitCategory>();
}