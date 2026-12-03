namespace PO.Application.Services;

internal static class PaginationValidator
{
    public static bool Validate(int pageNumber, int pageSize, string sortBy, string sortDirection, params string[] allowedSortFields)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than zero.");
        }

        if (pageSize is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be between 1 and 100.");
        }

        if ((long)(pageNumber - 1) * pageSize > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number is too large.");
        }

        if (!allowedSortFields.Contains(sortBy, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Unsupported sort field '{sortBy}'.", nameof(sortBy));
        }

        if (string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        throw new ArgumentException("Sort direction must be 'asc' or 'desc'.", nameof(sortDirection));
    }
}
