using System.ComponentModel.DataAnnotations;

public class RegisterStepThreeDto
{
    [Required]
    public string UserId { get; set; }

    public List<CertificateDto>? Certificates { get; set; }
}

public class CertificateDto
{
    public Guid? LicenseId { get; set; }
    public string? CertificateNumber { get; set; }
}
