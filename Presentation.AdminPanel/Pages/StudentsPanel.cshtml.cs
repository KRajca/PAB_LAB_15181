using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Net.Http.Json;

[Authorize(Roles = "Admin")]
public class StudentsPanelModel : PageModel
{
    private readonly IHttpClientFactory _httpFactory;

    public StudentsPanelModel(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    public List<StudentDto> Students { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = Request.Cookies["access_token"];
        var client = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var data = await client.GetFromJsonAsync<List<StudentDto>>("api/student");
            if (data is not null)
                Students = data.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToList();
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError("", $"Błąd połączenia z API: {ex.Message}");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var token = Request.Cookies["access_token"];
        var client = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.DeleteAsync($"api/student/{id}");

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", $"Nie udało się usunąć studenta: {response.StatusCode}");
        }

        return RedirectToPage();
    }
}
