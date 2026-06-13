using Xunit;
using UnitConversionApi.Services;
using UnitConversionApi.Models;
using static UnitConversionApi.Models.Models;

namespace UnitConversionApi.Tests;

public class UnitConversionServiceTests
{
    private readonly UnitConversionService _svc = new();

    [Fact]
    public void MetreToFoot_IsCorrect()
    {
        var req = new ConversionRequest { Value = 1.0, FromUnit = "metre", ToUnit = "foot" };
        var res = _svc.Convert(req);
        Assert.InRange(res.OutputValue, 3.2808 - 1e-4, 3.2808 + 1e-4);
    }

    [Fact]
    public void CelsiusToFahrenheit_IsCorrect()
    {
        var req = new ConversionRequest { Value = 0.0, FromUnit = "celsius", ToUnit = "fahrenheit" };
        var res = _svc.Convert(req);
        Assert.Equal(32.0, Math.Round(res.OutputValue, 6));
    }

    [Fact]
    public void UnknownUnit_ThrowsArgumentException()
    {
        var req = new ConversionRequest { Value = 1, FromUnit = "foo", ToUnit = "metre" };
        Assert.Throws<ArgumentException>(() => _svc.Convert(req));
    }
}