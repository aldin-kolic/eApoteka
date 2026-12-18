namespace Market.Application.Modules.Settings.Pharmacy.Commands.Update;

/// <summary>
/// Changes the pharmacy's details. There is only one pharmacy, so the command has no Id.
/// </summary>
public sealed class UpdatePharmacyCommand : IRequest<Unit>
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? WorkingHours { get; set; }
}
