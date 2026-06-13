using System;

namespace UnitConversionApi.Models
{
    public class Models
    {
        public class ConversionRequest 
        {
            public double Value { get; set; }
            public string FromUnit { get; set; } = string.Empty;
            public string ToUnit { get; set; } = string.Empty;
        }

        public class ConversionResult
        {
            public double InputValue { get; set; }
            public string FromUnit { get; set; } = string.Empty;
            public double OutputValue { get; set; }
            public string ToUnit { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
        }

        public class UnitInfo
        {
            public string Name { get; set; } = string.Empty;
            public string[] Aliases { get; set; } = Array.Empty<string>();
            public string Category { get; set; } = string.Empty;
        }

        internal class UnitDefinition
        {
            public string Name { get; init; } = string.Empty;

            public string Category { get; init; } = string.Empty;

            public double? ToBaseFactor { get; init; }

            public Func<double, double>? ToBase { get; init; }

            public Func<double, double>? FromBase { get; init; }

            public string[] Aliases { get; init; } = Array.Empty<string>();
        }
    }
}
