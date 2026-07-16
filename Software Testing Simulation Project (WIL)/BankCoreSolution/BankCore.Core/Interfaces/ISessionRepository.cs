using BankCore.Core.Models;

namespace BankCore.Core.Interfaces;

public interface ISessionRepository
{
    void Add(Session session);
    Session? GetByToken(string token);
    void Update(Session session);
    void InvalidateAllForUser(int userId);
}
