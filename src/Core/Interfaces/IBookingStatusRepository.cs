using Core.Models;

namespace Core.Interfaces;

public interface IBookingStatusRepository
{
    public IEnumerable<SuiteType> GetAllBookingStatuses();
}