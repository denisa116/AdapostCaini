using System.Net.Http.Headers;
using System.Text;
using AdapostCaini.Maui.Models;
using Newtonsoft.Json;

namespace AdapostCaini.Maui.Data;

public class RestService : IRestService
{
    private readonly HttpClient _client;

    private readonly string DogsUrl = $"{ApiConfig.BaseUrl}/api/dogs";
    private readonly string BreedsUrl = $"{ApiConfig.BaseUrl}/api/breeds";
    private readonly string CagesUrl = $"{ApiConfig.BaseUrl}/api/cages";
    private readonly string AdoptersUrl = $"{ApiConfig.BaseUrl}/api/adopters";
    private readonly string AdoptionsUrl = $"{ApiConfig.BaseUrl}/api/adoptions";

    public RestService()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
        };

        _client = new HttpClient(handler);
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    // ===================== Helpers =====================
    private async Task<List<T>> GetListAsync<T>(string url)
    {
        var response = await _client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"GET {url} -> {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<T>>(content) ?? new List<T>();
    }

    private async Task<T?> GetOneAsync<T>(string url)
    {
        var response = await _client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return default;

            var body = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"GET {url} -> {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<T>(content);
    }

    private async Task<HttpResponseMessage> PostAsync<T>(string url, T item)
    {
        var json = JsonConvert.SerializeObject(item);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        return await _client.PostAsync(url, content);
    }

    private async Task<HttpResponseMessage> PutAsync<T>(string url, T item)
    {
        var json = JsonConvert.SerializeObject(item);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        return await _client.PutAsync(url, content);
    }

    private async Task DeleteAsync(string url)
    {
        var response = await _client.DeleteAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"DELETE {url} -> {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
        }
    }

    private static async Task EnsureSuccess(HttpResponseMessage response, string method, string url)
    {
        if (response.IsSuccessStatusCode) return;

        var body = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException($"{method} {url} -> {(int)response.StatusCode} {response.ReasonPhrase}\n{body}");
    }

    // ===================== Dogs (ID) =====================
    public Task<List<Dog>> GetDogsAsync() => GetListAsync<Dog>(DogsUrl);

    public Task<Dog?> GetDogAsync(int id) => GetOneAsync<Dog>($"{DogsUrl}/{id}");

    public async Task SaveDogAsync(Dog dog, bool isNew)
    {
        if (isNew)
        {
            var resp = await PostAsync(DogsUrl, dog);
            await EnsureSuccess(resp, "POST", DogsUrl);
        }
        else
        {
            var url = $"{DogsUrl}/{dog.ID}";
            var resp = await PutAsync(url, dog);
            await EnsureSuccess(resp, "PUT", url);
        }
    }

    public Task DeleteDogAsync(int id) => DeleteAsync($"{DogsUrl}/{id}");

    // ===================== Breeds =====================
    public Task<List<Breed>> GetBreedsAsync() => GetListAsync<Breed>(BreedsUrl);

    public Task<Breed?> GetBreedAsync(int id) => GetOneAsync<Breed>($"{BreedsUrl}/{id}");

    public async Task SaveBreedAsync(Breed breed, bool isNew)
    {
        if (isNew)
        {
            var resp = await PostAsync(BreedsUrl, breed);
            await EnsureSuccess(resp, "POST", BreedsUrl);
        }
        else
        {
            var idProp = breed.GetType().GetProperty("Id") ?? breed.GetType().GetProperty("ID");
            var id = (int?)idProp?.GetValue(breed) ?? 0;

            var url = $"{BreedsUrl}/{id}";
            var resp = await PutAsync(url, breed);
            await EnsureSuccess(resp, "PUT", url);
        }
    }

    public Task DeleteBreedAsync(int id) => DeleteAsync($"{BreedsUrl}/{id}");

    // ===================== Cages =====================
    public Task<List<Cage>> GetCagesAsync() => GetListAsync<Cage>(CagesUrl);

    public Task<Cage?> GetCageAsync(int id) => GetOneAsync<Cage>($"{CagesUrl}/{id}");

    public async Task SaveCageAsync(Cage cage, bool isNew)
    {
        if (isNew)
        {
            var resp = await PostAsync(CagesUrl, cage);
            await EnsureSuccess(resp, "POST", CagesUrl);
        }
        else
        {
            var idProp = cage.GetType().GetProperty("Id") ?? cage.GetType().GetProperty("ID");
            var id = (int?)idProp?.GetValue(cage) ?? 0;

            var url = $"{CagesUrl}/{id}";
            var resp = await PutAsync(url, cage);
            await EnsureSuccess(resp, "PUT", url);
        }
    }

    public Task DeleteCageAsync(int id) => DeleteAsync($"{CagesUrl}/{id}");

    // ===================== Adopters =====================
    public Task<List<Adopter>> GetAdoptersAsync() => GetListAsync<Adopter>(AdoptersUrl);

    public Task<Adopter?> GetAdopterAsync(int id) => GetOneAsync<Adopter>($"{AdoptersUrl}/{id}");

    public async Task SaveAdopterAsync(Adopter adopter, bool isNew)
    {
        if (isNew)
        {
            var resp = await PostAsync(AdoptersUrl, adopter);
            await EnsureSuccess(resp, "POST", AdoptersUrl);
        }
        else
        {
            var idProp = adopter.GetType().GetProperty("Id") ?? adopter.GetType().GetProperty("ID");
            var id = (int?)idProp?.GetValue(adopter) ?? 0;

            var url = $"{AdoptersUrl}/{id}";
            var resp = await PutAsync(url, adopter);
            await EnsureSuccess(resp, "PUT", url);
        }
    }

    public Task DeleteAdopterAsync(int id) => DeleteAsync($"{AdoptersUrl}/{id}");

    // ===================== Adoptions =====================
    public Task<List<Adoption>> GetAdoptionsAsync() => GetListAsync<Adoption>(AdoptionsUrl);

    public Task<Adoption?> GetAdoptionAsync(int id) => GetOneAsync<Adoption>($"{AdoptionsUrl}/{id}");

    public async Task SaveAdoptionAsync(Adoption adoption, bool isNew)
    {
        if (isNew)
        {
            var resp = await PostAsync(AdoptionsUrl, adoption);
            await EnsureSuccess(resp, "POST", AdoptionsUrl);
        }
        else
        {
            var url = $"{AdoptionsUrl}/{adoption.ID}";
            var resp = await PutAsync(url, adoption);
            await EnsureSuccess(resp, "PUT", url);
        }
    }

    public Task DeleteAdoptionAsync(int id) => DeleteAsync($"{AdoptionsUrl}/{id}");

}
