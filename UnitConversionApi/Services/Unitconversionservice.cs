using System;
using System.Collections.Generic;
using System.Linq;
using UnitConversionApi.Models;
using static UnitConversionApi.Models.Models;

namespace UnitConversionApi.Services;

// Implements unit conversion using a base on unit strategy

public sealed class UnitConversionService : IUnitConversionService
{
    //  Unit

    private static readonly IReadOnlyList<UnitDefinition> _units = new List<UnitDefinition>
    {
        // LENGTH  
        new() { Name = "metre",      Category = "length", ToBaseFactor = 1,          Aliases = new[] { "m", "meter", "metres", "meters" } },
        new() { Name = "kilometre",  Category = "length", ToBaseFactor = 1_000,      Aliases = new[] { "km", "kilometer", "kilometres", "kilometers" } },
        new() { Name = "centimetre", Category = "length", ToBaseFactor = 0.01,       Aliases = new[] { "cm", "centimeter", "centimetres", "centimeters" } },
        new() { Name = "millimetre", Category = "length", ToBaseFactor = 0.001,      Aliases = new[] { "mm", "millimeter", "millimetres", "millimeters" } },
        new() { Name = "mile",       Category = "length", ToBaseFactor = 1_609.344,  Aliases = new[] { "mi", "miles" } },
        new() { Name = "yard",       Category = "length", ToBaseFactor = 0.9144,     Aliases = new[] { "yd", "yards" } },
        new() { Name = "foot",       Category = "length", ToBaseFactor = 0.3048,     Aliases = new[] { "ft", "feet" } },
        new() { Name = "inch",       Category = "length", ToBaseFactor = 0.0254,     Aliases = new[] { "in", "inches" } },
        new() { Name = "nautical mile", Category = "length", ToBaseFactor = 1_852,   Aliases = new[] { "nmi", "nautical miles" } },

        // TEMPERATURE 
        new() {
            Name = "kelvin",     Category = "temperature",
            ToBase   = v => v,
            FromBase = v => v,
            Aliases  = new[] { "k" }
        },
        new() {
            Name = "celsius",    Category = "temperature",
            ToBase   = v => v + 273.15,
            FromBase = v => v - 273.15,
            Aliases  = new[] { "°c", "c", "centigrade" }
        },
        new() {
            Name = "fahrenheit", Category = "temperature",
            ToBase   = v => (v - 32) * 5 / 9 + 273.15,
            FromBase = v => (v - 273.15) * 9 / 5 + 32,
            Aliases  = new[] { "°f", "f" }
        },

        // MASS / WEIGHT  
        new() { Name = "kilogram",  Category = "mass", ToBaseFactor = 1,           Aliases = new[] { "kg", "kilograms" } },
        new() { Name = "gram",      Category = "mass", ToBaseFactor = 0.001,       Aliases = new[] { "g", "grams" } },
        new() { Name = "milligram", Category = "mass", ToBaseFactor = 0.000_001,   Aliases = new[] { "mg", "milligrams" } },
        new() { Name = "tonne",     Category = "mass", ToBaseFactor = 1_000,       Aliases = new[] { "t", "metric ton", "metric tons", "tonnes" } },
        new() { Name = "pound",     Category = "mass", ToBaseFactor = 0.453_592_37,Aliases = new[] { "lb", "lbs", "pounds" } },
        new() { Name = "ounce",     Category = "mass", ToBaseFactor = 0.028_349_52,Aliases = new[] { "oz", "ounces" } },
        new() { Name = "stone",     Category = "mass", ToBaseFactor = 6.350_293,   Aliases = new[] { "st", "stones" } },

        //  AREA
        new() { Name = "square metre",      Category = "area", ToBaseFactor = 1,              Aliases = new[] { "m2", "m²", "sq m", "square meter", "square metres", "square meters" } },
        new() { Name = "square kilometre",  Category = "area", ToBaseFactor = 1_000_000,      Aliases = new[] { "km2", "km²", "sq km", "square kilometer", "square kilometres", "square kilometers" } },
        new() { Name = "square foot",       Category = "area", ToBaseFactor = 0.092_903,      Aliases = new[] { "ft2", "ft²", "sq ft", "square feet" } },
        new() { Name = "square inch",       Category = "area", ToBaseFactor = 0.000_645_16,   Aliases = new[] { "in2", "in²", "sq in", "square inches" } },
        new() { Name = "square mile",       Category = "area", ToBaseFactor = 2_589_988.11,   Aliases = new[] { "mi2", "mi²", "sq mi", "square miles" } },
        new() { Name = "hectare",           Category = "area", ToBaseFactor = 10_000,         Aliases = new[] { "ha", "hectares" } },
        new() { Name = "acre",              Category = "area", ToBaseFactor = 4_046.856_422,  Aliases = new[] { "ac", "acres" } },

        // VOLUME
        new() { Name = "litre",        Category = "volume", ToBaseFactor = 1,           Aliases = new[] { "l", "liter", "litres", "liters" } },
        new() { Name = "millilitre",   Category = "volume", ToBaseFactor = 0.001,       Aliases = new[] { "ml", "milliliter", "millilitres", "milliliters" } },
        new() { Name = "cubic metre",  Category = "volume", ToBaseFactor = 1_000,       Aliases = new[] { "m3", "m³", "cubic meter", "cubic metres", "cubic meters" } },
        new() { Name = "gallon",       Category = "volume", ToBaseFactor = 3.785_411_784,Aliases = new[] { "gal", "gallons", "us gallon", "us gallons" } },
        new() { Name = "quart",        Category = "volume", ToBaseFactor = 0.946_352_946,Aliases = new[] { "qt", "quarts" } },
        new() { Name = "pint",         Category = "volume", ToBaseFactor = 0.473_176_473,Aliases = new[] { "pt", "pints" } },
        new() { Name = "fluid ounce",  Category = "volume", ToBaseFactor = 0.029_573_53, Aliases = new[] { "fl oz", "fluid ounces" } },
        new() { Name = "cup",          Category = "volume", ToBaseFactor = 0.236_588_236,Aliases = new[] { "cups" } },

        // SPEED
        new() { Name = "metre per second",    Category = "speed", ToBaseFactor = 1,           Aliases = new[] { "m/s", "mps", "meters per second", "metres per second" } },
        new() { Name = "kilometre per hour",  Category = "speed", ToBaseFactor = 1.0 / 3.6,   Aliases = new[] { "km/h", "kph", "kilometers per hour", "kilometres per hour" } },
        new() { Name = "mile per hour",       Category = "speed", ToBaseFactor = 0.447_04,     Aliases = new[] { "mph", "miles per hour" } },
        new() { Name = "knot",                Category = "speed", ToBaseFactor = 0.514_444,    Aliases = new[] { "kn", "kt", "knots" } },
        new() { Name = "foot per second",     Category = "speed", ToBaseFactor = 0.3048,       Aliases = new[] { "ft/s", "fps", "feet per second" } },

        // DIGITAL STORAGE 
        new() { Name = "byte",      Category = "digital storage", ToBaseFactor = 1,                  Aliases = new[] { "b", "bytes" } },
        new() { Name = "kilobyte",  Category = "digital storage", ToBaseFactor = 1_024,              Aliases = new[] { "kb", "kilobytes" } },
        new() { Name = "megabyte",  Category = "digital storage", ToBaseFactor = 1_048_576,          Aliases = new[] { "mb", "megabytes" } },
        new() { Name = "gigabyte",  Category = "digital storage", ToBaseFactor = 1_073_741_824,      Aliases = new[] { "gb", "gigabytes" } },
        new() { Name = "terabyte",  Category = "digital storage", ToBaseFactor = 1_099_511_627_776,  Aliases = new[] { "tb", "terabytes" } },
    };


