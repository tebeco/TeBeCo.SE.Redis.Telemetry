using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddCompanyOpenTelemetry();

builder.Services.AddControllers();

builder.Services.Configure<ScalarOptions>(options => options.DisableAgent());
builder.Services.AddOpenApi();

builder.AddCompanyRedisDistributedCache();


/************************************************************************************************************************************************
*************************************************************************************************************************************************/
var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi().AllowAnonymous();
app.MapControllers();
app.MapScalarApiReference().AllowAnonymous();

app.Run();
