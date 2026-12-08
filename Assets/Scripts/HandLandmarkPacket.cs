using System.Globalization;

/// <summary>Reads the sender's fixed list of 21 XYZ landmark triples.</summary>
internal static class HandLandmarkPacket
{
    internal const int LandmarkCount = 21;
    internal const int CoordinateCount = LandmarkCount * 3;
    private const int MaxPacketLength = 4096;

    // The destination is scratch storage. Callers only use it on success.
    internal static bool TryParse(string packet, float[] destination)
    {
        if (string.IsNullOrWhiteSpace(packet) || packet.Length > MaxPacketLength ||
            destination == null || destination.Length != CoordinateCount)
            return false;

        string body = packet.Trim();
        if (body.Length < 2 || body[0] != '[' || body[body.Length - 1] != ']')
            return false;

        string[] fields = body.Substring(1, body.Length - 2).Split(',');
        if (fields.Length != CoordinateCount)
            return false;

        for (int i = 0; i < fields.Length; i++)
        {
            float value;
            if (!float.TryParse(fields[i], NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                float.IsNaN(value) || float.IsInfinity(value))
                return false;

            destination[i] = value;
        }

        return true;
    }
}
