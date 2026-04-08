using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.DocumentExceptions;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.DocumentUseCases;

/// <summary>
/// Use case pour récupérer un document par son identifiant (admin uniquement)
/// </summary>
public class GetDocumentUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Document> ExecuteAsync(long adminId, long documentId)
    {
        var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
        var document = await repositoryFactory.DocumentRepository().FindAsync(documentId);

        CheckBusinessRules(admin, adminId, document);

        return document!;
    }

    private static void CheckBusinessRules(User? admin, long adminId, Document? document)
    {
        if (adminId <= 0 || admin == null)
            throw new UserNotFoundException();

        if (document == null)
            throw new DocumentNotFoundException();
    }
}
