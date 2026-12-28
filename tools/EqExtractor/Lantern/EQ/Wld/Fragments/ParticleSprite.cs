using System.Collections.Generic;
using LanternExtractor.Infrastructure.Logger;

namespace LanternExtractor.EQ.Wld.Fragments
{
    /// <summary>
    /// ParticleSprite (0x26)
    /// Internal name: _SPB
    /// Assumed to be a particle sprite fragment.
    /// </summary>
    public class ParticleSprite : WldFragment
    {
        private BitmapInfoReference _bitmapReference;

        /// <summary>Camp Check patch: the pictures of the particles, without their file endings.</summary>
        public List<string> Pictures => _bitmapReference?.BitmapInfo?.BitmapNames?.ConvertAll(b => b.GetFilenameWithoutExtension()) ?? new List<string>();
        
        public override void Initialize(int index, int size, byte[] data, List<WldFragment> fragments, Dictionary<int, string> stringHash,
            bool isNewWldFormat, ILogger logger)
        {
            base.Initialize(index, size, data, fragments, stringHash, isNewWldFormat, logger);
            Name = stringHash[-Reader.ReadInt32()];
            int value04 = Reader.ReadInt32(); // flags? always 0
            int fragmentRef = Reader.ReadInt32();
            int value12 = Reader.ReadInt32(); // always the same value. unlikely a float, or bytes. Not color.
            _bitmapReference = fragments[fragmentRef - 1] as BitmapInfoReference;
        }
    }
}