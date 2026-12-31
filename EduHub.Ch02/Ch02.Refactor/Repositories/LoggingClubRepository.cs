using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

// Decorator: thêm ghi log mà không sửa repository được bọc.
public class LoggingClubRepository(IClubRepository inner, IAppLogger logger) : IClubRepository
{
    public void Add(Club club)
    {
        inner.Add(club);
        logger.Log($"Club created: {club.Name}");
    }

    public Club? GetById(Guid id)
    {
        logger.Log($"Club requested: {id}");
        return inner.GetById(id);
    }

    public IReadOnlyList<Club> GetAll()
    {
        logger.Log("All clubs requested");
        return inner.GetAll();
    }
}
