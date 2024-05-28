namespace KDebugger.Utilities
{
    public static class KBitmaskUtility
    {
        //--------------- ulong --------------------//
        
        public static ulong SetBit(ulong mask, byte index)
        {
            return (1u << index) | mask;
        }
        
        public static ulong UnsetBit(ulong mask, byte index)
        {
            return mask & ~(1u << index);
        }
        
        public static ulong ToggleBit(ulong mask, byte index, bool enable)
        {
            return enable ? SetBit(mask, index) : UnsetBit(mask, index);
        }
        
        public static bool IsBitSet(ulong mask, byte index)
        {
            return (mask & (1UL << index)) != 0;
        }
        
        public static ulong SetBits(ulong mask1, uint mask2)
        {
            return mask1 | mask2;
        }
        
        public static ulong UnsetBits(ulong mask1, uint mask2)
        {
            return mask1 & ~mask2;
        }
        
        public static ulong ToggleBits(ulong mask1, uint mask2, bool enable)
        {
            return enable ? SetBits(mask1, mask2) : UnsetBits(mask1, mask2);
        }

        //--------------------- uint --------------------//
        
        public static uint SetBit(uint mask, byte index)
        {
            return (1u << index) | mask;
        }
        
        public static uint UnsetBit(uint mask, byte index)
        {
            return mask & ~(1u << index);
        }
        
        public static uint ToggleBit(uint mask, byte index, bool enable)
        {
            return enable ? SetBit(mask, index) : UnsetBit(mask, index);
        }
        
        public static bool IsBitSet(uint mask, byte index)
        {
            return (mask & (1 << index)) != 0;
        }
        
        public static uint SetBits(uint mask1, uint mask2)
        {
            return mask1 | mask2;
        }
        
        public static uint UnsetBits(uint mask1, uint mask2)
        {
            return mask1 & ~mask2;
        }
        
        public static uint ToggleBits(uint mask1, uint mask2, bool enable)
        {
            return enable ? SetBits(mask1, mask2) : UnsetBits(mask1, mask2);
        }

        //--------------------- byte --------------------//
        
        public static byte SetBit(byte mask, byte index)
        {
            return (byte) ((1u << index) | mask);
        }
        
        public static byte UnsetBit(byte mask, byte index)
        {
            return (byte) (mask & ~(1u << index));
        }
        
        public static byte ToggleBit(byte mask, byte index, bool enable)
        {
            return enable ? SetBit(mask, index) : UnsetBit(mask, index);
        }
        
        public static bool IsBitSet(byte mask, byte index)
        {
            return (mask & (1 << index)) != 0;
        }
        
        public static byte SetBits(byte mask1, byte mask2)
        {
            return (byte) (mask1 | mask2);
        }
        
        public static byte UnsetBits(byte mask1, byte mask2)
        {
            return (byte) (mask1 & ~mask2);
        }
        
        public static byte ToggleBits(byte mask1, byte mask2, bool enable)
        {
            return enable ? SetBits(mask1, mask2) : UnsetBits(mask1, mask2);
        }
    }
}