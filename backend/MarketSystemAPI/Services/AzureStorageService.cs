using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace MarketSystemAPI.Services;

public class AzureStorageService
{
    private readonly BlobContainerClient _containerClient;

    public AzureStorageService(IConfiguration configuration)
    {
        var connectionString = configuration["AzureStorage:ConnectionString"];
        var containerName = configuration["AzureStorage:ContainerName"];

        _containerClient = new BlobContainerClient(connectionString, containerName);
    }

    public async Task<string?> SubirImagenAsync(IFormFile archivo)
    {
        try
        {
            // Validar tipo de archivo
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(archivo.FileName).ToLower();
            if (!extensionesPermitidas.Contains(extension))
                return null;

            // Validar tamaño (5MB máximo)
            if (archivo.Length > 5_000_000)
                return null;

            // Nombre único para evitar colisiones
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";

            var blobClient = _containerClient.GetBlobClient(nombreArchivo);

            await blobClient.UploadAsync(archivo.OpenReadStream(), new BlobHttpHeaders
            {
                ContentType = archivo.ContentType
            });

            // Retorna la URL pública
            return blobClient.Uri.ToString();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error subiendo imagen: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> EliminarImagenAsync(string imageUrl)
    {
        try
        {
            var uri = new Uri(imageUrl);
            var nombreArchivo = Path.GetFileName(uri.LocalPath);
            var blobClient = _containerClient.GetBlobClient(nombreArchivo);
            await blobClient.DeleteIfExistsAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}