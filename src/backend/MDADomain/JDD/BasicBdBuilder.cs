using MDADomain.DataAdapters.DataAdaptersFactory;
using MDADomain.Entities;
using MDADomain.UseCases.CategoryUseCases;
using MDADomain.UseCases.ConversationUseCases;
using MDADomain.UseCases.DocumentUseCases;
using MDADomain.UseCases.ListingUseCases;
using MDADomain.UseCases.MessageUseCases;
using MDADomain.UseCases.PhotoUseCases;
using MDADomain.UseCases.Security;
using MDADomain.UseCases.UserUseCases;
using MDADomain.UseCases.BookingUseCases;
using MDADomain.UseCases.UnavailabilityUseCases;
using MDADomain.Dtos;

namespace MDADomain.JDD;

public class BasicBdBuilder(IRepositoryFactory repositoryFactory) : BdBuilder(repositoryFactory)
{
    private const string PASSWORD = "MDA-2026";

    private struct UserGestionnaire
    {
        public string Username;
        public string Email;
    }

    private readonly UserGestionnaire[] _usersGestionnaires =
    [
        new() { Username = "Mairie", Email = "admin@mda.fr" },
    ];

    private readonly User[] _users =
    [
        new()
        {
            Username = "noah.faisca",
            Email = "noah.faisca@gmail.com",
            FirstName = "Noah",
            LastName = "Faisca",
            Status = UserStatus.ACTIVE,
            Phone = "0642103809",
            Street = "51 Avenue LOUIS BLANC",
            City = "Amiens",
            PostalCode = "80000",
            Longitude = 2.2957,
            Latitude = 49.8941,
            IsAdmin = true
        },
        new()
        {
            Username = "antoine.mille",
            Email = "contact@antoinemlle.fr",
            FirstName = "Antoine",
            LastName = "Mille",
            Status = UserStatus.ACTIVE,
            Phone = "0783701250",
            Street = "26 voie des champs vignerons",
            City = "Dury",
            PostalCode = "80480",
            Longitude = 2.2644,
            Latitude = 49.8534,
            IsAdmin = false
        },
        new()
        {
            Username = "lucas.gonthier",
            Email = "lucasgonthier2004@gmail.com",
            FirstName = "Lucas",
            LastName = "Gonthier",
            Status = UserStatus.PENDING,
            Phone = "0612345678",
            Street = "12 Rue des Jacobins",
            City = "Amiens",
            PostalCode = "80000",
            Longitude = 2.3012,
            Latitude = 49.8956,
            IsAdmin = false
        },
        new()
        {
            Username = "sara.terrier",
            Email = "sara.terrier@outlook.fr",
            FirstName = "Sara",
            LastName = "Terrier",
            Status = UserStatus.PENDING,
            Phone = "0698765432",
            Street = "8 Rue Saint-Leu",
            City = "Amiens",
            PostalCode = "80000",
            Longitude = 2.2980,
            Latitude = 49.8970,
            IsAdmin = false
        }
    ];

    private List<Booking> GetBookings() =>
    [
        // Booking perceuse
        new Booking
        {
            Borrower = _users[1],
            BorrowerId = 2,
            Listing = GetListings()[0],
            ListingId = 1,
            CreatedAt = DateTime.UtcNow.AddMinutes(5),
            StartDate = DateTime.UtcNow.AddDays(4).Date,
            EndDate = DateTime.UtcNow.AddDays(5).Date,
            Status = BookingStatus.PENDING
        },
        // Booking tondeuse
        new Booking
        {
            Borrower = _users[1],
            BorrowerId = 2,
            Listing = GetListings()[1],
            ListingId = 2,
            CreatedAt = DateTime.UtcNow.AddMinutes(5),
            StartDate = DateTime.UtcNow.AddDays(3).Date,
            EndDate = DateTime.UtcNow.AddDays(4).Date,
            Status = BookingStatus.CONFIRMED_PHOTO_REQUIRED
        },
        // Booking scie
        new Booking
        {
            Borrower = _users[0],
            BorrowerId = 1,
            Listing = GetListings()[10],
            ListingId = 11,
            CreatedAt = DateTime.UtcNow.AddMinutes(5),
            StartDate = DateTime.UtcNow.AddDays(1).Date,
            EndDate = DateTime.UtcNow.AddDays(3).Date,
            Status = BookingStatus.IN_PROGRESS_PHOTO_REQUIRED
        }
    ];

