namespace MDADomain.DataAdapters.DataAdaptersFactory;

public interface IRepositoryFactory
{
    IMDAUserRepository MDAUserRepository();
    IUserRepository UserRepository();
    IPhotoRepository PhotoRepository();
    ICategoryRepository CategoryRepository();
    IListingRepository ListingRepository();
    IConversationRepository ConversationRepository();
    IMessageRepository MessageRepository();
    IBookingRepository BookingRepository();
    IUnavailabilityRepository UnavailabilityRepository();
    IDocumentRepository DocumentRepository();
    Task EnsureDeletedAsync();
    Task EnsureCreatedAsync();
    Task SaveChangesAsync();
}
