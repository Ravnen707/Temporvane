using Microsoft.AspNetCore.Mvc;
using Temporvane.Models;
using Temporvane.Services;

namespace Temporvane.Controllers;

[Route("countdowns")]
public class CountdownController : Controller
{
    private readonly CountdownService _service;

    /// <summary>
    /// Receives the service used to load and change countdowns.
    /// </summary>
    /// <param name="service">The countdown application service.</param>
    public CountdownController(CountdownService service)
    {
        _service = service;
    }

    /// <summary>
    /// Displays stored countdowns and opens the create or edit form.
    /// </summary>
    /// <param name="id">The countdown to edit, when selected.</param>
    /// <returns>The dashboard, or a not-found response for a missing countdown.</returns>
    [HttpGet("")]
    [HttpGet("/")]
    public async Task<IActionResult> Index(int? id)
    {
        var form = id.HasValue
            ? await _service.GetEditorAsync(id.Value)
            : new CountdownForm { Units = ["days", "hours", "minutes", "seconds"] };

        if (form is null)
        {
            return NotFound();
        }

        return View("~/Views/Home/Index.cshtml", await _service.GetDashboardAsync(form));
    }

    /// <summary>
    /// Validates and saves the submitted countdown form.
    /// </summary>
    /// <param name="form">The submitted editor values.</param>
    /// <returns>The dashboard redirect, validation errors, or a not-found response.</returns>
    [HttpPost("save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CountdownForm form)
    {
        foreach (var (field, error) in _service.Validate(form))
        {
            if (ModelState.GetFieldValidationState(field)
                != Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Invalid)
            {
                ModelState.AddModelError(field, error);
            }
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return View("~/Views/Home/Index.cshtml", await _service.GetDashboardAsync(form));
        }

        if (!await _service.SaveAsync(form))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deletes the countdown selected in the dashboard.
    /// </summary>
    /// <param name="id">The countdown ID.</param>
    /// <returns>The dashboard redirect or a not-found response.</returns>
    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        return await _service.DeleteAsync(id) ? RedirectToAction(nameof(Index)) : NotFound();
    }
}