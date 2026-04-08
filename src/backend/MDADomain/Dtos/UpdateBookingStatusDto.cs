using MDADomain.Entities;

namespace MDADomain.Dtos;

public class UpdateBookingStatusDto
{
    public required BookingStatus Status { get; init; }
}
