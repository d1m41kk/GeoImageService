using System.Diagnostics;
using System.Text;
using GeoImageSerrvice.Abstractions.Parsers;
using GeoImageService.Application.Parsers;
using Xunit;

namespace GeoImageServiceTests;

public class KmlParserTests
{
    private readonly IKmlParser _kmlParser;

    public KmlParserTests()
    {
        _kmlParser = new KmlParser();
    }

    [Fact]
    public void ParsingCorrectKmlFile_ShouldReturnCorrectResult()
    {
        //Arrange
        const string kml = "<kml><coordinates>1,2,0 5,5,0, 6,6,0, 9,9,0, 1,2,0</coordinates> <timestamps>111111.111111, 2222222.222222</timestamps></kml>";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(kml));
        
        //Act
        var success = _kmlParser.TryParse(stream, out var kmlData);
        
        //Assert
        Assert.True(success);
        Debug.Assert(kmlData != null, nameof(kmlData) + " != null");
        Assert.Equal(1, kmlData.CornersCoordinates.TopLeft.Longitude);
        Assert.Equal(2, kmlData.CornersCoordinates.TopLeft.Latitude);
        Assert.Equal(5, kmlData.CornersCoordinates.TopRight.Longitude);
        Assert.Equal(5, kmlData.CornersCoordinates.TopRight.Latitude);
        Assert.Equal(6, kmlData.CornersCoordinates.BottomRight.Longitude);
        Assert.Equal(6, kmlData.CornersCoordinates.BottomRight.Latitude);
        Assert.Equal(9, kmlData.CornersCoordinates.BottomLeft.Longitude);
        Assert.Equal(9, kmlData.CornersCoordinates.BottomLeft.Latitude);
        Assert.Equal(111111.111111, kmlData.TimeStamps.Start);
        Assert.Equal(2222222.222222, kmlData.TimeStamps.End);
    }
}