    private List<Unavailability> GetUnavailabilities() =>
    [
        new Unavailability
        {
            StartDate = DateTime.UtcNow.AddDays(15).Date,
            EndDate = DateTime.UtcNow.AddDays(20).Date,
            Listing = GetListings()[4],
            ListingId = 5
        },
        new Unavailability
        {
            StartDate = DateTime.UtcNow.AddDays(20).Date,
            EndDate = DateTime.UtcNow.AddDays(25).Date,
            Listing = GetListings()[7],
            ListingId = 8
        }
    ];

    private readonly Category[] _category =
    [
        new Category { Label = "Outils" },
        new Category { Label = "Jardinage" },
        new Category { Label = "Service" },
        new Category { Label = "Loisirs" }
    ];

    private readonly Photo[] _photos =
    [
        new Photo { Url = "/uploads/images/perceuse.jpg", Index = 1, ListingId = 1 },
        new Photo { Url = "/uploads/images/tondeuse.jpg", Index = 1, ListingId = 2 },
        new Photo { Url = "/uploads/images/animaux.jpg", Index = 1, ListingId = 3 },
        new Photo { Url = "/uploads/images/echelle.jpg", Index = 1, ListingId = 4 },
        new Photo { Url = "/uploads/images/taille-haie.jpg", Index = 1, ListingId = 5 },
        new Photo { Url = "/uploads/images/switch.jpg", Index = 1, ListingId = 6 },
        new Photo { Url = "/uploads/images/demenagement.jpg", Index = 1, ListingId = 7 },
        new Photo { Url = "/uploads/images/karcher.jpg", Index = 1, ListingId = 8 },
        new Photo { Url = "/uploads/images/guitare.jpg", Index = 1, ListingId = 9 },
        new Photo { Url = "/uploads/images/brouette.jpg", Index = 1, ListingId = 10 },
        new Photo { Url = "/uploads/images/scie.jpg", Index = 1, ListingId = 11 },
        new Photo { Url = "/uploads/images/informatique.jpg", Index = 1, ListingId = 12 },
    ];

