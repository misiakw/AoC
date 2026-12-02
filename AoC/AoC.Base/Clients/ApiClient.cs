using System;
using System.IO;
using System.Net;
using System.Net.Http;
using AoC.Base.Dto;

namespace AoC.Base.Clients;

public class ApiClient(ApiConfig config)
{
    private static readonly HttpClient Client = new();
    
    public string LoadInputForDay(int dayNum)
    {
        if(string.IsNullOrWhiteSpace(config.SessionKey))
            GetSessionKey();
        
        do
        {
            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://adventofcode.com/{config.Year}/day/{dayNum}/input");
            request.Headers.TryAddWithoutValidation("Cookie", $"session={config.SessionKey}");
            using var response = Client.Send(request);
            if (response.StatusCode == HttpStatusCode.OK)
                return response.Content.ReadAsStringAsync().Result;
            
            Console.WriteLine($"Error obtaining input: {response.StatusCode}\n{response.Content.ReadAsStringAsync().Result}");
            GetSessionKey();
        } while (true);
    }

    private void GetSessionKey()
    {
        do
        {
            Console.WriteLine("Session key is not set. Please enter your session key (from the AoC website):");
            config.SessionKey = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(config.SessionKey));
        config.Save();
    }
}