using System.Numerics;

namespace JavaScriptRuntime;

public static partial class Temporal
{
    private static void ConfigureNow(JsObject temporal, RuntimeIntrinsics intrinsics)
    {
        var now = new JsObject();
        PrototypeChain.SetPrototype(now, intrinsics.ObjectPrototype);
        GlobalThis.DefineIntrinsicToStringTagProperty(now, "Temporal.Now");
        GlobalThis.DefineBuiltinFunctionProperty(now, "instant",
            (BuiltinFunction0)(static _ => new TemporalInstant(EpochNanosecondsFromSystemClock(DateTimeOffset.UtcNow))), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(now, "timeZoneId",
            (BuiltinFunction0)(static _ => GetSystemTimeZone(DateTimeOffset.UtcNow).Identifier), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(now, "zonedDateTimeISO",
            (BuiltinFunction1)((_, zone) => GetCurrentZonedDateTime(zone, intrinsics)), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(now, "plainDateTimeISO",
            (BuiltinFunction1)((_, zone) =>
            {
                var zoned = GetCurrentZonedDateTime(zone, intrinsics);
                var date = new ISODate(zoned.Year, zoned.Month, zoned.Day);
                return CreatePlainDateTime(date, ISODaysFromEpoch(date), zoned.Time.Nanoseconds, intrinsics);
            }), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(now, "plainDateISO",
            (BuiltinFunction1)((_, zone) =>
            {
                var zoned = GetCurrentZonedDateTime(zone, intrinsics);
                return new TemporalPlainDate(zoned.Year, zoned.Month, zoned.Day);
            }), 0d);
        GlobalThis.DefineBuiltinFunctionProperty(now, "plainTimeISO",
            (BuiltinFunction1)((_, zone) => GetCurrentZonedDateTime(zone, intrinsics).Time), 0d);
        GlobalThis.DefineIntrinsicDataProperty(temporal, "Now", now);
    }

    private static TemporalCalendarObject GetCurrentZonedDateTime(object? timeZoneLike, RuntimeIntrinsics intrinsics)
    {
        if (timeZoneLike is not null)
        {
            var zone = ToFixedTimeZone(timeZoneLike);
            return CreateZonedDateTime(EpochNanosecondsFromSystemClock(DateTimeOffset.UtcNow), zone, intrinsics);
        }

        var now = DateTimeOffset.UtcNow;
        return CreateZonedDateTime(EpochNanosecondsFromSystemClock(now), GetSystemTimeZone(now), intrinsics);
    }

    private static BigInteger EpochNanosecondsFromSystemClock(DateTimeOffset utcNow)
        => new BigInteger(utcNow.UtcTicks - DateTime.UnixEpoch.Ticks) * 100;

    private static (string Identifier, int OffsetMinutes) GetSystemTimeZone(DateTimeOffset utcNow)
    {
        var local = TimeZoneInfo.Local;
        var offset = (int)(local.GetUtcOffset(utcNow).Ticks / TimeSpan.TicksPerMinute);
        // Use the current fixed offset until ZonedDateTime can retain a named zone's rules.
        var identifier = offset == 0 && local.Id is "UTC" or "Etc/UTC" or "GMT" or "Etc/GMT"
            or "GMT+0" or "Etc/GMT+0" or "GMT-0" or "Etc/GMT-0" or "GMT0" or "Etc/GMT0"
            or "Greenwich" or "Etc/Greenwich" or "UCT" or "Etc/UCT" or "Universal" or "Etc/Universal" or "Zulu" or "Etc/Zulu"
            ? "UTC"
            : FormatOffsetTimeZoneIdentifier(offset);
        return (identifier, offset);
    }
}
