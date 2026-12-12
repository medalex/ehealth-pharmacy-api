namespace EHealth.Pharmacy.Models;

// A member of the pharmacy's staff, who signs in to the pharmacy's own application (see PharmacyStaffCredential).
public class PharmacyStaff
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Role { get; set; } = default!;   // e.g. "Pharmacist"
}
