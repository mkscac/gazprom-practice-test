using CounterpartyService;
using SoapCore;

var builder =  WebApplication.CreateBuilder(args);

builder.Services.AddSoapCore();

builder.Services.AddServices();

var app = builder.Build();
app.UseRouting();

app.UseEndpoints(endpoints =>
{
    _ = endpoints.UseSoapEndpoint<CounterpartyPortType>(opt =>
    {
        opt.Path = "/CounterpartyService.asmx";
        opt.SoapSerializer = SoapSerializer.XmlSerializer;
    });
});

app.Run();

