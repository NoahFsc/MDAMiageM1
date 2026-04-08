using Microsoft.AspNetCore.Http;

namespace MDADomain.Services;

/// <summary>
/// Service de gestion des fichiers documents (upload dans un répertoire sécurisé non accessible via URL publique)
/// </summary>
public interface IFileService
{
    /// <summary>
    /// Upload un fichier document et retourne son chemin de stockage
    /// </summary>
    Task<string> UploadDocumentAsync(IFormFile file);

    /// <summary>
    /// Supprime un fichier document du stockage
    /// </summary>
    Task<bool> DeleteDocumentAsync(string filePath);

    /// <summary>
    /// Valide qu'un fichier est un document acceptable (PDF, JPEG, PNG)
    /// </summary>
    bool IsValidDocument(IFormFile? file);
}
