namespace Aims.Domain.Common.Exceptions
{
    /// <summary>
    /// Lỗi đặc biệt cho các vấn đề trong domain.
    /// </summary>
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }

        public DomainException(string message, Exception innerException) : base(message, innerException) { }
    }
}
