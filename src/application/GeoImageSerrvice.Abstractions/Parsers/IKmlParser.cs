using System.Xml;
using GeoImageService.Application.Models.Images;

namespace GeoImageSerrvice.Abstractions.Parsers;

public interface IKmlParser
{
    bool TryParse(XmlDocument xmlDocument, out KMLData? kmlData);
    bool TryParse(Stream kmlStream, out KMLData? kmlData);
}