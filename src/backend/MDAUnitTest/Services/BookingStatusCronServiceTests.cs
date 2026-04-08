using System.Linq.Expressions;
using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.Services;
using MDARestAPI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace MDAUnitTest.Services;

[TestFixture]
public class BookingStatusCronServiceTests
{
    private Mock<IServiceScopeFactory> _scopeFactoryMock;
    private Mock<IServiceScope> _scopeMock;
    private Mock<IServiceProvider> _serviceProviderMock;
    private Mock<ILogger<BookingStatusCronService>> _loggerMock;

    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;
    private Mock<IMessageRepository> _messageRepositoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;
    private Mock<IImageService> _imageServiceMock;

    private static readonly User _borrower = new()
    {
        Id = 1,
        Username = "borrower",
        Email = "borrower@example.com",
        FirstName = "John",
        LastName = "Doe",
        Status = UserStatus.PENDING
    };

    private static readonly User _owner = new()
    {
        Id = 2,
        Username = "owner",
        Email = "owner@example.com",
        FirstName = "Jane",
        LastName = "Smith",
        Status = UserStatus.PENDING
    };

    private static readonly Category _category = new()
    {
        Id = 1,
        Label = "Outils"
    };

    private static readonly Listing _listing = new()
    {
        Id = 1,
        Title = "Perceuse",
        Details = "Perceuse sans fil",
        Owner = _owner,
        OwnerId = _owner.Id,
        Category = _category,
        CategoryId = _category.Id,
        CreatedAt = DateTime.UtcNow,
        Status = ListingStatus.ACTIVE,
        Type = ListingType.CLASSIC,
        Depots = [DepotType.HOME],
        Timeslots = [TimeslotType.WEEKEND]
    };

    private static Message CreateBookingLinkMessage(long bookingId) => new()
    {
        Id = bookingId,
        ConversationId = 1,
        Conversation = null!,
        SenderId = 1,
        Sender = null!,
        BookingId = bookingId,
        Content = "Demande de réservation",
        CreatedAt = DateTime.UtcNow,
        IsRead = false
    };

    private static Conversation CreateConversation() => new()
    {
        Id = 1,
        Listing = _listing,
        ListingId = _listing.Id,
        Borrower = _borrower,
        BorrowerId = _borrower.Id,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    [SetUp]
    public void Setup()
    {
        _scopeFactoryMock = new Mock<IServiceScopeFactory>();
        _scopeMock = new Mock<IServiceScope>();
        _serviceProviderMock = new Mock<IServiceProvider>();
        _loggerMock = new Mock<ILogger<BookingStatusCronService>>();

        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();
        _imageServiceMock = new Mock<IImageService>();

        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MessageRepository()).Returns(_messageRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);

        _messageRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Message, bool>>>() ))
            .ReturnsAsync((Expression<Func<Message, bool>> predicate) =>
            {
                var messages = new List<Message>
                {
                    CreateBookingLinkMessage(1),
                    CreateBookingLinkMessage(2),
                    CreateBookingLinkMessage(10)
                };
                var compiled = predicate.Compile();
                return messages.Where(compiled).ToList();
            });
        _conversationRepositoryMock
            .Setup(r => r.FindAsync(It.IsAny<long>()))
            .ReturnsAsync(CreateConversation());
        _messageRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Message>()))
            .ReturnsAsync((Message m) => m);
        _conversationRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Conversation>()))
            .Returns(Task.CompletedTask);

        _serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IRepositoryFactory)))
            .Returns(_repositoryFactoryMock.Object);
        _serviceProviderMock
            .Setup(sp => sp.GetService(typeof(IImageService)))
            .Returns(_imageServiceMock.Object);

        _scopeMock.SetupGet(s => s.ServiceProvider).Returns(_serviceProviderMock.Object);
        _scopeFactoryMock.Setup(sf => sf.CreateScope()).Returns(_scopeMock.Object);
    }

    [Test]
    public async Task ProcessBookingTransitionsAsync_TransitionsConfirmedAndInProgressBookings()
    {
        var confirmedBooking = new Booking
        {
            Id = 1,
            Borrower = _borrower,
            BorrowerId = _borrower.Id,
            Listing = _listing,
            ListingId = _listing.Id,
            CreatedAt = DateTime.UtcNow,
            Status = BookingStatus.CONFIRMED,
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddDays(2)
        };

        var inProgressBooking = new Booking
        {
            Id = 2,
            Borrower = _borrower,
            BorrowerId = _borrower.Id,
            Listing = _listing,
            ListingId = _listing.Id,
            CreatedAt = DateTime.UtcNow,
            Status = BookingStatus.IN_PROGRESS,
            StartDate = DateTime.UtcNow.Date.AddDays(-5),
            EndDate = DateTime.UtcNow.Date
        };

        var bookings = new List<Booking> { confirmedBooking, inProgressBooking };

        _bookingRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>() ))
            .ReturnsAsync((Expression<Func<Booking, bool>> predicate) =>
            {
                var compiled = predicate.Compile();
                return bookings.Where(compiled).ToList();
            });

        _bookingRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Booking>()))
            .Returns(Task.CompletedTask);

        var cron = new BookingStatusCronService(_scopeFactoryMock.Object, _loggerMock.Object);

        await cron.ProcessBookingTransitionsAsync();

        Assert.Multiple(() =>
        {
            Assert.That(confirmedBooking.Status, Is.EqualTo(BookingStatus.CONFIRMED_PHOTO_REQUIRED));
            Assert.That(inProgressBooking.Status, Is.EqualTo(BookingStatus.IN_PROGRESS_PHOTO_REQUIRED));
        });

        _bookingRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Booking>()), Times.Exactly(2));
        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task StartAsync_TriggersFirstCycleImmediately_BeforeInterval()
    {
        var confirmedBooking = new Booking
        {
            Id = 10,
            Borrower = _borrower,
            BorrowerId = _borrower.Id,
            Listing = _listing,
            ListingId = _listing.Id,
            CreatedAt = DateTime.UtcNow,
            Status = BookingStatus.CONFIRMED,
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddDays(1)
        };

        var bookings = new List<Booking> { confirmedBooking };
        var saveChangesCalled = false;

        _bookingRepositoryMock
            .Setup(r => r.FindByConditionAsync(It.IsAny<Expression<Func<Booking, bool>>>() ))
            .ReturnsAsync((Expression<Func<Booking, bool>> predicate) =>
            {
                var compiled = predicate.Compile();
                return bookings.Where(compiled).ToList();
            });

        _bookingRepositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Booking>()))
            .Returns(Task.CompletedTask);

        _repositoryFactoryMock
            .Setup(f => f.SaveChangesAsync())
            .Callback(() => saveChangesCalled = true)
            .Returns(Task.CompletedTask);

        var cron = new BookingStatusCronService(_scopeFactoryMock.Object, _loggerMock.Object);

        await cron.StartAsync(CancellationToken.None);

        for (var i = 0; i < 20 && !saveChangesCalled; i++)
        {
            await Task.Delay(50);
        }

        await cron.StopAsync(CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(saveChangesCalled, Is.True, "Le premier cycle du cron aurait dû se déclencher immédiatement.");
            Assert.That(confirmedBooking.Status, Is.EqualTo(BookingStatus.CONFIRMED_PHOTO_REQUIRED));
        });
    }
}
