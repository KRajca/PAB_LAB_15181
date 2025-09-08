using System.Net.Http.Json;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class StudentsModel : PageModel
{
    private readonly IHttpClientFactory _httpFactory;

    public StudentsModel(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    public List<StudentDto> Students { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var token = Request.Cookies["access_token"];
        var client = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        try
        {
            var response = await client.GetAsync("api/student");
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                ErrorMessage = $"Błąd API: {response.StatusCode} — {content}";
                ModelState.AddModelError(string.Empty, ErrorMessage);
                return Page();
            }

            var data = await response.Content.ReadFromJsonAsync<List<StudentDto>>();
            if (data is not null)
                Students = data.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToList();
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = $"Błąd połączenia z API: {ex.Message}";
            ModelState.AddModelError(string.Empty, ErrorMessage);
        }

        return Page();
    }
}
