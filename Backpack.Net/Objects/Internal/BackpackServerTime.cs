namespace Backpack.Net.Objects.Internal
{
    /// <summary>
    /// Placeholder model. The Backpack <c>GET /api/v1/time</c> endpoint returns a plain text long; the
    /// REST client deserializes that into <see cref="long"/> directly and converts on the way out.
    /// </summary>
    internal record BackpackServerTime
    {
        public long Time { get; set; }
    }
}
