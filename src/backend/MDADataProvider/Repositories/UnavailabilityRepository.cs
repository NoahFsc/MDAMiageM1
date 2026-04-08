using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Entities;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité Unavailability
/// </summary>
public class UnavailabilityRepository(MDADbContext context) : Repository<Unavailability>(context), IUnavailabilityRepository;
