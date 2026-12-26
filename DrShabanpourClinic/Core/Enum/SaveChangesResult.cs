namespace DrShabanpourClinic.Core.Enum
{
    public static class SaveChangesResult
    {
        public enum Result
        {
            Save = 1,
            Error = 2,
            Error_IsNull = 3,
            Duplicate = 4,
            NotFound = 5,
            UpdateException = 6,
            Exception = 7
        }
    }
}