    //Maps every alias to UnitDefinition
    private readonly Dictionary<string, UnitDefinition> _lookup;

    public UnitConversionService()
    {
        _lookup = new Dictionary<string, UnitDefinition>(StringComparer.OrdinalIgnoreCase);

        foreach (var unit in _units)
        {
            Register(unit.Name, unit);
            foreach (var alias in unit.Aliases)
                Register(alias, unit);
        }
    }

    private void Register(string key, UnitDefinition unit)
    {
        var normalised = key.Trim().ToLowerInvariant();
        _lookup.TryAdd(normalised, unit);
    }

    // IUnitConversionService

    public ConversionResult Convert(ConversionRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.FromUnit))
            throw new ArgumentException("fromUnit must not be empty.", nameof(request));

        if (string.IsNullOrWhiteSpace(request.ToUnit))
            throw new ArgumentException("toUnit must not be empty.", nameof(request));

        var from = Resolve(request.FromUnit);
        var to = Resolve(request.ToUnit);

        if (!string.Equals(from.Category, to.Category, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException(
                $"Cannot convert between '{from.Name}' ({from.Category}) " +
                $"and '{to.Name}' ({to.Category}): incompatible categories.");

        var baseValue = ToBase(request.Value, from);
        var outputValue = FromBase(baseValue, to);

        return new ConversionResult
        {
            InputValue = request.Value,
            FromUnit = from.Name,
            OutputValue = outputValue,
            ToUnit = to.Name,
            Category = from.Category
        };
    }

    public IEnumerable<UnitInfo> GetSupportedUnits(string? category = null)
    {
        var query = _units.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(u => u.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        return query.Select(u => new UnitInfo
        {
            Name = u.Name,
            Category = u.Category,
            Aliases = u.Aliases
        });
    }

    public IEnumerable<string> GetCategories() =>
        _units.Select(u => u.Category).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(c => c);

   
    private UnitDefinition Resolve(string unitName)
    {
        var key = unitName.Trim().ToLowerInvariant();
        if (_lookup.TryGetValue(key, out var def))
            return def;

        throw new ArgumentException($"Unknown unit: '{unitName}'. " +
            "Call GET /units to see all supported units and their aliases.");
    }

    private static double ToBase(double value, UnitDefinition unit)
    {
        if (unit.ToBase is not null)
            return unit.ToBase(value);

        if (unit.ToBaseFactor is not null)
            return value * unit.ToBaseFactor.Value;

        throw new InvalidOperationException($"Unit '{unit.Name}' has no conversion definition.");
    }

    private static double FromBase(double baseValue, UnitDefinition unit)
    {
        if (unit.FromBase is not null)
            return unit.FromBase(baseValue);

        if (unit.ToBaseFactor is not null)
            return baseValue / unit.ToBaseFactor.Value;

        throw new InvalidOperationException($"Unit '{unit.Name}' has no conversion definition.");
    }
}