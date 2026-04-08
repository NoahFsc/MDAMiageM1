using MDADataProviders.Data;
using MDADataProviders.Entities;
using MDADataProviders.Repositories;
using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace MDADataProviders.RepositoryFactories;

public class RepositoryFactory (
    MDADbContext context,
    UserManager<MDAUser> userManager,
    ILoggerFactory loggerFactory): IRepositoryFactory
{
    private IMDAUserRepository? _users;
    private IUserRepository? _userRepository;
    private IPhotoRepository? _photoRepository;
    private ICategoryRepository? _categoryRepository;
    private IListingRepository? _listingRepository;
    private IConversationRepository? _conversationRepository;
    private IMessageRepository? _messageRepository;
    private IBookingRepository? _bookingRepository;
    private IUnavailabilityRepository? _unavailabilityRepository;
    private IDocumentRepository? _documentRepository;

    public IMDAUserRepository MDAUserRepository()
    {
        _users ??= new MDAUserRepository(
            context ?? throw new InvalidOperationException(),
            userManager ?? throw new InvalidOperationException(),
            loggerFactory.CreateLogger<MDAUserRepository>()
        );
        return _users;
    }

    public IUserRepository UserRepository()
    {
        _userRepository ??= new UserRepository(
            context ?? throw new InvalidOperationException()
        );
        return _userRepository;
    }

    public IPhotoRepository PhotoRepository()
    {
        _photoRepository ??= new PhotoRepository(
            context ?? throw new InvalidOperationException()
        );
        return _photoRepository;
    }

    public ICategoryRepository CategoryRepository()
    {
        _categoryRepository ??= new CategoryRepository(
            context ?? throw new InvalidOperationException()
        );
        return _categoryRepository;
    }

    public IListingRepository ListingRepository()
    {
        _listingRepository ??= new ListingRepository(
            context ?? throw new InvalidOperationException()
        );
        return _listingRepository;
    }

    public IConversationRepository ConversationRepository()
    {
        _conversationRepository ??= new ConversationRepository(
            context ?? throw new InvalidOperationException()
        );
        return _conversationRepository;
    }

    public IMessageRepository MessageRepository()
    {
        _messageRepository ??= new MessageRepository(
            context ?? throw new InvalidOperationException()
        );
        return _messageRepository;
    }

    public IBookingRepository BookingRepository()
    {
        _bookingRepository ??= new BookingRepository(
            context ?? throw new InvalidOperationException()
        );
        return _bookingRepository;
    }

    public IUnavailabilityRepository UnavailabilityRepository()
    {
        _unavailabilityRepository ??= new UnavailabilityRepository(
            context ?? throw new InvalidOperationException()
        );
        return _unavailabilityRepository;
    }

    public IDocumentRepository DocumentRepository()
    {
        _documentRepository ??= new DocumentRepository(
            context ?? throw new InvalidOperationException()
        );
        return _documentRepository;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
    public async Task EnsureCreatedAsync()
    {
        await context.Database.EnsureCreatedAsync();
    }
    public async Task EnsureDeletedAsync()
    {
        await context.Database.EnsureDeletedAsync();
    }

}
