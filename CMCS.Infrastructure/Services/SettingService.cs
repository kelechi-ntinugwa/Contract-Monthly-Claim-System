using CMCS.Application.Interfaces;
using CMCS.Domain.Entities;
using CMCS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CMCS.Infrastructure.Services;

public class SettingService : ISettingService
{
    private readonly AppDbContext _db;

    public SettingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<int> GetCutoffDayAsync()
    {
        var setting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Key == "ClaimCutoffDay");
        if (setting != null && int.TryParse(setting.Value, out int day))
        {
            return day;
        }
        return 25; // Default fallback to 25th
    }

    public async Task SetCutoffDayAsync(int day)
    {
        if (day < 1) day = 1;
        if (day > 31) day = 31;

        var setting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Key == "ClaimCutoffDay");
        if (setting == null)
        {
            setting = new SystemSetting
            {
                Key = "ClaimCutoffDay",
                Value = day.ToString(),
                Description = "Monthly claim submission cutoff day (1-31)",
                LastUpdated = DateTime.UtcNow
            };
            _db.SystemSettings.Add(setting);
        }
        else
        {
            setting.Value = day.ToString();
            setting.LastUpdated = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
    }

    public async Task<bool> IsSubmissionWindowOpenAsync()
    {
        int cutoffDay = await GetCutoffDayAsync();
        return DateTime.UtcNow.Day <= cutoffDay;
    }
}
