namespace Taskify.Infrastructure.Configurations
{
    public class JwtConfig
    {
        public const string SectionName = "Jwt";

        public string Secret { get; init; } = string.Empty;
        public string Issuer { get; init; } = string.Empty;
        public string Audience { get; init; } = string.Empty;
        public int ExpireInDays { get; init; } = 7;
    }
}
