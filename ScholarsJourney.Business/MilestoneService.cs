namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;

public class MilestoneService : IMilestoneService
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

            Milestone newMilestone = new Milestone { Name = name, Time = time };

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

            return new MilestoneServiceResponse
            {
                Success = true,
                ImagePath = milestone.ImagePath,
            };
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
            Milestone milestone = await _milestoneRepository.GetMilestoneAsync(milestoneID);

            return milestone.Time;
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
}
