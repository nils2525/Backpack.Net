using CryptoExchange.Net.Objects.Errors;

namespace Backpack.Net;

/// <summary>Native error metadata; wrapper error semantics are owned by the application.</summary>
internal static class BackpackErrors
{
    /// <summary>Unclassified native errors.</summary>
    internal static ErrorMapping Errors { get; } = new([]);
}
