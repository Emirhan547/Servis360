using Scalar.AspNetCore;
using Servis360.Business.Extensions;
using Servis360.DataAccess.Extensions;
using Servis360.WebAPI.Endpoints;
using Servis360.WebAPI.ExceptionHandling;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddDataProtection();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddBusiness();

var app = builder.Build();

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapOrganizationEndpoints();
app.MapCustomerEndpoints();
app.MapServiceAssignmentEndpoints();
app.MapServiceRequestEndpoints();
app.MapAppointmentEndpoints();
app.MapServiceCommentEndpoints();
app.MapServiceAttachmentEndpoints();
app.MapTechnicianProfileEndpoints();
app.Run();