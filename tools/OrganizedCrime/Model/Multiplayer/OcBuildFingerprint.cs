namespace OrganizedCrime.Model.Multiplayer;

/// <summary>
/// Protocol plus the assembly ModuleVersionId supplied by the caller.
/// The build ID is exactly 16 bytes. Identical deterministic builds can share
/// an MVID; this is a compatibility identity, not a cryptographic attestation.
/// Wire encoding uses Guid.TryWriteBytes: the first 4-, 2-, and 2-byte fields
/// are little-endian, followed by the remaining eight bytes in display order.
/// </summary>
public readonly record struct OcBuildFingerprint(ushort ProtocolVersion, Guid BuildId);
