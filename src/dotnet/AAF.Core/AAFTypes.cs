using System;
using System.Runtime.InteropServices;

namespace AAF.Core
{
    /// <summary>
    /// Basic AAF data types corresponding to the C++ AAFTypes.h
    /// </summary>
    
    // Scalar types
    using AAFInt8 = System.SByte;
    using AAFInt16 = System.Int16;
    using AAFInt32 = System.Int32;
    using AAFInt64 = System.Int64;
    
    using AAFUInt8 = System.Byte;
    using AAFUInt16 = System.UInt16;
    using AAFUInt32 = System.UInt32;
    using AAFUInt64 = System.UInt64;
    
    using AAFBoolean = System.Boolean;
    
    // Character types  
    using AAFCharacter = System.Char;
    
    // Compound types
    using AAFLength = System.Int64;
    using AAFOffset = System.Int64;
    using AAFRational = AAF.Core.Rational;
    using AAFTimeStamp = System.DateTime;
    using AAFVersionType = System.UInt16;
    using AAFProductVersion = AAF.Core.ProductVersion;
    using AAFMobID = AAF.Core.MobID;
    using AAFUID = System.Guid;
    
    /// <summary>
    /// Represents a rational number (numerator/denominator)
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Rational : IEquatable<Rational>
    {
        public int Numerator;
        public int Denominator;
        
        public Rational(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }
        
        public double ToDouble() => Denominator != 0 ? (double)Numerator / Denominator : 0.0;
        
        public bool Equals(Rational other) => Numerator == other.Numerator && Denominator == other.Denominator;
        
        public override bool Equals(object? obj) => obj is Rational other && Equals(other);
        
        public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);
        
        public override string ToString() => $"{Numerator}/{Denominator}";
        
        public static bool operator ==(Rational left, Rational right) => left.Equals(right);
        public static bool operator !=(Rational left, Rational right) => !left.Equals(right);
    }
    
    /// <summary>
    /// Product version information
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct ProductVersion
    {
        public ushort Major;
        public ushort Minor;
        public ushort Tertiary;
        public ushort PatchLevel;
        public ushort Type;
        
        public ProductVersion(ushort major, ushort minor, ushort tertiary, ushort patchLevel, ushort type)
        {
            Major = major;
            Minor = minor;
            Tertiary = tertiary;
            PatchLevel = patchLevel;
            Type = type;
        }
        
        public override string ToString() => $"{Major}.{Minor}.{Tertiary}.{PatchLevel} ({Type})";
    }
    
    /// <summary>
    /// Unique identifier for AAF Mobs
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct MobID : IEquatable<MobID>
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] SMPTELabel;
        
        public byte Length;
        public byte InstanceHigh;
        public byte InstanceMid;
        public byte InstanceLow;
        
        public Guid Material;
        
        public MobID()
        {
            SMPTELabel = new byte[12];
            Length = 0;
            InstanceHigh = 0;
            InstanceMid = 0;
            InstanceLow = 0;
            Material = Guid.Empty;
        }
        
        public bool Equals(MobID other)
        {
            if (SMPTELabel.Length != other.SMPTELabel.Length) return false;
            for (int i = 0; i < SMPTELabel.Length; i++)
            {
                if (SMPTELabel[i] != other.SMPTELabel[i]) return false;
            }
            return Length == other.Length && 
                   InstanceHigh == other.InstanceHigh &&
                   InstanceMid == other.InstanceMid &&
                   InstanceLow == other.InstanceLow &&
                   Material == other.Material;
        }
        
        public override bool Equals(object? obj) => obj is MobID other && Equals(other);
        
        public override int GetHashCode() => HashCode.Combine(SMPTELabel, Length, InstanceHigh, InstanceMid, InstanceLow, Material);
        
        public static bool operator ==(MobID left, MobID right) => left.Equals(right);
        public static bool operator !=(MobID left, MobID right) => !left.Equals(right);
    }
    
    /// <summary>
    /// AAF file access modes
    /// </summary>
    public enum AAFFileAccessMode
    {
        None = 0,
        Read = 1,
        Write = 2,
        Modify = 3
    }
    
    /// <summary>
    /// AAF file kind enumeration
    /// </summary>
    public enum AAFFileKind
    {
        DontCare = 0,
        Aaf512Binary = 1,
        Aaf4KBinary = 2,
        AafXmlText = 3,
        AafKlvBinary = 4,
        AafM512Binary = 5,
        AafG512Binary = 6,
        AafM4KBinary = 7,
        AafG4KBinary = 8
    }
}