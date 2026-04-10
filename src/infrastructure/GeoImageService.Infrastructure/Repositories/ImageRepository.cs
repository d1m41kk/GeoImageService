using GeoImageSerrvice.Abstractions.Repositories;
using GeoImageService.Application.Models.Images;
using GeoImageService.Infrastructure.Contexts;
using GeoImageService.Infrastructure.Entities;
using GeoImageService.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace GeoImageService.Infrastructure.Repositories;

public class ImageRepository : IImageRepository
{
    private readonly ApplicationContext _context;

    public ImageRepository(ApplicationContext context)
    {
        _context = context;
    }

    public async Task<Image> CreateAsync(CornersCoordinates coordinates, string filePath, string geoTiffPath, TimeStamps timeStamps, CancellationToken cancellationToken)
    {
        var image = new ImageEntity
        {
            CornersCoordinates = ImageMapper.ToDbCornersCoordinates(coordinates),
            FilePath = filePath,
            GeoTiffFilePath = geoTiffPath,
            TimeStamps = ImageMapper.ToDbTimeStamps(timeStamps),
        };
        _context.Images.Add(image);
        await _context.SaveChangesAsync(cancellationToken);
        return ImageMapper.ToDomain(image);
    }

    public async Task<IEnumerable<Image>> GetAllAsync(CancellationToken cancellationToken)
    {
        var images = await _context.Images.ToListAsync(cancellationToken);
        return ImageMapper.ImagesToDomainList(images);
    }
}