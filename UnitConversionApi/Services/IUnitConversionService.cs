using UnitConversionApi.Models;
using static UnitConversionApi.Models.Models;

namespace UnitConversionApi.Services;

public interface IUnitConversionService
{
    //Converts a value from one unit to another
    ConversionResult Convert(ConversionRequest request);

    // Returns all supported units
    IEnumerable<UnitInfo> GetSupportedUnits(string? category = null);

    //Returns all distinct category names
    IEnumerable<string> GetCategories();
}