    // Méthode pour créer les listings avec les bonnes références, on ne peut pas accéder à users ou category sinon.
    private List<Listing> GetListings() =>
    [
        // Listings 1-9 : Noah (OwnerId = 1)
        new Listing
        {
            Title = "Perceuse sans fil Bosch",
            Details =
                "Perceuse visseuse sans fil 18V avec 2 batteries et chargeur. Parfait état, peu utilisée. Idéal pour petits travaux de bricolage. Disponible pour prêt de courte durée.",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 11),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[0],
            CategoryId = 1,
            Depots = [DepotType.HOME, DepotType.PUBLIC_PLACE],
            Timeslots = [TimeslotType.AFTERNOON, TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Tondeuse électrique Ryobi",
            Details =
                "Tondeuse électrique 1600W, largeur de coupe 37cm. Bac de ramassage 40L. Fonctionne parfaitement. Câble de 15m fourni.",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 13),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[1],
            CategoryId = 2,
            Depots = [DepotType.HOME],
            Timeslots = [TimeslotType.MORNING, TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Garde d'animaux le week-end",
            Details =
                "Je propose de garder vos animaux (chiens, chats) pendant le week-end ou vos vacances. Jardin clôturé disponible. Expérience avec tous types d'animaux depuis 5 ans.",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 9),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[2],
            CategoryId = 3,
            Depots = [DepotType.HOME, DepotType.DEPOT],
            Timeslots = [TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Recherche échelle télescopique",
            Details =
                "Bonjour, je cherche à emprunter une échelle télescopique pour repeindre mes plafonds. Besoin pour 2-3 jours maximum. Je me déplace pour récupérer.",
            Type = ListingType.SEARCH,
            CreatedAt = new DateTime(2026, 2, 15),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[0],
            CategoryId = 1,
            Depots = [DepotType.PUBLIC_PLACE, DepotType.DEPOT],
            Timeslots = [TimeslotType.EVENING, TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Taille-haie électrique Makita",
            Details =
                "Taille-haie électrique 550W, lame 60cm. Très bon état, entretenu régulièrement. Disponible pour prêt contre petite caution.",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 6),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[1],
            CategoryId = 2,
            Depots = [DepotType.HOME, DepotType.PUBLIC_PLACE],
            Timeslots = [TimeslotType.AFTERNOON],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Console Nintendo Switch + jeux",
            Details =
                "Console Nintendo Switch avec 3 jeux (Mario Kart, Zelda BOTW, Animal Crossing). Manettes + dock + câbles inclus. Parfait pour occuper les enfants !",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 14),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[3],
            CategoryId = 4,
            Depots = [DepotType.HOME, DepotType.DEPOT],
            Timeslots = [TimeslotType.EVENING, TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Recherche aide déménagement samedi",
            Details =
                "Cherche personne pour m'aider à déménager quelques meubles samedi prochain. Véhicule disponible, juste besoin de bras ! Durée estimée : 3-4h.",
            Type = ListingType.SEARCH,
            CreatedAt = new DateTime(2026, 2, 16),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[2],
            CategoryId = 3,
            Depots = [DepotType.PUBLIC_PLACE],
            Timeslots = [TimeslotType.MORNING, TimeslotType.AFTERNOON],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Karcher K5 - Nettoyeur haute pression",
            Details =
                "Nettoyeur haute pression Karcher K5 Premium avec accessoires (lance, buse rotative, détergent). Idéal terrasses, voitures, façades.",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 10),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[0],
            CategoryId = 1,
            Depots = [DepotType.HOME],
            Timeslots = [TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Cours de guitare débutant",
            Details =
                "Guitariste expérimenté propose cours de guitare pour débutants. Tous âges acceptés. Méthode ludique et progressive. Possibilité à domicile.",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 8),
            Owner = _users[0],
            OwnerId = 1,
            Category = _category[3],
            CategoryId = 4,
            Depots = [DepotType.HOME, DepotType.PUBLIC_PLACE, DepotType.DEPOT],
            Timeslots = [TimeslotType.EVENING, TimeslotType.WEEKEND],
            Status = ListingStatus.PENDING
        },

        // Listings 10-11-12 : Antoine (OwnerId = 2)
        new Listing
        {
            Title = "Recherche brouette pour jardinage",
            Details =
                "Bonjour, j'aurais besoin d'emprunter une brouette pour évacuer des déchets verts ce week-end. Merci !",
            Type = ListingType.SEARCH,
            CreatedAt = new DateTime(2026, 2, 15),
            Owner = _users[1],
            OwnerId = 2,
            Category = _category[1],
            CategoryId = 2,
            Depots = [DepotType.PUBLIC_PLACE, DepotType.DEPOT],
            Timeslots = [TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Scie circulaire Dewalt",
            Details =
                "Scie circulaire professionnelle Dewalt 1600W. Lame neuve 190mm. Parfait pour coupes précises bois et panneaux. Guide parallèle inclus.",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 12),
            Owner = _users[1],
            OwnerId = 2,
            Category = _category[0],
            CategoryId = 1,
            Depots = [DepotType.HOME, DepotType.DEPOT],
            Timeslots = [TimeslotType.AFTERNOON, TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        },

        new Listing
        {
            Title = "Aide informatique - Dépannage PC",
            Details =
                "Je propose mon aide pour dépannage informatique : installation logiciels, nettoyage virus, récupération données, configuration Internet. Déplacement possible.",
            Type = ListingType.CLASSIC,
            CreatedAt = new DateTime(2026, 2, 7),
            Owner = _users[1],
            OwnerId = 2,
            Category = _category[2],
            CategoryId = 3,
            Depots = [DepotType.HOME, DepotType.PUBLIC_PLACE],
            Timeslots = [TimeslotType.EVENING, TimeslotType.WEEKEND],
            Status = ListingStatus.ACTIVE
        }
    ];

