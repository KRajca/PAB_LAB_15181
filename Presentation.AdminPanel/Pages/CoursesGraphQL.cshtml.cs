using GraphQL;
using GraphQL.Client.Abstractions;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Application.DTOs;
using System.Net.Http.Headers;
using GraphQL.Client.Http;

public class CoursesGraphQLModel : PageModel
{
    private readonly IGraphQLClient _client;

    public List<CourseDto> Courses { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public CoursesGraphQLModel(IGraphQLClient client)
    {
        _client = client;
    }

    public async Task OnGetAsync()
    {
        if (_client is GraphQLHttpClient httpClient)
        {
            httpClient.HttpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", Request.Cookies["access_token"]);
        }

        var query = new GraphQLRequest
        {
            Query = @"
            {
              courses {
                id
                title
                description
                enrollmentCount
              }
            }"
        };

        var response = await _client.SendQueryAsync<DataWrapper<CourseGql>>(query);

        if (response.Errors is not null && response.Errors.Length > 0)
        {
            ErrorMessage = string.Join("; ", response.Errors.Select(e => e.Message));
            return;
        }

        Courses = response.Data?.Courses.Select(c => new CourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            EnrollmentCount = c.EnrollmentCount
        }).ToList() ?? new();
    }

    public class DataWrapper<T>
    {
        public List<T> Courses { get; set; } = new();
    }

    public class CourseGql
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int EnrollmentCount { get; set; } = 0;
    }
}
