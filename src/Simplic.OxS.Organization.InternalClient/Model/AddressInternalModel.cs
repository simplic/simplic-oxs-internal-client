namespace Simplic.OxS.Organization.InternalClient.Model
{
    public class AddressInternalModel
    {
        public string Additional01 { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string CountryIso { get; set; }
        public string VatId { get; set; }
        public FederalStateInternalModel FederalState { get; set; }
    }
}