    private List<Conversation> GetConversations() =>
    [
        // Conv 1 : Antoine emprunte la perceuse à Noah
        new Conversation
        {
            Listing = GetListings()[0],
            ListingId = 1,
            Borrower = _users[1],
            BorrowerId = 2,
            CreatedAt = new DateTime(2026, 3, 10),
            UpdatedAt = new DateTime(2026, 3, 10)
        },

        // Conv 2 : Antoine emprunte la tondeuse à Noah
        new Conversation
        {
            Listing = GetListings()[1],
            ListingId = 2,
            Borrower = _users[1],
            BorrowerId = 2,
            CreatedAt = new DateTime(2026, 3, 12),
            UpdatedAt = new DateTime(2026, 3, 12)
        },

        // Conv 3 : Noah emprunte la scie à Antoine
        new Conversation
        {
            Listing = GetListings()[10],
            ListingId = 11,
            Borrower = _users[0],
            BorrowerId = 1,
            CreatedAt = new DateTime(2026, 3, 15),
            UpdatedAt = new DateTime(2026, 3, 15)
        }
    ];

    private List<Message> GetMessages() =>
    [
        // Conv 1 — Antoine ↔ Noah, perceuse (booking PENDING)
        new Message
        {
            Conversation = GetConversations()[0],
            ConversationId = 1,
            Sender = _users[1],
            SenderId = 2,
            Content = "Bonjour, j'ai vu votre annonce pour la perceuse. Seriez-vous disponible pour un emprunt dans les prochains jours ?",
            IsRead = true
        },

        new Message
        {
            Conversation = GetConversations()[0],
            ConversationId = 1,
            Sender = _users[0],
            SenderId = 1,
            Content = "Bonjour Antoine ! Oui, elle est disponible à ces dates. N'hésitez pas à envoyer une demande de réservation.",
            IsRead = true
        },

        // Conv 2 — Antoine ↔ Noah, tondeuse (booking CONFIRMED_PHOTO_REQUIRED)
        new Message
        {
            Conversation = GetConversations()[1],
            ConversationId = 2,
            Sender = _users[1],
            SenderId = 2,
            Content = "Bonjour Noah, serait-il possible d'emprunter ta tondeuse pour tondre mon jardin la semaine prochaine ?",
            IsRead = true
        },

        new Message
        {
            Conversation = GetConversations()[1],
            ConversationId = 2,
            Sender = _users[0],
            SenderId = 1,
            Content = "Salut Antoine ! Pas de problème, je viens de confirmer ta réservation. N'oublie pas de prendre une photo de la tondeuse quand tu viendras la récupérer pour démarrer l'emprunt.",
            IsRead = true
        },

        // Conv 3 — Noah ↔ Antoine, scie (booking IN_PROGRESS_PHOTO_REQUIRED)
        new Message
        {
            Conversation = GetConversations()[2],
            ConversationId = 3,
            Sender = _users[0],
            SenderId = 1,
            Content = "Bonjour Antoine, j'aurais besoin de ta scie circulaire pour quelques travaux de menuiserie. Tu serais disponible bientôt ?",
            IsRead = true
        },

        new Message
        {
            Conversation = GetConversations()[2],
            ConversationId = 3,
            Sender = _users[1],
            SenderId = 2,
            Content = "Bien sûr Noah ! Elle est disponible, je te la prépare. Envoie-moi une demande de réservation.",
            IsRead = true
        }
    ];

