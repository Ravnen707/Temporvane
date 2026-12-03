using Temporvane.Models;
using Temporvane.Repositories;

namespace Temporvane.Services;

public class CountdownService
{
    private static readonly IReadOnlyList<string> AvailableUnits =
        Array.AsReadOnly(new[]
        {
            "years", "months", "weeks", "days", "hours", "minutes", "seconds"
        });
    
    private readonly CountdownRepository _repository;

    /// <summary>
    /// Receives the repository used to read and save countdowns.
    /// </summary>
    /// <param name="repository">The countdown data store.</param>
    public CountdownService(CountdownRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Loads the countdown list with the current values for the editor.
    /// </summary>
    /// <param name="form">The editor values to display.</param>
    /// <returns>The data needed for the countdown page.</returns>
    public async Task<CountdownDashboard> GetDashboardAsync(CountdownForm form)
    {
        return new CountdownDashboard(await _repository.GetAllAsync(), form, AvailableUnits);
    }

    /// <summary>
    /// Loads the editable values of an existing countdown.
    /// </summary>
    /// <param name="id">The countdown ID.</param>
    /// <returns>The editor values, or null if the countdown is missing.</returns>
    public async Task<CountdownForm?> GetEditorAsync(int id)
    {
        var countdown = await _repository.GetByIdAsync(id);
        if (countdown is null)
        {
            return null;
        }

        return new CountdownForm
        {
            Id = countdown.Id,
            Title = countdown.Title,
            Description = countdown.Description,
            TargetDate = countdown.TargetDate,
            Units = countdown.Units
        };
    }

    /// <summary>
    /// Validates the title, target time, and display unit selection.
    /// </summary>
    /// <param name="form">The submitted editor values.</param>
    /// <returns>Validation errors keyed by field name.</returns>
    public Dictionary<string, string> Validate(CountdownForm form)
    {
        var errors = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(form.Title))
        {
            errors[nameof(form.Title)] = "Enter a title.";
        }

        if (form.TargetDate is not DateTime targetDate)
        {
            errors[nameof(form.TargetDate)] = "Enter a target date and time.";
        }
        else if (TimeZoneInfo.Local.IsInvalidTime(DateTime.SpecifyKind(targetDate, DateTimeKind.Unspecified)))
        {
            errors[nameof(form.TargetDate)] = "Choose a local time outside the daylight saving gap.";
        }

        if (form.Units.Length == 0 || form.Units.Any(unit => !AvailableUnits.Contains(unit)))
        {
            errors[nameof(form.Units)] = "Choose at least one valid display unit.";
        }

        return errors;
    }

    /// <summary>
    /// Saves validated editor values with display units in largest-to-smallest order.
    /// </summary>
    /// <param name="form">The validated countdown editor values.</param>
    /// <returns>Whether the countdown was saved.</returns>
    public async Task<bool> SaveAsync(CountdownForm form)
    {
        var countdown = new Countdown(form.Id, form.Title!.Trim(),
            string.IsNullOrWhiteSpace(form.Description) ? null :
                form.Description.Trim(), form.TargetDate!.Value)
        {
            Units = AvailableUnits.Where(form.Units.Contains).ToArray()
        };

        return form.Id == 0 ? await _repository.CreateAsync(countdown) : await _repository.UpdateAsync(countdown);
    }

    /// <summary>
    /// Removes an existing countdown and its display preferences.
    /// </summary>
    /// <param name="id">The countdown ID.</param>
    /// <returns>Whether the countdown existed and was removed.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}
