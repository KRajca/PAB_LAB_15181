using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Net.Http.Json;

[Authorize(Roles = "Admin")]
public class AddEnrollmentModel : PageModel
{
    private readonly IHttpClientFactory _httpFactory;

    public AddEnrollmentModel(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    [BindProperty]
    public EnrollmentCreateDto Enrollment { get; set; } = new();

    public List<StudentDto> Students { get; set; } = new();
    public List<CourseDto> Courses { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var token = Request.Cookies["access_token"];
        var http = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            Students = await http.GetFromJsonAsync<List<StudentDto>>("api/student") ?? new();
            Courses = await http.GetFromJsonAsync<List<CourseDto>>("api/course") ?? new();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"B³¹d ³adowania danych: {ex.Message}";
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var token = Request.Cookies["access_token"];
        var http = _httpFactory.CreateClient("Api");

        if (!string.IsNullOrWhiteSpace(token))
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            var response = await http.PostAsJsonAsync("api/enrollment", Enrollment);
            if (response.IsSuccessStatusCode)
                return RedirectToPage("/Enrollments");

            ErrorMessage = $"B³¹d zapisu: {response.StatusCode} | {await response.Content.ReadAsStringAsync()}";
            await OnGetAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"B³¹d po³¹czenia z API: {ex.Message}";
            await OnGetAsync();
        }

        return Page();
    }
}