using Servis360.DataAccess.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDataAccess(builder.Configuration);

var app = builder.Build();


app.Run();


