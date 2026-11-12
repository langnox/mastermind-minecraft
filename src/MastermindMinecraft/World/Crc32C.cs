namespace MastermindMinecraft.World;

internal static class Crc32C
{
    private const uint Polynomial = 0x82F63B78u;
    private const uint MaskDelta = 0xa282ead8u;

    internal static uint Compute(IEnumerable<byte> data)
    {
        var crc = uint.MaxValue;

        foreach (var value in data)
        {
            crc ^= value;

            for (var bit = 0; bit < 8; bit++)
            {
                crc = (crc >> 1) ^ (Polynomial & (uint)-(int)(crc & 1));
            }
        }

        return ~crc;
    }

    internal static uint Mask(uint crc) => ((crc >> 15) | (crc << 17)) + MaskDelta;
}
