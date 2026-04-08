using MDADataProviders.Data;
using MDADomain.DataAdapters;
using MDADomain.Entities;

namespace MDADataProviders.Repositories;

/// <summary>
/// Implémentation du repository pour l'entité Message
/// </summary>
public class MessageRepository(MDADbContext context) : Repository<Message>(context), IMessageRepository;