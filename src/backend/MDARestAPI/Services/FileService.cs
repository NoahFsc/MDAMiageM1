using MDADomain.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MDARestAPI.Services;

/// <summary>
/// Service de gestion des fichiers documents.
/// Les documents sont stockés dans un répertoire sécurisé hors du dossier wwwroot
/// afin de ne pas être accessibles directement via une URL publique.
/// </summary>
public class FileService(IWebHostEnvironment environment, ILogger<FileService> logger) : IFileService
{
    private const string DOCUMENT_DIRECTORY = "uploads/documents";
    private const long MAX_FILE_SIZE = 10 * 1024 * 1024; // 10 MB
    private readonly string[] _allowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];
    private readonly string[] _allowedMimeTypes = ["application/pdf", "image/jpeg", "image/png"];

    public async Task<string> UploadDocumentAsync(IFormFile file)
    {
        if (!IsValidDocument(file))
            throw new InvalidOperationException("Le fichier n'est pas un document valide.");

        // Stocker dans ContentRootPath/documents (hors wwwroot = non accessible publiquement)
        var documentsDir = Path.Combine(environment.ContentRootPath, DOCUMENT_DIRECTORY);

        if (!Directory.Exists(documentsDir))
        {
            Directory.CreateDirectory(documentsDir);
            logger.LogInformation("Répertoire documents créé : {Path}", documentsDir);
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(documentsDir, fileName);

        try
        {
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            logger.LogInformation("Document uploadé : {FileName}", fileName);

            // Retourner le chemin relatif au ContentRootPath
            return $"{DOCUMENT_DIRECTORY}/{fileName}";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de l'upload du document : {FileName}", file.FileName);
            throw new InvalidOperationException("Erreur lors de la sauvegarde du document.", ex);
        }
    }

    public async Task<bool> DeleteDocumentAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        try
        {
            var fullPath = Path.Combine(environment.ContentRootPath, filePath);

            if (File.Exists(fullPath))
            {
                await Task.Run(() => File.Delete(fullPath));
                logger.LogInformation("Document supprimé : {FilePath}", filePath);
                return true;
            }

            logger.LogWarning("Document non trouvé pour suppression : {FilePath}", filePath);
            return false;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la suppression du document : {FilePath}", filePath);
            return false;
        }
    }

    public bool IsValidDocument(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            logger.LogWarning("Fichier document vide ou null.");
            return false;
        }

        if (file.Length > MAX_FILE_SIZE)
        {
            logger.LogWarning("Document trop volumineux : {Size} bytes (max: {MaxSize})", file.Length, MAX_FILE_SIZE);
            return false;
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(extension))
        {
            logger.LogWarning("Extension document non autorisée : {Extension}", extension);
            return false;
        }

        if (!_allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
        {
            logger.LogWarning("Type MIME document non autorisé : {MimeType}", file.ContentType);
            return false;
        }

        return true;
    }
}
