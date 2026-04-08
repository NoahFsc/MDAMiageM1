using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.DocumentExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using Microsoft.AspNetCore.Http;

namespace MDADomain.UseCases.DocumentUseCases;

/// <summary>
/// Use case pour créer un document utilisateur.
/// Si <paramref name="fileService"/> est fourni, le fichier est uploadé avant la création (cas API).
/// Sinon, l'URL est utilisée directement depuis le DTO (cas JDD / seeding).
/// </summary>
public class CreateDocumentUseCase(IRepositoryFactory repositoryFactory, IFileService? fileService = null)
{
    public async Task<Document> ExecuteAsync(long userId, IFormFile? file, CreateDocumentDto dto)
    {
        var user = await repositoryFactory.UserRepository().FindAsync(userId);

        CheckBusinessRules(user, userId, file, dto);

        var existing = (await repositoryFactory.DocumentRepository()
            .FindByConditionAsync(d => d.UserId == userId && d.Type == dto.Type))
            .FirstOrDefault();

        if (existing != null)
        {
            if (fileService != null)
                await fileService.DeleteDocumentAsync(existing.Url);

            await repositoryFactory.DocumentRepository().DeleteAsync(existing);
        }

        var url = fileService != null
            ? await fileService.UploadDocumentAsync(file!)
            : dto.Url!;

        var document = new Document
        {
            Url = url,
            Type = dto.Type,
            Status = dto.Status ?? DocumentStatus.PENDING,
            RejectionReason = dto.RejectionReason,
            UploadedAt = dto.UploadedAt ?? DateTime.UtcNow,
            UserId = userId
        };

        var created = await repositoryFactory.DocumentRepository().CreateAsync(document);
        await repositoryFactory.SaveChangesAsync();
        return created;
    }

    private void CheckBusinessRules(User? user, long userId, IFormFile? file, CreateDocumentDto dto)
    {
        if (userId <= 0 || user == null)
            throw new UserNotFoundException();

        if (fileService != null && (file == null || !fileService.IsValidDocument(file)))
            throw new InvalidDocumentFileException();

        if (fileService == null && dto.Url == null)
            throw new InvalidOperationException("Une URL doit être fournie si aucun fichier n'est uploadé.");
    }
}
