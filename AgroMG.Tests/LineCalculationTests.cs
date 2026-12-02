using AgroMG.Domain.Entities;

namespace AgroMG.Tests;

public sealed class LineCalculationTests
{
    [Theory]
    [InlineData(2, 15, 30)]
    [InlineData(1.25, 4.2, 5.25)]
    public void CalculateAmount_ReturnsQuantityTimesPriceRoundedToCents(decimal quantity, decimal unitPrice, decimal expected)
    {
        var line = new NoteLine { Quantity = quantity, UnitPrice = unitPrice };

        Assert.Equal(expected, line.CalculateAmount());
    }
}
