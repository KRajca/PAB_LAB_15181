using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Net.Http.Json;

[Authorize(Roles = "Admin")]
public class EditCourseModel : PageModel
{
    private readonly IHttpClientFactory _httpFactory;

    public EditCourseModel(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    [BindProperty]
    public CourseDto Course { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var token = Request.Cookies["access_token"];
        var http = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var data = await http.GetFromJsonAsync<CourseDto>($"api/course/{id}");
            if (data is null)
                return RedirectToPage("/Courses");

            Course = data;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"B³¹d ³adowania kursu: {ex.Message}";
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
            var response = await http.PutAsJsonAsync($"api/course/{Course.Id}", Course);
            if (response.IsSuccessStatusCode)
                return RedirectToPage("/Courses");

            ErrorMessage = $"B³¹d zapisu: {response.StatusCode} | {await response.Content.ReadAsStringAsync()}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"B³¹d po³¹czenia z API: {ex.Message}";
        }

        return Page();
    }
}