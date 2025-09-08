using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Net.Http.Json;

[Authorize]
public class CoursesModel : PageModel
{
    private readonly IHttpClientFactory _httpFactory;

    public CoursesModel(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    public List<CourseDto> Courses { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var token = Request.Cookies["access_token"];
        var http = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
        {
            http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        try
        {
            var data = await http.GetFromJsonAsync<List<CourseDto>>("api/course");
            if (data is not null)
                Courses = data;
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = $"Błąd połączenia z API: {ex.Message}";
            ModelState.AddModelError("", ErrorMessage);
        }

        return Page();
    }
}
