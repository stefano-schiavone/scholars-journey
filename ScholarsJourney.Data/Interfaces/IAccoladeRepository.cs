public interface IAccoladeRepository
{
    Task<int> CreateAccoladeAsync(Accolade newAccolade);
    Task<Accolade?> GetAccoladeAsync(int accoladeID);
    Task<List<Accolade>> GetAllAccoladesForUserAsync(int userID);
}
