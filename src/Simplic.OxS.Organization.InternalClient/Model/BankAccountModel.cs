namespace Simplic.OxS.Organization.InternalClient.Model;

/// <summary>
/// Represents a bank account.
/// </summary>
public class BankAccountModel
{
    /// <summary>
    /// Gets or sets the bank account name.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the IBAN.
    /// </summary>
    public string IBAN { get; set; }

    /// <summary>
    /// Gets or sets the BIC.
    /// </summary>
    public string BIC { get; set; }

    /// <summary>
    /// Gets or sets the bank data.
    /// </summary>
    public BankModel Bank { get; set; }

    /// <summary>
    /// Gets or sets whether this is the default account.
    /// </summary>
    public bool IsDefault { get; set; }
}
