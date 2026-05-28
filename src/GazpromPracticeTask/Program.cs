using CounterpartyService;
using CounterpartyService.Options;
using Microsoft.Extensions.Options;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCounterpartyService(builder.Configuration);
builder.Services.AddSoapCore();

var app = builder.Build();
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.UseSoapEndpoint<ICounterpartySoapService>(options =>
    {
        options.Path = app.Services.GetRequiredService<IOptions<SoapEndpointOptions>>().Value.CounterpartyService;
        options.SoapSerializer = SoapSerializer.XmlSerializer;
    });
});

app.Run(app.Services.GetRequiredService<IOptions<ServerOptions>>().Value.BaseUrl);
