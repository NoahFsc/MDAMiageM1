using MDADomain.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace MDARestAPI.Services;

/// <summary>
/// Service de gestion des images (upload, suppression, validation)
/// Upload de documents reprendra le même principe, mais dans un dossier sécurisé (non accessible directement via une URL) avec validation du profil
/// </summary>
public class ImageService(IWebHostEnvironment environment, ILogger<ImageService> logger)
    : IImageService
{
    private const string IMAGE_DIRECTORY = "uploads/images";
    private const long MAX_FILE_SIZE = 5 * 1024 * 1024; // 5 MB
    private readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private readonly string[] _allowedMimeTypes = ["image/jpeg", "image/png", "image/webp"];

    public async Task<string> UploadImageAsync(IFormFile file)
    {
        // Validation
        if (!IsValidImage(file))
        {
            throw new InvalidOperationException("Le fichier n'est pas une image valide");
        }

        // Déterminer le chemin racine (WebRootPath ou ContentRootPath/wwwroot)
        var webRootPath = environment.WebRootPath;
        if (string.IsNullOrEmpty(webRootPath))
        {
            // Si WebRootPath est null, créer le dossier wwwroot dans ContentRootPath
            webRootPath = Path.Combine(environment.ContentRootPath, "wwwroot");
            if (!Directory.Exists(webRootPath))
            {
                Directory.CreateDirectory(webRootPath);
                logger.LogInformation("Répertoire wwwroot créé : {Path}", webRootPath);
            }
        }

        // Créer le répertoire d'images s'il n'existe pas
        // Forcer le chemin en minuscules pour éviter les problèmes de casse sous Linux
        var uploadsDir = Path.Combine(webRootPath, "uploads");
        var imagesDir = Path.Combine(uploadsDir, "images");

        if (!Directory.Exists(uploadsDir))
        {
            Directory.CreateDirectory(uploadsDir);
            logger.LogInformation("Répertoire uploads créé : {Path}", uploadsDir);
        }

        if (!Directory.Exists(imagesDir))
        {
            Directory.CreateDirectory(imagesDir);
            logger.LogInformation("Répertoire images créé : {Path}", imagesDir);
        }

        var uploadPath = imagesDir;

        // Générer un nom de fichier unique avec GUID
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadPath, fileName);

        // Sauvegarder le fichier
        try
        {
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            logger.LogInformation("Image uploadée avec succès : {FileName}", fileName);

            // Retourner l'URL relative
            return $"/{IMAGE_DIRECTORY}/{fileName}";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de l'upload de l'image : {FileName}", file.FileName);
            throw new InvalidOperationException("Erreur lors de la sauvegarde de l'image", ex);
        }
    }

    public async Task<bool> DeleteImageAsync(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return false;
        }

        try
        {
            // Déterminer le chemin racine
            var webRootPath = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");

            // Extraire le chemin du fichier depuis l'URL (format: /uploads/images/guid.jpg)
            var fileName = Path.GetFileName(imageUrl);
            var filePath = Path.Combine(webRootPath, IMAGE_DIRECTORY, fileName);

            if (File.Exists(filePath))
            {
                await Task.Run(() => File.Delete(filePath));
                logger.LogInformation("Image supprimée : {FileName}", fileName);
                return true;
            }

            logger.LogWarning("Image non trouvée pour suppression : {ImageUrl}", imageUrl);
            return false;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur lors de la suppression de l'image : {ImageUrl}", imageUrl);
            return false;
        }
    }

    public bool IsValidImage(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            logger.LogWarning("Fichier vide ou null");
            return false;
        }

        // Vérifier la taille
        if (file.Length > MAX_FILE_SIZE)
        {
            logger.LogWarning("Fichier trop volumineux : {Size} bytes (max: {MaxSize})", file.Length, MAX_FILE_SIZE);
            return false;
        }

        // Vérifier l'extension
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(extension))
        {
            logger.LogWarning("Extension non autorisée : {Extension}", extension);
            return false;
        }

        // Vérifier le MIME type
        if (_allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant())) return true;
        logger.LogWarning("Type MIME non autorisé : {MimeType}", file.ContentType);
        return false;

    }
}







