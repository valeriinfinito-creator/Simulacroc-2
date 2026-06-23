using System.Security.Claims;
using LogiTrack.Domain.Entities;
using LogiTrack.Domain.Enums;
using LogiTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Minio;
using Minio.DataModel.Args;

namespace LogiTrack.API.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class EvidenceController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMinioClient _minio;
    private readonly IConfiguration _config;

    public EvidenceController(AppDbContext context, IMinioClient minio, IConfiguration config)
    {
        _context = context;
        _minio = minio;
        _config = config;
    }

    [HttpPost("{shipmentId:guid}")]
    [Authorize(Policy = "DriverOnly")]
    public async Task<IActionResult> Upload(Guid shipmentId, IFormFile photo,
        [FromForm] double latitude, [FromForm] double longitude)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var shipment = await _context.Shipments
            .FirstOrDefaultAsync(s => s.Id == shipmentId)
            ?? throw new KeyNotFoundException("Envío no encontrado");

        // Subir foto a MinIO
        const string bucket = "evidences";
        var objectName = $"{shipmentId}/{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";

        var bucketExists = await _minio.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucket));
        if (!bucketExists)
            await _minio.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucket));

        using var stream = photo.OpenReadStream();
        await _minio.PutObjectAsync(new PutObjectArgs()
            .WithBucket(bucket)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(photo.Length)
            .WithContentType(photo.ContentType));

        var photoUrl = $"http://{_config["Minio__Endpoint"]}/{bucket}/{objectName}";

        // Llamar al servicio de IA para validar
        var validationResult = ValidationResult.PendingReview;
        string? receiverName = null;
        string? receiverIdNumber = null;
        string? guideNumber = null;

        try
        {
            using var httpClient = new HttpClient();
            using var formData = new MultipartFormDataContent();
            using var photoStream = photo.OpenReadStream();
            formData.Add(new StreamContent(photoStream), "file", photo.FileName);

            var aiUrl = _config["Services__AiService"] + "/validate-delivery";
            var aiResponse = await httpClient.PostAsync(aiUrl, formData);

            if (aiResponse.IsSuccessStatusCode)
            {
                var aiResult = await aiResponse.Content.ReadFromJsonAsync<AiValidationResult>();
                if (aiResult != null)
                {
                    validationResult = aiResult.Result switch
                    {
                        "Approved" => ValidationResult.Approved,
                        "Rejected" => ValidationResult.Rejected,
                        _ => ValidationResult.PendingReview
                    };
                    receiverName = aiResult.ReceiverName;
                    receiverIdNumber = aiResult.ReceiverIdNumber;
                    guideNumber = aiResult.GuideNumber;
                }
            }
        }
        catch
        {
            validationResult = ValidationResult.PendingReview;
        }

        var evidence = new DeliveryEvidence
        {
            ShipmentId = shipmentId,
            PhotoUrl = photoUrl,
            Latitude = latitude,
            Longitude = longitude,
            CapturedAt = DateTime.UtcNow,
            CapturedByUserId = userId,
            ValidationResult = validationResult,
            ReceiverName = receiverName,
            ReceiverIdNumber = receiverIdNumber,
            GuideNumber = guideNumber
        };

        _context.DeliveryEvidences.Add(evidence);

        // Actualizar estado del envío según validación
        shipment.Status = validationResult switch
        {
            ValidationResult.Approved => Domain.Enums.ShipmentStatus.Delivered,
            ValidationResult.Rejected => Domain.Enums.ShipmentStatus.PendingReview,
            _ => Domain.Enums.ShipmentStatus.PendingReview
        };

        if (shipment.Status == Domain.Enums.ShipmentStatus.Delivered)
            shipment.ActualDeliveryDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(evidence);
    }

    [HttpGet("{shipmentId:guid}")]
    public async Task<IActionResult> GetByShipment(Guid shipmentId)
    {
        var evidence = await _context.DeliveryEvidences
            .Where(e => e.ShipmentId == shipmentId)
            .ToListAsync();
        return Ok(evidence);
    }
}

public class AiValidationResult
{
    public string Result { get; set; } = string.Empty;
    public string? ReceiverName { get; set; }
    public string? ReceiverIdNumber { get; set; }
    public string? GuideNumber { get; set; }
}