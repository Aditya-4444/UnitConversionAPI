using UnitConversionApi.Models;

namespace UnitConversionApi.Business.Registry;

/// <summary>
/// In-memory unit catalog with conversion factors to each category's base unit.
/// </summary>
public sealed class HardcodedUnitRegistry : IUnitRegistry
{
    // Base units: Length = meter, Mass = kilogram, Temperature = kelvin, Volume = liter.
    private static readonly UnitDefinition[] Units =
    {
        // Length
        new("mm", "Millimeter", UnitCategory.Length, 0.001) { Aliases = ["millimeter", "millimeters", "millimetre", "millimetres"] },
        new("cm", "Centimeter", UnitCategory.Length, 0.01) { Aliases = ["centimeter", "centimeters", "centimetre", "centimetres"] },
        new("m", "Meter", UnitCategory.Length, 1d) { Aliases = ["meter", "meters", "metre", "metres"] },
        new("km", "Kilometer", UnitCategory.Length, 1000d) { Aliases = ["kilometer", "kilometers", "kilometre", "kilometres"] },
        new("in", "Inch", UnitCategory.Length, 0.0254) { Aliases = ["inch", "inches"] },
        new("ft", "Foot", UnitCategory.Length, 0.3048) { Aliases = ["foot", "feet"] },
        new("yd", "Yard", UnitCategory.Length, 0.9144) { Aliases = ["yard", "yards"] },
        new("mi", "Mile", UnitCategory.Length, 1609.344) { Aliases = ["mile", "miles"] },

        // Mass
        new("mg", "Milligram", UnitCategory.Mass, 0.000001) { Aliases = ["milligram", "milligrams"] },
        new("g", "Gram", UnitCategory.Mass, 0.001) { Aliases = ["gram", "grams"] },
        new("kg", "Kilogram", UnitCategory.Mass, 1d) { Aliases = ["kilogram", "kilograms"] },
        new("t", "Metric ton", UnitCategory.Mass, 1000d) { Aliases = ["ton", "tonne", "tonnes"] },
        new("oz", "Ounce", UnitCategory.Mass, 0.028349523125) { Aliases = ["ounce", "ounces"] },
        new("lb", "Pound", UnitCategory.Mass, 0.45359237) { Aliases = ["pound", "pounds", "lbs"] },
        new("st", "Stone", UnitCategory.Mass, 6.35029318) { Aliases = ["stone", "stones"] },

        // Temperature (affine: kelvin = value * factor + offset)
        new("K", "Kelvin", UnitCategory.Temperature, 1d, 0) { Aliases = ["kelvin"] },
        new("C", "Celsius", UnitCategory.Temperature, 1d, 273.15) { Aliases = ["celsius", "centigrade", "c"] },
        new("F", "Fahrenheit", UnitCategory.Temperature, 5d / 9d, 459.67 * 5d / 9d) { Aliases = ["fahrenheit", "f"] },

        // Volume
        new("ml", "Milliliter", UnitCategory.Volume, 0.001) { Aliases = ["milliliter", "milliliters", "millilitre", "millilitres"] },
        new("l", "Liter", UnitCategory.Volume, 1d) { Aliases = ["liter", "liters", "litre", "litres"] },
        new("m3", "Cubic meter", UnitCategory.Volume, 1000d) { Aliases = ["cubic meter", "cubic meters"] },
        new("gal", "US gallon", UnitCategory.Volume, 3.785411784) { Aliases = ["gallon", "gallons"] },
        new("qt", "US quart", UnitCategory.Volume, 0.946352946) { Aliases = ["quart", "quarts"] },
        new("pt", "US pint", UnitCategory.Volume, 0.473176473) { Aliases = ["pint", "pints"] },
        new("floz", "US fluid ounce", UnitCategory.Volume, 0.0295735295625) { Aliases = ["fluid ounce", "fluid ounces", "fl oz"] },
        new("cup", "US cup", UnitCategory.Volume, 0.2365882365) { Aliases = ["cups"] }
    };

    private static readonly IReadOnlyDictionary<string, UnitDefinition> Lookup = BuildLookup();

    public IReadOnlyCollection<UnitDefinition> GetAll() => Units;

    public UnitDefinition? Find(string symbolOrName) =>
        Lookup.TryGetValue(symbolOrName.Trim(), out var unit) ? unit : null;

    private static Dictionary<string, UnitDefinition> BuildLookup()
    {
        var lookup = new Dictionary<string, UnitDefinition>(StringComparer.OrdinalIgnoreCase);
        foreach (var unit in Units)
        {
            lookup.Add(unit.Symbol, unit);
            lookup.TryAdd(unit.Name, unit);
            foreach (var alias in unit.Aliases)
            {
                lookup.TryAdd(alias, unit);
            }
        }

        return lookup;
    }
}