using System.Text;
using GeoImageSerrvice.Abstractions.Helpers;
using GeoImageSerrvice.Abstractions.Parsers;
using GeoImageSerrvice.Abstractions.Repositories;
using GeoImageService.Application.Images;
using GeoImageService.Application.Models.Images;
using GeoImageService.Application.Models.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace GeoImageServiceTests;

public class ServiceTests
{
    private readonly IImageRepository _imageRepository;
    private readonly IKmlParser _kmlParser;
    private readonly IImageGeoreferencer _georeferencer;
    private readonly ImageService _imageService;

    public ServiceTests()
    {
        _imageRepository = Substitute.For<IImageRepository>();
        _kmlParser = Substitute.For<IKmlParser>();
        _georeferencer = Substitute.For<IImageGeoreferencer>();

        var storageOptions = Options.Create(new StorageOptions
        {
            StoragePath = "test_storage",
            GeoTiffPath = "test_tiff"
        });

        Directory.CreateDirectory("test_storage");
        Directory.CreateDirectory("test_tiff");

        _imageService = new ImageService(
            _imageRepository,
            storageOptions,
            _georeferencer,
            _kmlParser
        );
    }

    [Fact]
    public async Task CreatingImageWithCorrectData_ShouldReturnCorrectResult()
    {
        //Arrange
        const string fileName = "test";

        var photo = Substitute.For<IFormFile>();
        photo.CopyToAsync(Arg.Any<Stream>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        var kmlFile = Substitute.For<IFormFile>();
        const string kml = "<kml><coordinates>1,2,0 3,4,0 5,6,0 7,8,0</coordinates><timestamps>1,2</timestamps></kml>";
        using var kmlStream = new MemoryStream(Encoding.UTF8.GetBytes(kml));

        kmlFile.OpenReadStream().Returns(kmlStream);

        var corners = new CornersCoordinates(
            new Coordinate(1, 2),
            new Coordinate(3, 4),
            new Coordinate(5, 6),
            new Coordinate(7, 8)
        );

        var timeStamps = new TimeStamps(1, 2);

        _kmlParser.TryParse(Arg.Any<Stream>(), out Arg.Any<KMLData?>())
            .Returns(x =>
            {
                x[1] = new KMLData(corners, timeStamps);
                return true;
            });

        _imageRepository.CreateAsync(
                Arg.Any<CornersCoordinates>(),
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<TimeStamps>(),
                Arg.Any<CancellationToken>()
            )
            .Returns(new Image(
                id: 1,
                filePath: "test_storage/test.jpg",
                geoTiffPath: "test_tiff/test.tif",
                cornersCoordinates: corners,
                timeStamps: timeStamps
            ));

        //Act
        var result = await _imageService.CreateAsync(photo, kmlFile, fileName, CancellationToken.None);

        //Assert
        Assert.NotNull(result);
        Assert.Equal(corners, result.CornersCoordinates);
        Assert.Equal(timeStamps, result.TimeStamps);

        await _imageRepository.Received(1)
            .CreateAsync(Arg.Any<CornersCoordinates>(),
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<TimeStamps>(),
                Arg.Any<CancellationToken>());

        await _georeferencer.Received(1)
            .CreateGeoTiffFile(kmlFile, fileName, Arg.Any<CancellationToken>());
    }
}