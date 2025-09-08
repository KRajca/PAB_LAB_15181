using GraphQL;
using GraphQL.Client.Abstractions;
using GraphQL.Client.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using Application.DTOs;

public class StudentsGraphQLModel : PageModel
{
    public class StudentVm
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public List<CourseDto>? Courses { get; set; } // Poprawiony typ!
    }

    public List<StudentVm> Students { get; set; } = new();
    public string? ErrorMessage { get; set; }

    private readonly IGraphQLClient _client;

    public StudentsGraphQLModel(IGraphQLClient client)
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

        var request = new GraphQLRequest
        {
            Query = @"
            query {
                students {
                    fullName
                    birthDate
                    courses {
                        id
                        title
                        description
                        enrollmentCount
                    }
                }
            }"
        };

        var response = await _client.SendQueryAsync<ResponseWrapper>(request);

        if (response.Errors is not null && response.Errors.Length > 0)
        {
            ErrorMessage = string.Join("; ", response.Errors.Select(e => e.Message));
            return;
        }

        Students = response.Data?.Students.Select(s => new StudentVm
        {
            FullName = s.FullName ?? string.Empty,
            BirthDate = s.BirthDate,
            Courses = s.Courses
        }).ToList() ?? new();
    }

    public class ResponseWrapper
    {
        public List<StudentGql> Students { get; set; } = new();
    }

    public class StudentGql
    {
        public string? FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public List<CourseDto>? Courses { get; set; }
    }
}
