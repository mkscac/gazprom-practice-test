using Models.Counterparties;

namespace CounterpartyService;

public static class CounterpartyDtoMapper
{
    public static MdmObjectValue Map(this CounterpartyType counterparty)
    {
        var mdmObjectValue = new MdmObjectValue();
        
        mdmObjectValue.AddStringValue("Наименование", counterparty.name);
        mdmObjectValue.AddStringValue("ИНН", counterparty.inn);
        mdmObjectValue.AddDateValue("Дата регистрации", DateOnly.FromDateTime(counterparty.registrationDate));

        var licenses = counterparty.licenseInformation?
            .Select(l => l.MapLicense())
            .ToList();
        mdmObjectValue.AddObjectValue("Сведения о лицензиях", licenses);

        return mdmObjectValue;
    }

    private static MdmObjectValue MapLicense(this LicenseType license)
    {
        var mdmObjectValue = new MdmObjectValue();
        
        mdmObjectValue.AddStringValue("Серия", license.series);
        mdmObjectValue.AddDateValue("Дата лицензии", DateOnly.FromDateTime(license.dateLicense));
        mdmObjectValue.AddStringValue("Наименование", license.name);
        mdmObjectValue.AddDateValue("Дата начала действия", DateOnly.FromDateTime(license.dateStart));
        mdmObjectValue.AddDateValue("Дата окончания действия", DateOnly.FromDateTime(license.dateEnd));
        
        return mdmObjectValue;
    }
}