
namespace Simplic.OxS.Organization.InternalClient.Model
{
    public class OrganizationSiteInternalModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public AddressInternalModel Address { get; set; } = new AddressInternalModel();

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string SepaCreditorIdentificationNumber { get; set; }

        /// <summary>
        /// Gets or sets the bank accounts.
        /// </summary>
        public IList<BankAccountModel> BankAccounts { get; set; } = new List<BankAccountModel>();

        /// <summary>
        /// Gets or sets the id of the time zone of the organization site, as used by
        /// <see cref="System.TimeZoneInfo.FindSystemTimeZoneById(string)"/>. Defaults to the IANA
        /// id "Europe/Berlin" so it also resolves on Linux based microservices.
        /// </summary>
        public string? TimeZoneId { get; set; } = "Europe/Berlin";
    }
}
