using CounterpartyService.Generated;
using Models.Counterparties;

namespace CounterpartyService.Actions;

public static class CounterpartyDtoMapper
{
    public static MdmObjectValue Map(this CounterpartyType counterparty)
    {
        var mdmObjectValue = new MdmObjectValue();
        
        mdmObjectValue.AddStringValue("Наименование", counterparty.name);
        mdmObjectValue.AddStringValue("ИНН", counterparty.inn);
        mdmObjectValue.AddDateValue(
            "Дата регистрации",
            counterparty.registrationDateSpecified ? counterparty.registrationDate : null);

        var licenses = counterparty.licenseInformation?
            .Select(l => l.MapLicense())
            .ToList();
        mdmObjectValue.AddObjectValue("Сведения о лицензиях", licenses);

        return mdmObjectValue;
    }

    private static MdmObjectValue MapLicense(this LicenseType license)
    {
        var mdmObjectValue = new MdmObjectValue();
        
        mdmObjectValue.AddStringValue(
            "Серия",
            license.seriesSpecified ? license.series.ToString() : null);
        mdmObjectValue.AddDateValue(
            "Дата лицензии",
            license.dateLicenseSpecified ? license.dateLicense : null);
        mdmObjectValue.AddStringValue("Наименование", license.name);
        mdmObjectValue.AddDateValue(
            "Дата начала действия",
            license.dateStartSpecified ? license.dateStart : null);
        mdmObjectValue.AddDateValue(
            "Дата окончания действия", 
            license.dateEndSpecified ? license.dateEnd : null);
        
        return mdmObjectValue;
    }
}