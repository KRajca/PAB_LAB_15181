using GraphQL;
using GraphQL.Client.Abstractions;
using GraphQL.Client.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Application.DTOs;
using System.Net.Http.Headers;

public class EnrollmentsGraphQLModel : PageModel
{
    private readonly IGraphQLClient _client;

    public List<EnrollmentDto> Enrollments { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public EnrollmentsGraphQLModel(IGraphQLClient client)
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
              enrollments {
                id
                enrolledAt
                course {
                  id
                  title
                }
                student {
                  firstName
                  lastName
                }
              }
            }"
        };

        var response = await _client.SendQueryAsync<Wrapper>(query);

        if (response.Errors is not null && response.Errors.Length > 0)
        {
            ErrorMessage = string.Join(" ; ", response.Errors.Select(e => e.Message));
            return;
        }

        Enrollments = response.Data?.Enrollments.Select(e => new EnrollmentDto
        {
            Id = e.Id,
            EnrolledAt = e.EnrolledAt,
            CourseTitle = e.Course?.Title ?? "(brak)",
            StudentName = e.Student is not null ? $"{e.Student.FirstName} {e.Student.LastName}" : "(brak)"
        }).ToList() ?? new();
    }

    public class Wrapper
    {
        public List<EnrollmentGql> Enrollments { get; set; } = new();
    }

    public class EnrollmentGql
    {
        public Guid Id { get; set; }
        public DateTime EnrolledAt { get; set; }
        public CourseGql? Course { get; set; }
        public StudentGql? Student { get; set; }
    }

    public class CourseGql
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
    }

    public class StudentGql
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}
