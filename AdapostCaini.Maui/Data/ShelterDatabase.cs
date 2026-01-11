using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Data;

public class ShelterDatabase
{
    private readonly IRestService _rest;

    public ShelterDatabase(IRestService restService)
    {
        _rest = restService;
    }

    public Task<List<Dog>> GetDogsAsync() => _rest.GetDogsAsync();
    public Task SaveDogAsync(Dog dog, bool isNew) => _rest.SaveDogAsync(dog, isNew);
    public Task DeleteDogAsync(int id) => _rest.DeleteDogAsync(id);
    public Task<Dog?> GetDogAsync(int id) => _rest.GetDogAsync(id);

    public Task<List<Breed>> GetBreedsAsync() => _rest.GetBreedsAsync();
    public Task SaveBreedAsync(Breed breed, bool isNew) => _rest.SaveBreedAsync(breed, isNew);
    public Task DeleteBreedAsync(int id) => _rest.DeleteBreedAsync(id);

    public Task<List<Cage>> GetCagesAsync() => _rest.GetCagesAsync();
    public Task SaveCageAsync(Cage cage, bool isNew) => _rest.SaveCageAsync(cage, isNew);
    public Task DeleteCageAsync(int id) => _rest.DeleteCageAsync(id);

    public Task<List<Adopter>> GetAdoptersAsync() => _rest.GetAdoptersAsync();
    public Task SaveAdopterAsync(Adopter adopter, bool isNew) => _rest.SaveAdopterAsync(adopter, isNew);
    public Task DeleteAdopterAsync(int id) => _rest.DeleteAdopterAsync(id);

    public Task<List<Adoption>> GetAdoptionsAsync() => _rest.GetAdoptionsAsync();
    public Task SaveAdoptionAsync(Adoption adoption, bool isNew) => _rest.SaveAdoptionAsync(adoption, isNew);
    public Task DeleteAdoptionAsync(int id) => _rest.DeleteAdoptionAsync(id);
}
