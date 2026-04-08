using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.DocumentExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Helpers;
using MDADomain.Services;

namespace MDADomain.UseCases.DocumentUseCases;

/// <summary>
/// Use case pour valider un document (admin uniquement)
/// </summary>
public class ValidateDocumentUseCase(IRepositoryFactory repositoryFactory, IEmailService emailService)
{
    public async Task<Document> ExecuteAsync(long adminId, long documentId)
    {
        var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
        var document = await repositoryFactory.DocumentRepository().FindAsync(documentId);

        CheckBusinessRules(admin, adminId, document);

        document!.Status = DocumentStatus.APPROVED;
        document.RejectionReason = null;

        await repositoryFactory.DocumentRepository().UpdateAsync(document);

        var userDocs = await repositoryFactory.DocumentRepository()
            .FindByConditionAsync(d => d.UserId == document.UserId);

        var hasIdentityApproved = userDocs.Any(d => d.Type == DocumentType.IDENTITY_CARD && d.Status == DocumentStatus.APPROVED);
        var hasAddressApproved  = userDocs.Any(d => d.Type == DocumentType.PROOF_OF_ADDRESS && d.Status == DocumentStatus.APPROVED);

        if (hasIdentityApproved && hasAddressApproved)
        {
            var user = await repositoryFactory.UserRepository().FindAsync(document.UserId);
            if (user != null && user.Status == UserStatus.PENDING)
            {
                user.Status = UserStatus.ACTIVE;
                await repositoryFactory.UserRepository().UpdateAsync(user);
            }
        }

        await repositoryFactory.SaveChangesAsync();

        var owner = await repositoryFactory.UserRepository().FindAsync(document.UserId);
        if (owner != null)
        {
            var documentTypeLabel = document.Type switch
            {
                DocumentType.IDENTITY_CARD => "Carte d'identité",
                DocumentType.PROOF_OF_ADDRESS => "Justificatif de domicile",
                _ => "Autre"
            };

            await emailService.SendEmailAsync(new ContactRequestDto
            {
                Email = owner.Email,
                Object = "Validation de votre document – Main dans l'Amiens",
                Message = EmailTemplateBuilder.Build(
                    pageTitle: "Validation de votre document",
                    firstName: owner.FirstName,
                    bodyText: "Un administrateur a validé votre document.",
                    infoBoxTitle: "Document concerné",
                    infoBoxContent: $"<strong>Type de document :</strong> {documentTypeLabel}",
                    closingText: "Si vous pensez qu'il s'agit d'une erreur ou si vous avez des questions, n'hésitez pas à contacter notre équipe via la plateforme."
                )
            });
        }

        return document;
    }

    private static void CheckBusinessRules(User? admin, long adminId, Document? document)
    {
        if (adminId <= 0 || admin == null)
            throw new UserNotFoundException();

        if (document == null)
            throw new DocumentNotFoundException();

        if (document.Status == DocumentStatus.APPROVED)
            throw new DocumentAlreadyApprovedException();

        if (document.Status == DocumentStatus.REJECTED)
            throw new DocumentAlreadyRejectedException();
    }
}
