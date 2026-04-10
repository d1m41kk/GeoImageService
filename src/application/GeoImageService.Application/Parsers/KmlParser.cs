using System.Globalization;
using System.Xml;
using GeoImageSerrvice.Abstractions.Parsers;
using GeoImageService.Application.Models.Images;

namespace GeoImageService.Application.Parsers;

public class KmlParser : IKmlParser
{
    public bool TryParse(XmlDocument xmlDocument, out KMLData? kmlData)
    {
        try
        {
            var coordinates = xmlDocument.GetElementsByTagName("coordinates");
            var coordinateNode = coordinates[0];
            var innerText = coordinateNode?.InnerText.Trim();

            var points = innerText?.Split(' ')
                .Select(p =>
                {
                    var parts = p.Split(',');
                    var longitude = double.Parse(parts[0], CultureInfo.InvariantCulture);
                    var latitude = double.Parse(parts[1], CultureInfo.InvariantCulture);
                    return new Coordinate(latitude, longitude);
                }).ToList();
            var cornersCoordinates = new CornersCoordinates(points?[0], points?[1], points?[2], points?[3]);

            var node = xmlDocument.GetElementsByTagName("timestamps");
            var timeStampNode = node[0];
            var innerKmlText = timeStampNode?.InnerText.Trim();

            var times = innerKmlText?.Split(',').Select(t => double.Parse(t, CultureInfo.InvariantCulture)).ToList();

            if (times?[0] == null)
            {
                kmlData = null;
                return false;
            }

            var start = times[0];
            var end = times.Count == 1 ? start : times[1];
            var timeStamps = new TimeStamps(start, end);

            kmlData = new KMLData(cornersCoordinates, timeStamps);
            return true;
        }
        catch
        {
            kmlData = null;
            return false;
        }
    }

    public bool TryParse(Stream kmlStream, out KMLData? kmlData)
    {
        try
        {
            var kmlDocument = new XmlDocument();
            kmlDocument.Load(kmlStream);
            return TryParse(kmlDocument, out kmlData);
        }
        catch
        {
            kmlData = null;
            return false;
        }
    }
}