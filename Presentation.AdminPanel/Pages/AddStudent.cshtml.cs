using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Net.Http.Json;

[Authorize(Roles = "Admin")]
public class AddStudentModel : PageModel
{
    private readonly IHttpClientFactory _httpFactory;

    public AddStudentModel(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    [BindProperty]
    public StudentCreateDto Student { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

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
            var response = await http.PostAsJsonAsync("api/student", Student);
            if (response.IsSuccessStatusCode)
                return RedirectToPage("/StudentsPanel");

            ErrorMessage = $"Błąd dodawania: {response.StatusCode} | {await response.Content.ReadAsStringAsync()}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Błąd połączenia z API: {ex.Message}";
        }

        return Page();
    }
}
