using MDADomain.DataAdapters.DataAdaptersFactory;

namespace MDADomain.JDD;

public abstract class BdBuilder(IRepositoryFactory repositoryFactory)
{
    protected readonly IRepositoryFactory RepositoryFactory = repositoryFactory;
    public async Task BuildMdaBdAsync()
    {
        // Suppression de la BD
        Console.WriteLine("Suppression et recréation de la BD");
        await RegenererBdAsync();

        // Création des catégories
        Console.WriteLine("BuildCategories");
        await BuildCategoriesAsync();

        // Création des utilisateurs
        Console.WriteLine("BuildUsers");
        await BuildUsersAsync();

        // Gestion de la sécurité
        Console.WriteLine("BuildMDAUsers");
        await BuildMdaUsersAsync();

        // Création des annonces
        Console.WriteLine("BuildListings");
        await BuildListingsAsync();

        // Création des photos
        Console.WriteLine("BuildPhotos");
        await BuildPhotosAsync();

        // Création des conversations
        Console.WriteLine("BuildConversations");
        await BuildConversationsAsync();

        // Création des messages
        Console.WriteLine("BuildMessages");
        await BuildMessagesAsync();

        // Création des indisponibilités (avant les réservations pour la vérification de disponibilité)
        Console.WriteLine("BuildUnavailabilities");
        await BuildUnavailabilitiesAsync();

        // Création des réservations
        Console.WriteLine("BuildBookings");
        await BuildBookingsAsync();

        // Création des documents
        Console.WriteLine("BuildDocuments");
        await BuildDocumentsAsync();
    }

    protected abstract Task RegenererBdAsync();
    protected abstract Task BuildCategoriesAsync();
    protected abstract Task BuildUsersAsync();
    protected abstract Task BuildMdaUsersAsync();
    protected abstract Task BuildListingsAsync();
    protected abstract Task BuildPhotosAsync();
    protected abstract Task BuildConversationsAsync();
    protected abstract Task BuildBookingsAsync();
    protected abstract Task BuildMessagesAsync();
    protected abstract Task BuildUnavailabilitiesAsync();
    protected abstract Task BuildDocumentsAsync();
}
