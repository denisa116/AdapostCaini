using AdapostCaini.Maui.Models;

namespace AdapostCaini.Maui.Data;

public interface IRestService
{
    // Dogs
    Task<List<Dog>> GetDogsAsync();
    Task<Dog?> GetDogAsync(int id);
    Task SaveDogAsync(Dog dog, bool isNew);
    Task DeleteDogAsync(int id);

    // Breeds
    Task<List<Breed>> GetBreedsAsync();
    Task<Breed?> GetBreedAsync(int id);
    Task SaveBreedAsync(Breed breed, bool isNew);
    Task DeleteBreedAsync(int id);

    // Cages
    Task<List<Cage>> GetCagesAsync();
    Task<Cage?> GetCageAsync(int id);
    Task SaveCageAsync(Cage cage, bool isNew);
    Task DeleteCageAsync(int id);

    // Adopters
    Task<List<Adopter>> GetAdoptersAsync();
    Task<Adopter?> GetAdopterAsync(int id);
    Task SaveAdopterAsync(Adopter adopter, bool isNew);
    Task DeleteAdopterAsync(int id);

    // Adoptions
    Task<List<Adoption>> GetAdoptionsAsync();
    Task<Adoption?> GetAdoptionAsync(int id);
    Task SaveAdoptionAsync(Adoption adoption, bool isNew);
    Task DeleteAdoptionAsync(int id);
}
