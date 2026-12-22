namespace Simplic.OxS.Organization.InternalClient.Model;

/// <summary>
/// Represents a bank.
/// </summary>
public class BankModel
{
    /// <summary>
    /// Gets or sets the id.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the BIC.
    /// </summary>
    public string Bic { get; set; }

    /// <summary>
    /// Gets or sets the bank code.
    /// </summary>
    public string BankCode { get; set; }
}
