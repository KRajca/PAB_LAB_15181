using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Net.Http.Json;

[Authorize(Roles = "Admin")]
public class EditStudentModel : PageModel
{
    private readonly IHttpClientFactory _httpFactory;

    public EditStudentModel(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    [BindProperty]
    public StudentDto Student { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var token = Request.Cookies["access_token"];
        var http = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var data = await http.GetFromJsonAsync<StudentDto>($"api/student/{id}");
            if (data is null)
                return RedirectToPage("/StudentsPanel");

            Student = data;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Błąd ładowania studenta: {ex.Message}";
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var token = Request.Cookies["access_token"];
        var http = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var response = await http.PutAsJsonAsync($"api/student/{Student.Id}", Student);
            if (response.IsSuccessStatusCode)
                return RedirectToPage("/StudentsPanel");

            ErrorMessage = $"Błąd zapisu: {response.StatusCode} | {await response.Content.ReadAsStringAsync()}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Błąd połączenia z API: {ex.Message}";
        }

        return Page();
    }
}