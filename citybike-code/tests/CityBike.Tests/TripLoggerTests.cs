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

  [Fact]
  public void ParseSeconds_ValidNumber_ReturnsNumber()
  {
    // Arrange
    var logger = new TripLogger();

    // Act
    int result = logger.ParseSeconds("120");

    // Assert
    Assert.Equal(120, result);
  }

  [Fact]
  public void ParseSeconds_InvalidNumber_ReturnsZero()
  {
    // Arrange
    var logger = new TripLogger();

    // Act
    int result = logger.ParseSeconds("hej");

    // Assert
    Assert.Equal(0, result);
  }

  [Fact]
  public void Fail_ThrowsInvalidOperationException()
  {
    // Arrange
    var logger = new TripLogger();

    // Act
    var exception = Assert.Throws<InvalidOperationException>(
        () => logger.Fail());

    // Assert
    Assert.Equal("Något gick fel", exception.Message);
  }
}