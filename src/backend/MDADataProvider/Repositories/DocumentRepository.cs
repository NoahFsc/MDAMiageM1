using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Entities;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité Document
/// </summary>
public class DocumentRepository(MDADbContext context) : Repository<Document>(context), IDocumentRepository;
