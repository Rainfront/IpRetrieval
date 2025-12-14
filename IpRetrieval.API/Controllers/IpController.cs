using Microsoft.AspNetCore.Mvc;

namespace IpRetrieval.API.Controllers;

public class IpApiResponse
{
    public string country_code { get; set; }
    public string country_name { get; set; }
    public string city { get; set; }
    public string postal { get; set; }
    public double latitude { get; set; }
    public double longitude { get; set; }
    public string IPv4 { get; set; }
    public string state { get; set; }
}

public record IpResponse(string Ip);

[ApiController]
[Route("[controller]")]
public class IpController(IHttpClientFactory clientFactory) : ControllerBase
{
    [HttpGet(Name = "GetServerIp")]
    public async Task<IpResponse> GetServerIp()
    {
        var client = clientFactory.CreateClient("IpClient");
        var response = await client.GetFromJsonAsync<IpApiResponse>("json");
        return new IpResponse(response.IPv4);
    }
}