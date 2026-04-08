using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Exceptions.UserExceptions;

namespace MDADomain.UseCases.DocumentUseCases;

/// <summary>
/// Use case pour récupérer les documents d'un utilisateur
/// </summary>
public class GetUserDocumentsUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<List<Document>> ExecuteAsync(long userId)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);

        CheckBusinessRules(user, userId);

        return await repositoryFactory.DocumentRepository()
            .FindByConditionAsync(d => d.UserId == userId);
    }

    private static void CheckBusinessRules(User? user, long userId)
    {
        if (userId <= 0 || user == null)
            throw new UserNotFoundException();
    }
}
