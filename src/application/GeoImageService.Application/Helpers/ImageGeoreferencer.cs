using System.Globalization;
using System.Xml;
using GeoImageSerrvice.Abstractions.Helpers;
using GeoImageSerrvice.Abstractions.Parsers;
using GeoImageService.Application.Models.DTO;
using GeoImageService.Application.Models.Images;
using GeoImageService.Application.Models.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using OSGeo.GDAL;

namespace GeoImageService.Application.Helpers;

public class ImageGeoreferencer : IImageGeoreferencer
{
    private readonly StorageOptions _storageOptions;
    private readonly IKmlParser _kmlParser;

    public ImageGeoreferencer(IOptions<StorageOptions> storageOptions, IKmlParser kmlParser)
    {
        _storageOptions = storageOptions.Value;
        _kmlParser = kmlParser;
    }

    public async Task CreateGeoTiffFile(IFormFile kmlFile, string fileName,
        CancellationToken cancellationToken)
    {
        if (_storageOptions.StoragePath == null || _storageOptions.GeoTiffPath == null)
        {
            throw new Exception("Storage path and Geotiff Path cannot be null");
        }

        await using var kmlStream = kmlFile.OpenReadStream();
        var xmlDocument = new XmlDocument();
        xmlDocument.Load(kmlStream);

        if (!_kmlParser.TryParse(xmlDocument, out var kmlData))
        {
            throw new InvalidDataException("Invalid KML file");
        }

        var cornersCoordinates = kmlData?.CornersCoordinates;

        if (cornersCoordinates == null)
        {
            throw new Exception("Invalid corners coordinates");
        }


        var minLon = cornersCoordinates.MinLongitude;

        var maxLon = cornersCoordinates.MaxLongitude;

        var minLat = cornersCoordinates.MinLatitude;

        var maxLat = cornersCoordinates.MaxLatitude;

        var tiffPath = Path.Combine(_storageOptions.GeoTiffPath,
            fileName + ".tif");

        var photoPath = Path.Combine(_storageOptions.StoragePath, fileName + ".jpg");

        var options = new GDALTranslateOptions([
            "-of", "GTiff",
            "-a_ullr",
            minLon.ToString(CultureInfo.InvariantCulture),
            maxLat.ToString(CultureInfo.InvariantCulture),
            maxLon.ToString(CultureInfo.InvariantCulture),
            minLat.ToString(CultureInfo.InvariantCulture),
            "-a_srs", "EPSG:4326", "-co", "TFW=NO"
        ]);
        using var src = Gdal.Open(photoPath, Access.GA_ReadOnly);
        try
        {
            using var dst = Gdal.wrapper_GDALTranslate(tiffPath, src, options, null, null);
        }
        catch
        {
            throw new Exception("Failed to translate");
        }
    }

    public Image Warp(List<ImageDto> imagesByCoordinateIntersection, CornersCoordinates rectangle)
    {
        var inputDatasets = new Dataset[imagesByCoordinateIntersection.Count];
        for (var i = 0; i < imagesByCoordinateIntersection.Count; i++)
        {
            var path = imagesByCoordinateIntersection[i].GeoTiffFilePath;
            inputDatasets[i] = Gdal.Open(path, Access.GA_ReadOnly);
            if (inputDatasets[i] == null)
                throw new Exception($"Can't open file {path}");
        }

        var fileName = $"cut_{DateTime.UtcNow:yyyyMMdd_HHmmss}";
        if (_storageOptions.GeoTiffPath == null) throw new Exception("Invalid data");
        var outputTiffPath = Path.Combine(_storageOptions.GeoTiffPath, fileName + ".tif");
        var warpOptions = new GDALWarpAppOptions([
            "-of", "GTiff",
            "-t_srs", "EPSG:4326",
            "-r", "near",
            "-te",
            rectangle.MinLongitude.ToString(CultureInfo.InvariantCulture),
            rectangle.MinLatitude.ToString(CultureInfo.InvariantCulture),
            rectangle.MaxLongitude.ToString(CultureInfo.InvariantCulture),
            rectangle.MaxLatitude.ToString(CultureInfo.InvariantCulture)
        ]);

        using var outputDataset = Gdal.Warp(outputTiffPath, inputDatasets, warpOptions, null, null);
        foreach (var ds in inputDatasets)
            ds.Dispose();
        return new Image(outputTiffPath, rectangle);
    }
}