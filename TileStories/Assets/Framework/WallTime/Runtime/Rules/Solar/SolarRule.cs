using System;
using System.Globalization;
using System.Text.RegularExpressions;
using TileStories.Data;

namespace TileStories.WallTime
{
    // The sun's phase at a moment (Lab sunPhase's phase strings "dawn" | "day" | "dusk" | "night")
    public enum SunPhaseKind
    {
        Dawn,
        Day,
        Dusk,
        Night
    }

    // The sun at a moment (Lab sunPhase's return {elev, morning, phase})
    public readonly struct SunReading
    {
        // Its elevation, degrees, one decimal
        public readonly double Elevation;

        // Before noon (its hour angle negative)
        public readonly bool Morning;

        public readonly SunPhaseKind Phase;

        public SunReading(double elevation, bool morning, SunPhaseKind phase)
        {
            Elevation = elevation;
            Morning = morning;
            Phase = phase;
        }
    }

    // The wall's site as the sun reads it (geo.json's site, handed in by Geo through WallTimeHost.UseSite): where it is and its standard
    // offset from UTC in hours (Lisbon 0; summer time on top by SolarRule.SummerTimeHours)
    public readonly struct SolarSite
    {
        public readonly double Latitude;
        public readonly double Longitude;
        public readonly int OffsetHours;

        public SolarSite(double latitude, double longitude, int offsetHours)
        {
            Latitude = latitude;
            Longitude = longitude;
            OffsetHours = offsetHours;
        }

        // The site's local offset at a moment (its standard offset and the European summer hour)
        public int LocalOffsetAt(DateTime utc) => OffsetHours + SolarRule.SummerTimeHours(utc);
    }

    // The sun (A4; Unity PROPOSED SolarRule): the site's sun at a moment by a NOAA-style formula (the sun's declination and hour
    // angle from the days since J2000), today's sunset, the clock's words, the venue's hours and the phase's Day stop. Lab origin:
    // src/world/time-plan.js SUN_RULES, sunPhase, sunsetMin, hhmm, venueOpen, dayStopOfPhase; src/world/time-day.js tdLisbonOffset,
    // tdLisbonMin. The site's latitude and longitude are the wall's data (geo.json's site); the Lab hard-codes Lisbon's.
    public static class SolarRule
    {
        // Day from 6 degrees up, night under 6 down; the almanac's sunset: the sun's centre 0.833 degrees under the horizon
        public const double DayDegrees = 6;
        public const double NightDegrees = -6;
        public const double SunsetDegrees = -0.833;

        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private static readonly Regex ClockWords = new Regex("^([0-9]{1,2}):([0-9]{2})$", RegexOptions.ECMAScript);

        // The sun at a moment (UTC) at a site (Lab sunPhase)
        public static SunReading SunPhase(DateTime utc, double latitude, double longitude)
        {
            double r = Math.PI / 180;
            double d = (utc - UnixEpoch).TotalMilliseconds / 864e5 - 10957.5;
            double g = (357.529 + 0.98560028 * d) * r;
            double q = 280.459 + 0.98564736 * d;
            double lr = (q + 1.915 * Math.Sin(g) + 0.02 * Math.Sin(2 * g)) * r;
            double e = (23.439 - 0.00000036 * d) * r;
            double ra = Math.Atan2(Math.Cos(e) * Math.Sin(lr), Math.Cos(lr)) / r;
            double dec = Math.Asin(Math.Sin(e) * Math.Sin(lr));
            double gmst = ((18.697374558 + 24.06570982441908 * d) % 24 + 24) % 24;
            double ha = ((gmst * 15 + longitude - ra) % 360 + 540) % 360 - 180;
            double el = Math.Asin(Math.Sin(latitude * r) * Math.Sin(dec) + Math.Cos(latitude * r) * Math.Cos(dec) * Math.Cos(ha * r)) / r;
            var phase = el >= DayDegrees ? SunPhaseKind.Day : el < NightDegrees ? SunPhaseKind.Night : ha < 0 ? SunPhaseKind.Dawn : SunPhaseKind.Dusk;
            return new SunReading(TimeMath.Round1(el), ha < 0, phase);
        }

        // Today's sunset in minutes of the local day, searched minute by minute from noon; offsetHours the local offset from UTC;
        // null when the sun does not set (Lab sunsetMin)
        public static int? SunsetMinute(DateTime date, double latitude, double longitude, double offsetHours)
        {
            var midnight = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Utc).AddHours(-offsetHours);
            for (int m = 12 * 60; m < 23 * 60 + 59; m++)
            {
                var p = SunPhase(midnight.AddMinutes(m), latitude, longitude);
                if (!p.Morning && p.Elevation < SunsetDegrees) return m;
            }
            return null;
        }

        // Minutes of the day as "17:23" (Lab hhmm)
        public static string Hhmm(double minutes)
        {
            int m = (((int)TimeMath.RoundHalfUp(minutes) % 1440) + 1440) % 1440;
            return (m / 60).ToString("00", CultureInfo.InvariantCulture) + ":" + (m % 60).ToString("00", CultureInfo.InvariantCulture);
        }

        // The venue is open at a minute of the day (its hours "10:00" - "18:00"; not set: never) (Lab venueOpen)
        public static bool VenueOpen(int minute, VenueHours hours)
        {
            int? open = MinuteOf(hours?.open), close = MinuteOf(hours?.close);
            return open != null && close != null && minute >= open.Value && minute < close.Value;
        }

        // A phase's name as a Day stop holds it (TimeStop.sun; TimeRule.DayStopOfSun finds the stop by it)
        public static string PhaseName(SunPhaseKind phase)
        {
            switch (phase)
            {
                case SunPhaseKind.Dawn: return TimeSunPhases.Dawn;
                case SunPhaseKind.Dusk: return TimeSunPhases.Dusk;
                case SunPhaseKind.Night: return TimeSunPhases.Night;
                default: return TimeSunPhases.Day;
            }
        }

        // Summer time's hour on a date (the European rule: from 01:00 UTC on the last Sunday of March to 01:00 UTC on the last Sunday
        // of October): 1 inside it, else 0. Add the site's standard offset (Lisbon 0) for its local offset (Lab tdLisbonOffset)
        public static int SummerTimeHours(DateTime utc)
        {
            int y = utc.Year;
            var start = new DateTime(y, 3, LastSunday(y, 3), 1, 0, 0, DateTimeKind.Utc);
            var end = new DateTime(y, 10, LastSunday(y, 10), 1, 0, 0, DateTimeKind.Utc);
            return utc >= start && utc < end ? 1 : 0;
        }

        // The minute of the local day (0-1439) at a UTC moment and a local offset in hours (Lab tdLisbonMin)
        public static int LocalMinuteOfDay(DateTime utc, int offsetHours) => ((utc.Hour + offsetHours) * 60 + utc.Minute + 1440) % 1440;

        // The day of the month of its last Sunday
        private static int LastSunday(int year, int month)
        {
            var last = new DateTime(year, month, DateTime.DaysInMonth(year, month));
            return last.Day - (int)last.DayOfWeek;
        }

        // "HH:MM" as minutes of the day, null when it does not read
        private static int? MinuteOf(string text)
        {
            var q = ClockWords.Match(text ?? "");
            if (!q.Success) return null;
            return int.Parse(q.Groups[1].Value, CultureInfo.InvariantCulture) * 60 + int.Parse(q.Groups[2].Value, CultureInfo.InvariantCulture);
        }
    }
}
