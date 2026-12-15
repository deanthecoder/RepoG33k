// Code authored by Dean Edis (DeanTheCoder).
// Anyone is free to copy, modify, use, compile, or distribute this software,
// either in source code form or as a compiled binary, for any purpose.
//
// If you modify the code, please retain this copyright header,
// and consider contributing back to the repository or letting us know
// about your modifications. Your contributions are valued!
//
// THE SOFTWARE IS PROVIDED AS IS, WITHOUT WARRANTY OF ANY KIND.

using System.Collections.Generic;

namespace ReviewG33k.Services.DiffLens;

/// <summary>
/// Captures all working files against one resolved branch baseline.
/// </summary>
/// <remarks>
/// Unsupported entries remain visible in the folder map with an explanation.
/// </remarks>
internal sealed record DiffLensChangeSet(string Root, string BaseRevision, IReadOnlyList<DiffLensEntry> Entries);

/// <summary>
/// Describes a text snapshot, image pair or unsupported change.
/// </summary>
/// <remarks>
/// The Git status remains available even when a preview cannot be loaded.
/// </remarks>
internal sealed record DiffLensEntry(string Path, DiffLensFile File, string Error, char ChangeStatus = '\0', DiffLensImage Image = null)
{
    public bool HasPreview => File != null || Image != null;
    public (string Baseline, string Working) Snapshot => Image?.Hashes ?? (File?.Baseline, File?.WorkingText);
}

/// <summary>
/// Keeps the original blobs so switching versions never rereads the working tree.
/// </summary>
internal sealed record DiffLensImage(byte[] Old, byte[] New)
{
    public (string, string) Hashes { get; } = (Hash(Old), Hash(New));
    public bool CanToggle => Old != null && New != null;

    private static string Hash(byte[] bytes) =>
        bytes == null ? null : System.Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
}
