using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SocialNetwork.Infrastructure.Persistence.Converters;

internal sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.ToUniversalTime(),
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
