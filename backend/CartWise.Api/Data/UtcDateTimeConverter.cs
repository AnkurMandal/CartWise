using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CartWise.Api.Data;

/// <summary>
/// SQL Server does not remember that a date is UTC. This marks it as UTC again when reading,
/// so the JSON ends with "Z" and the browser converts it to local time correctly.
/// </summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    toDb => toDb,
    fromDb => DateTime.SpecifyKind(fromDb, DateTimeKind.Utc));
