using System.Linq.Expressions;
using MDADomain.DataAdapters;
using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Dtos;
using MDADomain.Entities;
using MDADomain.Exceptions.BookingExceptions;
using MDADomain.Exceptions.ConversationExceptions;
using MDADomain.Exceptions.UserExceptions;
using MDADomain.Services;
using MDADomain.UseCases.BookingUseCases;
using Moq;

namespace MDAUnitTest.UseCases.BookingUseCases;

[TestFixture]
public class CreateBookingUseCaseTests
{
    private Mock<IRepositoryFactory> _repositoryFactoryMock;
    private Mock<IBookingRepository> _bookingRepositoryMock;
    private Mock<IMessageRepository> _messageRepositoryMock;
    private Mock<IConversationRepository> _conversationRepositoryMock;
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IAvailabilityService> _availabilityServiceMock;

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
        OwnerId = 2,
        Category = _category,
        CategoryId = 1,
        CreatedAt = DateTime.UtcNow,
        Status = ListingStatus.ACTIVE,
        Type = ListingType.CLASSIC,
        Depots = [DepotType.HOME],
        Timeslots = [TimeslotType.WEEKEND]
    };

    private static readonly Conversation _conversation = new()
    {
        Id = 1,
        Listing = _listing,
        ListingId = 1,
        Borrower = _borrower,
        BorrowerId = 1,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    private static readonly DateTime _startDate = DateTime.UtcNow.Date.AddDays(1);
    private static readonly DateTime _endDate = DateTime.UtcNow.Date.AddDays(5);

    [SetUp]
    public void Setup()
    {
        _repositoryFactoryMock = new Mock<IRepositoryFactory>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _conversationRepositoryMock = new Mock<IConversationRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _availabilityServiceMock = new Mock<IAvailabilityService>();

        _repositoryFactoryMock.Setup(f => f.BookingRepository()).Returns(_bookingRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.MessageRepository()).Returns(_messageRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.ConversationRepository()).Returns(_conversationRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.UserRepository()).Returns(_userRepositoryMock.Object);
        _repositoryFactoryMock.Setup(f => f.SaveChangesAsync()).Returns(Task.CompletedTask);
    }

    private void SetupValidScenario()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(_borrower.Id))
            .ReturnsAsync(_borrower);
        _availabilityServiceMock.Setup(s => s.IsTimeSlotAvailableAsync(_listing.Id, _startDate, _endDate))
            .ReturnsAsync(true);
        _bookingRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Booking>()))
            .ReturnsAsync((Booking b) => new Booking
            {
                Id = 1,
                Borrower = b.Borrower,
                BorrowerId = b.BorrowerId,
                Listing = b.Listing,
                ListingId = b.ListingId,
                CreatedAt = b.CreatedAt,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                Status = b.Status
            });
        _messageRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Message>()))
            .ReturnsAsync((Message m) => m);
    }

    [Test]
    public async Task ExecuteAsync_ValidBooking_ReturnsCreatedBooking()
    {
        SetupValidScenario();
        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        var (result, bookingMessage) = await uc.ExecuteAsync(_borrower.Id, dto);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.Status, Is.EqualTo(BookingStatus.PENDING));
            Assert.That(result.StartDate, Is.EqualTo(_startDate));
            Assert.That(result.EndDate, Is.EqualTo(_endDate));
            Assert.That(bookingMessage.Booking, Is.Not.Null);
        });
    }

    [Test]
    public async Task ExecuteAsync_ValidBooking_CreatesMessageInConversation()
    {
        SetupValidScenario();
        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        await uc.ExecuteAsync(_borrower.Id, dto);

        _messageRepositoryMock.Verify(r => r.CreateAsync(It.Is<Message>(m =>
            m.ConversationId == _conversation.Id &&
            m.SenderId == _borrower.Id &&
            m.Booking != null)), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ValidBooking_UpdatesConversation()
    {
        SetupValidScenario();
        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        await uc.ExecuteAsync(_borrower.Id, dto);

        _conversationRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Conversation>(c =>
            c.Id == _conversation.Id)), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ValidBooking_CallsAvailabilityService()
    {
        SetupValidScenario();
        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        await uc.ExecuteAsync(_borrower.Id, dto);

        _availabilityServiceMock.Verify(s => s.IsTimeSlotAvailableAsync(
            _listing.Id, _startDate, _endDate), Times.Once);
    }

    [Test]
    public async Task ExecuteAsync_ValidBooking_CallsSaveChanges()
    {
        SetupValidScenario();
        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        await uc.ExecuteAsync(_borrower.Id, dto);

        _repositoryFactoryMock.Verify(f => f.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public void ExecuteAsync_InvalidUserId_ThrowsUserNotFoundException()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(It.IsAny<long>()))
            .ReturnsAsync((User?)null);

        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(0, dto));
    }

    [Test]
    public void ExecuteAsync_UserNotFound_ThrowsUserNotFoundException()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(99))
            .ReturnsAsync((User?)null);

        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        Assert.ThrowsAsync<UserNotFoundException>(() => uc.ExecuteAsync(99, dto));
    }

    [Test]
    public void ExecuteAsync_ConversationNotFound_ThrowsConversationNotFoundException()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(99))
            .ReturnsAsync((Conversation?)null);
        _userRepositoryMock.Setup(r => r.FindAsync(_borrower.Id))
            .ReturnsAsync(_borrower);

        var dto = new CreateBookingDto { ConversationId = 99, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        Assert.ThrowsAsync<ConversationNotFoundException>(() => uc.ExecuteAsync(_borrower.Id, dto));
    }

    [Test]
    public void ExecuteAsync_OwnerTriesToBook_ThrowsSelfBookingException()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(_owner.Id))
            .ReturnsAsync(_owner);

        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        Assert.ThrowsAsync<SelfBookingException>(() => uc.ExecuteAsync(_owner.Id, dto));
    }

    [Test]
    public void ExecuteAsync_StartDateInThePast_ThrowsArgumentException()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(_borrower.Id))
            .ReturnsAsync(_borrower);

        var pastDate = DateTime.UtcNow.Date.AddDays(-3);
        var dto = new CreateBookingDto { ConversationId = 1, StartDate = pastDate, EndDate = pastDate.AddDays(2) };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        Assert.ThrowsAsync<ArgumentException>(() => uc.ExecuteAsync(_borrower.Id, dto));
    }

    [Test]
    public void ExecuteAsync_StartDateAfterEndDate_ThrowsArgumentException()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(_borrower.Id))
            .ReturnsAsync(_borrower);

        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _endDate, EndDate = _startDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        Assert.ThrowsAsync<ArgumentException>(() => uc.ExecuteAsync(_borrower.Id, dto));
    }

    [Test]
    public void ExecuteAsync_StartDateEqualsEndDate_ThrowsArgumentException()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(_borrower.Id))
            .ReturnsAsync(_borrower);

        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _startDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        Assert.ThrowsAsync<ArgumentException>(() => uc.ExecuteAsync(_borrower.Id, dto));
    }

    [Test]
    public void ExecuteAsync_TimeSlotUnavailable_ThrowsTimeSlotUnavailableException()
    {
        _conversationRepositoryMock.Setup(r => r.FindAsync(_conversation.Id))
            .ReturnsAsync(_conversation);
        _userRepositoryMock.Setup(r => r.FindAsync(_borrower.Id))
            .ReturnsAsync(_borrower);
        _availabilityServiceMock.Setup(s => s.IsTimeSlotAvailableAsync(_listing.Id, _startDate, _endDate))
            .ReturnsAsync(false);

        var dto = new CreateBookingDto { ConversationId = 1, StartDate = _startDate, EndDate = _endDate };
        var uc = new CreateBookingUseCase(_repositoryFactoryMock.Object, _availabilityServiceMock.Object);

        Assert.ThrowsAsync<TimeSlotUnavailableException>(() => uc.ExecuteAsync(_borrower.Id, dto));
    }
}
