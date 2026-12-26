using System.Globalization;

namespace DrShabanpourClinic.Core.Class
{
    public class ClsDateConvertor
    {
        private static readonly PersianCalendar PersianCal = new();

        public string ToShamsi(DateTime dateTime, bool includeTime = false)
        {
            if (dateTime == DateTime.MinValue)
                return string.Empty;

            var local = dateTime.Kind == DateTimeKind.Utc ? dateTime.ToLocalTime() : dateTime;
            var year = PersianCal.GetYear(local);
            var month = PersianCal.GetMonth(local);
            var day = PersianCal.GetDayOfMonth(local);

            return includeTime
                ? $"{year:0000}/{month:00}/{day:00} {local:HH:mm}"
                : $"{year:0000}/{month:00}/{day:00}";
        }

        public string ToShamsiDateTimeSeconds(DateTime dateTime)
        {
            if (dateTime == DateTime.MinValue)
                return string.Empty;

            var local = dateTime.Kind == DateTimeKind.Utc ? dateTime.ToLocalTime() : dateTime;
            return $"{PersianCal.GetYear(local):0000}/{PersianCal.GetMonth(local):00}/{PersianCal.GetDayOfMonth(local):00} {local:HH:mm:ss}";
        }

        public string ToPersianDigits(string? input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return input
                .Replace('0', '۰')
                .Replace('1', '۱')
                .Replace('2', '۲')
                .Replace('3', '۳')
                .Replace('4', '۴')
                .Replace('5', '۵')
                .Replace('6', '۶')
                .Replace('7', '۷')
                .Replace('8', '۸')
                .Replace('9', '۹');
        }
    }
}