        private List<Document> GetDocuments() =>
    [
        new Document
        {
            Url = "uploads/documents/cni.pdf",
            Type = DocumentType.IDENTITY_CARD,
            Status = DocumentStatus.APPROVED,
            UploadedAt = DateTime.UtcNow.AddDays(-15),
            UserId = 1
        },
        new Document
        {
            Url = "uploads/documents/address.pdf",
            Type = DocumentType.PROOF_OF_ADDRESS,
            Status = DocumentStatus.APPROVED,
            UploadedAt = DateTime.UtcNow.AddDays(-10),
            UserId = 1
        },
        new Document
        {
            Url = "uploads/documents/cni.pdf",
            Type = DocumentType.IDENTITY_CARD,
            Status = DocumentStatus.APPROVED,
            UploadedAt = DateTime.UtcNow.AddDays(-15),
            UserId = 2
        },
        new Document
        {
            Url = "uploads/documents/address.pdf",
            Type = DocumentType.PROOF_OF_ADDRESS,
            Status = DocumentStatus.APPROVED,
            UploadedAt = DateTime.UtcNow.AddDays(-10),
            UserId = 2
        },
        new Document
        {
            Url = "uploads/documents/cni.pdf",
            Type = DocumentType.IDENTITY_CARD,
            Status = DocumentStatus.PENDING,
            UploadedAt = DateTime.UtcNow.AddDays(-7),
            UserId = 3
        },
        new Document
        {
            Url = "uploads/documents/address.pdf",
            Type = DocumentType.PROOF_OF_ADDRESS,
            Status = DocumentStatus.PENDING,
            UploadedAt = DateTime.UtcNow.AddDays(-7),
            UserId = 3
        },
        new Document
        {
            Url = "uploads/documents/cni.pdf",
            Type = DocumentType.IDENTITY_CARD,
            Status = DocumentStatus.REJECTED,
            RejectionReason = "Document illisible, veuillez soumettre une photo plus nette.",
            UploadedAt = DateTime.UtcNow.AddDays(-7),
            UserId = 4
        }
    ];

    private readonly IRepositoryFactory _repositoryFactory = repositoryFactory;

    protected override async Task RegenererBdAsync()
    {
        await _repositoryFactory.EnsureDeletedAsync();
        await _repositoryFactory.EnsureCreatedAsync();
    }

    protected override async Task BuildUsersAsync()
    {
        var uc = new CreateUserUseCase(_repositoryFactory);
        foreach (var user in _users)
        {
            await uc.ExecuteAsync(user.Email, user.Username, PASSWORD, user);
        }
    }

    protected override async Task BuildCategoriesAsync()
    {
        CreateCategoryUseCase uc = new CreateCategoryUseCase(_repositoryFactory);
        foreach (var category in _category)
        {
            await uc.ExecuteAsync(category.Label);
        }
    }

    protected override async Task BuildListingsAsync()
    {
        CreateListingUseCase uc = new CreateListingUseCase(_repositoryFactory);
        var listings = GetListings();
        foreach (var listing in listings)
        {
            await uc.ExecuteAsync(
                listing.Title,
                listing.Details,
                listing.OwnerId,
                listing.CategoryId,
                listing.Type,
                listing.Depots.ToList(),
                listing.Timeslots.ToList(),
                null,
                listing.Status);
        }
    }

    protected override async Task BuildPhotosAsync()
    {
        CreatePhotoUseCase uc = new CreatePhotoUseCase(_repositoryFactory);
        foreach (var photo in _photos)  {
            await uc.ExecuteAsync(photo.Url, photo.Index, photo.ListingId);
        }
    }

    protected override async Task BuildConversationsAsync()
    {
        var uc = new CreateConversationUseCase(_repositoryFactory);
        var conversations = GetConversations();
        foreach (var conversation in conversations)
        {
            await uc.ExecuteAsync(conversation.BorrowerId, new CreateConversationDto
            {
                ListingId = conversation.ListingId
            });
        }
    }

