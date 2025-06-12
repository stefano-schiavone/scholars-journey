public interface IAccoladeService
{
    Task<AccoladeDTO?> CreateAccoladeAsync(AccoladeDTO newAccolade);
    Task<AccoladeDTO?> GetAccoladeAsync(int accoladeID);
    Task<List<AccoladeDTO>> GetAccoladesFromUserAsync(int userID);
}
