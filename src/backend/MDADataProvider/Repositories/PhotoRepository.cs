using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Entities;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité Photo
/// </summary>
public class PhotoRepository(MDADbContext context) : Repository<Photo>(context), IPhotoRepository;
