using System.Text.Json;
using Shouldly;

namespace Dracocephalum.Numerics.Benchmarking.Tests;

/// <summary>
/// What the driver's files hold that a number cannot say: a measurement
/// that failed has no distance, and a run is written and read all the same.
/// </summary>
public class BenchmarkJsonTests
{
    [Fact]
    public void Serialize_OfAMeasurementThatHasNoNumber_ShouldWriteItAndReadItBack()
    {
        // Arrange: as the nearness run makes one of a contender that gave nothing.
        var failed = new NearnessMeasurement("set/double/1", "one", 0, 0, 0, double.NaN, double.NaN, "it gave nothing", double.PositiveInfinity, 2);

        // Act
        var text = JsonSerializer.Serialize(failed, BenchmarkJson.Indented);
        var read = JsonSerializer.Deserialize<NearnessMeasurement>(text, BenchmarkJson.Default);

        // Assert
        read.ShouldBe(failed);
    }

    [Fact]
    public void Deserialize_OfAMeasurementWrittenBeforeBoundsWereHeld_ShouldSayNothingOfAPromise()
    {
        // Arrange
        const string Text = """{ "case": "set/double/1", "contender": "one", "count": 3, "exact": 1, "wrong": 0, "mostSteps": 3, "meanSteps": 1.5, "failure": null }""";

        // Act
        var read = JsonSerializer.Deserialize<NearnessMeasurement>(Text, BenchmarkJson.Default);

        // Assert
        read.ShouldBe(new NearnessMeasurement("set/double/1", "one", 3, 1, 0, 3, 1.5, null));
    }
}
