namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;

public class MilestoneService : IMilestoneService, ISubjectMilestoneService
{
    private readonly IMilestoneRepository _milestoneRepository;

    public MilestoneService(IMilestoneRepository milestoneRepository)
    {
        this._milestoneRepository = milestoneRepository;
    }

    public async Task<MilestoneServiceResponse> CreateMilestoneAsync(string name, int time)
    {
        try
        {
            if (name.Length > 200 || name.Length < 3)
            {
                return new MilestoneServiceResponse
                {
                    Success = false,
                    Message = "Name must be between 3 and 200 cahracters",
                };
            }

            // BUG: The ImagePath is an empty string
            Milestone newMilestone = new Milestone
            {
                Name = name,
                Time = time,
                ImagePath = String.Empty,
                AccoladeImagePath = String.Empty,
            };

            int milestoneID = await _milestoneRepository.CreateMilestoneAsync(newMilestone);

            return new MilestoneServiceResponse { Success = true, MilestoneID = milestoneID };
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

    public async Task<Milestone?> GetMilestoneObjectAsync(int milestoneID)
    {
        try
        {
            Milestone? milestone = await _milestoneRepository.GetMilestoneAsync(milestoneID);
            if (milestone == null)
            {
                return null;
            }

            return milestone;
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<MilestoneDTO?> GetMilestoneAsync(int milestoneID)
    {
        try
        {
            Milestone? milestone = await _milestoneRepository.GetMilestoneAsync(milestoneID);
            if (milestone == null)
            {
                return null;
            }

            return new MilestoneDTO
            {
                MilestoneID = milestone.MilestoneID,
                Name = milestone.Name,
                Time = milestone.Time,
                ImagePath = milestone.ImagePath,
            };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<MilestoneServiceResponse> GetMilestoneImagePathAsync(int milestoneID)
    {
        try
        {
            Milestone? milestone = await _milestoneRepository.GetMilestoneAsync(milestoneID);
            if (milestone == null)
            {
                return new MilestoneServiceResponse
                {
                    Success = false,
                    Message = "Milestone doesn't exist",
                };
            }

            return new MilestoneServiceResponse { Success = true, ImagePath = milestone.ImagePath };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<int> GetMilestoneTimeAsync(int milestoneID)
    {
        try
        {
            Milestone? milestone = await _milestoneRepository.GetMilestoneAsync(milestoneID);

            return milestone!.Time;
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<MilestoneServiceResponse> DeleteMilestoneAsync(int milestoneID)
    {
        try
        {
            await _milestoneRepository.DeleteMilestoneAsync(milestoneID);

            return new MilestoneServiceResponse { Success = true };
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

    public async Task<List<MilestoneDTO>> GetAllMilestonesAsync()
    {
        try
        {
            List<Milestone> milestones = await _milestoneRepository.GetAllMilestonesAsync();
            List<MilestoneDTO> allMilestones = milestones
                .Select(m => new MilestoneDTO
                {
                    MilestoneID = m.MilestoneID,
                    ImagePath = m.ImagePath,
                    Name = m.Name,
                    Time = m.Time,
                })
                .ToList();

            return allMilestones;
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
