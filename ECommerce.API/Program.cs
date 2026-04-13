using ECommece.Core;
using ECommerce.API.Mappers;
using ECommerce.API.Middlewares;
using ECommerce.Infrastructure;
using System.Text.Json.Serialization;

var builder= WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure();
builder.Services.AddCore();
builder.Services.AddControllers().AddJsonOptions(options=>options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<ApplicationUserMappingProfile>();
    cfg.AddProfile<RegisterRequestMappingProfile>();
});
var app = builder.Build();
app.UseExceptionHandlingMiddleware();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();