using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Business;

public class AccoladeService : IAccoladeService
{
    private readonly IAccoladeRepository _accoladeRepository;
    private readonly IAccoladeSubjectService _accoladeSubjectService;

    public AccoladeService(
        IAccoladeRepository accoladeRepository,
        IAccoladeSubjectService accoladeSubjectService
    )
    {
        _accoladeRepository = accoladeRepository;
        _accoladeSubjectService = accoladeSubjectService;
    }

    public async Task<AccoladeDTO?> CreateAccoladeAsync(AccoladeDTO newAccolade)
    {
        try
        {
            var subject = await _accoladeSubjectService.GetSubjectObjectAsync(
                newAccolade.SubjectID
            );

            var accolade = new Accolade
            {
                AwardedDate = newAccolade.AwardedDate,
                AccoladeImagePath = newAccolade.AccoladeImagePath,
                SubjectID = newAccolade.SubjectID,
                Subject = subject!,
            };

            int id = await _accoladeRepository.CreateAccoladeAsync(accolade);

            // Return a DTO with even the ID populated by the DB
            return await GetAccoladeAsync(id);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<AccoladeDTO?> GetAccoladeAsync(int accoladeID)
    {
        try
        {
            Accolade? accolade = await _accoladeRepository.GetAccoladeAsync(accoladeID);
            if (accolade == null)
            {
                return null;
            }

            return new AccoladeDTO
            {
                AccoladeID = accolade.AccoladeID,
                AwardedDate = accolade.AwardedDate,
                AccoladeImagePath = accolade.AccoladeImagePath,
                SubjectID = accolade.SubjectID,
            };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<List<AccoladeDTO>> GetAccoladesFromUserAsync(int userID)
    {
        try
        {
            List<Accolade> accolades = await _accoladeRepository.GetAllAccoladesForUserAsync(
                userID
            );
            List<AccoladeDTO> userAccolades = accolades
                .Select(a => new AccoladeDTO
                {
                    AccoladeID = a.AccoladeID,
                    AwardedDate = a.AwardedDate,
                    AccoladeImagePath = a.AccoladeImagePath,
                    SubjectID = a.SubjectID,
                })
                .ToList();

            return userAccolades;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }
}
