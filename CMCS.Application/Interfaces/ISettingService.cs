namespace CMCS.Application.Interfaces;

public interface ISettingService
{
    Task<int> GetCutoffDayAsync();
    Task SetCutoffDayAsync(int day);
    Task<bool> IsSubmissionWindowOpenAsync();
}
