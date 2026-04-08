using Microsoft.AspNetCore.Http;

namespace MDADomain.Services;

/// <summary>
/// Service de gestion des images
/// </summary>
public interface IImageService
{
    /// <summary>
    /// Upload une image et retourne son URL
    /// </summary>
    /// <param name="file">Fichier image à uploader</param>
    /// <returns>URL relative de l'image uploadée</returns>
    Task<string> UploadImageAsync(IFormFile file);

    /// <summary>
    /// Supprime une image du stockage
    /// </summary>
    /// <param name="imageUrl">URL de l'image à supprimer</param>
    /// <returns>True si la suppression a réussi</returns>
    Task<bool> DeleteImageAsync(string imageUrl);

    /// <summary>
    /// Valide qu'un fichier est une image acceptable
    /// </summary>
    /// <param name="file">Fichier à valider</param>
    /// <returns>True si le fichier est une image valide</returns>
    bool IsValidImage(IFormFile file);
}
