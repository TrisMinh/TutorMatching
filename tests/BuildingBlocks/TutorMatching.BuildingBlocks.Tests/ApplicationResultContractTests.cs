using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TutorMatching.BuildingBlocks.Application;
using TutorMatching.BuildingBlocks.Hosting;

namespace TutorMatching.BuildingBlocks.Tests;

public sealed class ApplicationResultContractTests
{
    [Fact]
    public void CreatedRetainsStatusLocationAndPayload()
    {
        var payload = new { id = Guid.NewGuid() };
        var result = ApplicationResult.Created("/api/v1/bookings/123", payload).ToHttpResult();
        Assert.Equal(201, Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode);
        Assert.Equal("/api/v1/bookings/123", Assert.IsAssignableFrom<Microsoft.AspNetCore.Http.HttpResults.Created<object>>(result).Location);
        Assert.Same(payload, Assert.IsAssignableFrom<IValueHttpResult>(result).Value);
    }

    [Fact]
    public void ProfileRequiredRetainsUnprocessableStatus()
    {
        var result = ApplicationResult.Json(new { code = "student_profile_required" }, statusCode: 422).ToHttpResult();
        Assert.Equal(422, Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode);
    }

    [Fact]
    public void ProblemRetainsProblemDetailsContract()
    {
        var result = ApplicationResult.Problem(title: "Hold expired", type: "urn:invalid-hold", statusCode: 409).ToHttpResult();
        Assert.Equal(409, Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode);
        var problem = Assert.IsType<ProblemDetails>(Assert.IsAssignableFrom<IValueHttpResult>(result).Value);
        Assert.Equal("urn:invalid-hold", problem.Type);
        Assert.Equal("Hold expired", problem.Title);
    }
}
