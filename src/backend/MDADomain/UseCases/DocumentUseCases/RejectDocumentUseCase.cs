using System;
using System.Reflection;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.DocumentExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Helpers;
using MDADomain.Services;
using MDADomain.UseCases.ListingUseCases;

namespace MDADomain.UseCases.DocumentUseCases;

/// <summary>
/// Use case pour rejeter un document (admin uniquement)
/// </summary>
public class RejectDocumentUseCase(IRepositoryFactory repositoryFactory, IEmailService emailService)
{
    public async Task<Document> ExecuteAsync(long adminId, long documentId, RejectDocumentDto dto)
    {
        var admin = await repositoryFactory.UserRepository().FindAsync(adminId);
        var document = await repositoryFactory.DocumentRepository().FindAsync(documentId);

        CheckBusinessRules(admin, adminId, document, dto.Reason);

        document!.Status = DocumentStatus.REJECTED;
        document.RejectionReason = dto.Reason;

        await repositoryFactory.DocumentRepository().UpdateAsync(document);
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
                Object = "Rejet de votre document – Main dans l'Amiens",
                Message = EmailTemplateBuilder.Build(
                    pageTitle: "Rejet de votre document",
                    firstName: owner.FirstName,
                    bodyText: "Un administrateur a rejeté votre document.",
                    infoBoxTitle: "Document concerné",
                    infoBoxContent: $"<strong>Type de document :</strong> {documentTypeLabel}<br/>" +
                                    $"<strong>Raison du rejet :</strong> {dto.Reason}",
                    closingText: "Si vous pensez qu'il s'agit d'une erreur ou si vous avez des questions, n'hésitez pas à contacter notre équipe via la plateforme."
                )
            });
        }

        return document;
    }

    private static void CheckBusinessRules(User? admin, long adminId, Document? document, string reason)
    {
        if (adminId <= 0 || admin == null)
            throw new UserNotFoundException();

        if (document == null)
            throw new DocumentNotFoundException();

        if (document.Status == DocumentStatus.REJECTED)
            throw new DocumentAlreadyRejectedException();

        if (document.Status == DocumentStatus.APPROVED)
            throw new DocumentAlreadyApprovedException();

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("La raison du rejet ne peut pas être vide.");
    }
}
