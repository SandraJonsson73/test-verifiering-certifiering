using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class TripLoggerTests
{
  [Fact]
  public void Describe_NullName_UsesUnknownCustomer()
  {
    // Arrange
    TripLogger logger = new TripLogger();

    // Act
    string result = logger.Describe(null, 120);

    // Assert
    Assert.Equal("okänd kund cyklade i 120 sekunder", result);
  }
}