using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Services;
using MDADomain.UseCases.BookingUseCases;

namespace MDARestAPI.Services;

/// <summary>
/// Service d'arrière-plan qui vérifie quotidiennement les réservations
/// et effectue les transitions de statut automatiques :
/// - CONFIRMED → CONFIRMED_PHOTO_REQUIRED lorsque la date de début est atteinte
/// - IN_PROGRESS → IN_PROGRESS_PHOTO_REQUIRED lorsque la date de fin est atteinte
/// Un message est envoyé dans la conversation associée pour chaque transition.
/// </summary>
public class BookingStatusCronService(IServiceScopeFactory scopeFactory, ILogger<BookingStatusCronService> logger)
    : BackgroundService, IBookingStatusCronService
{
    private static readonly TimeSpan _interval = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("BookingStatusCronService démarré.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBookingTransitionsAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erreur lors du traitement des transitions de statut des réservations.");
            }

            await Task.Delay(_interval, stoppingToken);
        }

        logger.LogInformation("BookingStatusCronService arrêté.");
    }

    public async Task ProcessBookingTransitionsAsync()
    {
        using var scope = scopeFactory.CreateScope();
        var repositoryFactory = scope.ServiceProvider.GetRequiredService<IRepositoryFactory>();
        var imageService = scope.ServiceProvider.GetRequiredService<IImageService>();

        var useCase = new UpdateBookingStatusUseCase(repositoryFactory, imageService);
        int updatedCount = await useCase.ProcessTransitionsAsync();

        if (updatedCount > 0)
        {
            logger.LogInformation("{Count} réservation(s) mise(s) à jour automatiquement.", updatedCount);
        }
        else
        {
            logger.LogDebug("Aucune réservation à mettre à jour.");
        }
    }
}
