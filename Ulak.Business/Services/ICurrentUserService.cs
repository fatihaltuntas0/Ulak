namespace Ulak.Business.Services
{
    public interface ICurrentUserService
    {
        public Guid? UserId { get; }
        public bool IsAuthenticated { get; }
        public bool IsInRole(string role);
    }
}