    protected override async Task BuildBookingsAsync()
    {
        var bookingUc = new CreateBookingUseCase(_repositoryFactory);
        var addReviewUseCase = new AddBookingReviewUseCase(_repositoryFactory);
        var messageUc = new CreateMessageUseCase(_repositoryFactory);
        var conversationRepository = _repositoryFactory.ConversationRepository();

        var bookings = GetBookings();
        foreach (var booking in bookings)
        {
            var conversation = (await conversationRepository.FindByConditionAsync(c =>
                c.ListingId == booking.ListingId &&
                c.BorrowerId == booking.BorrowerId)).FirstOrDefault();

            if (conversation == null)
            {
                continue;
            }

            var (createdBooking, _) = await bookingUc.ExecuteAsync(booking.BorrowerId, new CreateBookingDto
            {
                ConversationId = conversation.Id,
                CreatedAt = booking.CreatedAt,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate,
                Status = booking.Status
            });

            if (booking.Status == BookingStatus.FINISHED && booking.Note.HasValue && !string.IsNullOrWhiteSpace(booking.Comment))
            {
                await addReviewUseCase.ExecuteAsync(createdBooking.Id, booking.BorrowerId, booking.Note.Value, booking.Comment);
            }

            // Messages post-réservation pour la scie (conv 3, IN_PROGRESS)
            if (booking.ListingId == 11 && booking.BorrowerId == 1)
            {
                await messageUc.ExecuteAsync(1, new CreateMessageDto
                {
                    ConversationId = conversation.Id,
                    Content = "Coucou Antoine, j'ai bien récupéré la scie, merci ! J'ai une petite question : tu coupes à quelle profondeur pour du pin de 30mm ?"
                });
                await messageUc.ExecuteAsync(2, new CreateMessageDto
                {
                    ConversationId = conversation.Id,
                    Content = "Salut ! Règle la profondeur à environ 35mm pour avoir une coupe propre. N'hésite pas si t'as d'autres questions."
                });
                await messageUc.ExecuteAsync(1, new CreateMessageDto
                {
                    ConversationId = conversation.Id,
                    Content = "Parfait, merci ! J'ai presque terminé mes travaux, je pense te ramener la scie demain. Je valide la fin de l'emprunt depuis l'application."
                });
            }
        }
    }

    protected override async Task BuildMessagesAsync()
    {
        var uc = new CreateMessageUseCase(_repositoryFactory);
        var messages = GetMessages();
        foreach (var message in messages)
        {
            await uc.ExecuteAsync(message.SenderId, new CreateMessageDto
            {
                ConversationId = message.ConversationId,
                Content = message.Content
            });
        }
    }

    protected override async Task BuildMdaUsersAsync()
    {
        var uc = new CreateMdaUserUseCase(_repositoryFactory);

        // Création des utilisateurs du site (API)
        foreach (var user in _users)
        {
            await uc.ExecuteAsync(user.Email, user.Username, PASSWORD, user);
        }

        // Création des gestionnaires (API)
        foreach (var user in _usersGestionnaires)
        {
            await uc.ExecuteAsync(user.Email, user.Username, PASSWORD, null);
        }
    }

    protected override async Task BuildUnavailabilitiesAsync()
    {
        var uc = new CreateUnavailabilityUseCase(_repositoryFactory);
        var unavailabilities = GetUnavailabilities();
        foreach (var unavailability in unavailabilities)
        {
            await uc.ExecuteAsync(unavailability.Listing.OwnerId, new CreateUnavailabilityDto
            {
                ListingId = unavailability.ListingId,
                StartDate = unavailability.StartDate,
                EndDate = unavailability.EndDate
            });
        }
    }

    protected override async Task BuildDocumentsAsync()
    {
        var uc = new CreateDocumentUseCase(_repositoryFactory);
        foreach (var document in GetDocuments())
        {
            await uc.ExecuteAsync(document.UserId, null, new CreateDocumentDto
            {
                Type = document.Type,
                Url = document.Url,
                Status = document.Status,
                RejectionReason = document.RejectionReason,
                UploadedAt = document.UploadedAt
            });
        }
    }
}
