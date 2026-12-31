using SkillBridge.Api;
using SkillBridge.Api.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.AddService<ValidateRequestFilter>();
});


builder.Services.AddRepositories(builder.Configuration);
builder.Services.AddAuthenticationFeature(builder.Configuration);
builder.Services.AddFilters();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
