using System;
using AAF.Core.Implementation;

namespace AAF.Core
{
    /// <summary>
    /// Factory class for creating AAF objects
    /// C# equivalent of AAF COM factory functions
    /// </summary>
    public static class AAFFactory
    {
        /// <summary>
        /// Creates a new AAF file object
        /// Equivalent to AAFFileOpenNewModify, AAFFileOpenExistingRead, etc.
        /// </summary>
        /// <returns>New IAAFFile instance</returns>
        public static IAAFFile CreateFile()
        {
            return new AAFFile();
        }

        /// <summary>
        /// Opens an existing AAF file for reading
        /// </summary>
        /// <param name="filename">Path to the AAF file</param>
        /// <param name="file">Output file interface</param>
        /// <returns>Result code</returns>
        public static AAFResult OpenExistingRead(string filename, out IAAFFile file)
        {
            file = CreateFile();
            return file.Open(filename, AAFFileAccessMode.Read, AAFFileKind.DontCare);
        }

        /// <summary>
        /// Opens an existing AAF file for modification
        /// </summary>
        /// <param name="filename">Path to the AAF file</param>
        /// <param name="file">Output file interface</param>
        /// <returns>Result code</returns>
        public static AAFResult OpenExistingModify(string filename, out IAAFFile file)
        {
            file = CreateFile();
            return file.Open(filename, AAFFileAccessMode.Modify, AAFFileKind.DontCare);
        }

        /// <summary>
        /// Creates a new AAF file for writing
        /// </summary>
        /// <param name="filename">Path to the new AAF file</param>
        /// <param name="fileKind">Type of AAF file to create</param>
        /// <param name="file">Output file interface</param>
        /// <returns>Result code</returns>
        public static AAFResult OpenNewModify(string filename, AAFFileKind fileKind, out IAAFFile file)
        {
            file = CreateFile();
            return file.Open(filename, AAFFileAccessMode.Write, fileKind);
        }

        /// <summary>
        /// Creates a new AAF file with default settings (4K Binary)
        /// </summary>
        /// <param name="filename">Path to the new AAF file</param>
        /// <param name="file">Output file interface</param>
        /// <returns>Result code</returns>
        public static AAFResult OpenNewModify(string filename, out IAAFFile file)
        {
            return OpenNewModify(filename, AAFFileKind.Aaf4KBinary, out file);
        }

        /// <summary>
        /// Creates a new mob with the specified ID
        /// </summary>
        /// <param name="mobID">Unique mob identifier</param>
        /// <param name="mob">Output mob interface</param>
        /// <returns>Result code</returns>
        public static AAFResult CreateMob(MobID mobID, out IAAFMob mob)
        {
            mob = new AAFMob(mobID);
            return AAFResult.Success;
        }

        /// <summary>
        /// Creates a new mob with a generated ID
        /// </summary>
        /// <param name="mob">Output mob interface</param>
        /// <returns>Result code</returns>
        public static AAFResult CreateMob(out IAAFMob mob)
        {
            var mobID = GenerateMobID();
            return CreateMob(mobID, out mob);
        }

        /// <summary>
        /// Generates a new unique MobID
        /// </summary>
        /// <returns>New MobID</returns>
        public static MobID GenerateMobID()
        {
            var mobID = new MobID
            {
                SMPTELabel = new byte[12], // Standard SMPTE UL
                Length = 13, // Standard length
                InstanceHigh = 0,
                InstanceMid = 0, 
                InstanceLow = 0,
                Material = Guid.NewGuid()
            };

            // Set standard SMPTE Universal Label for AAF MobIDs
            // This would normally come from AAF specifications
            mobID.SMPTELabel[0] = 0x06;
            mobID.SMPTELabel[1] = 0x0E;
            mobID.SMPTELabel[2] = 0x2B;
            mobID.SMPTELabel[3] = 0x34;
            mobID.SMPTELabel[4] = 0x01;
            mobID.SMPTELabel[5] = 0x01;
            mobID.SMPTELabel[6] = 0x01;
            mobID.SMPTELabel[7] = 0x01;
            mobID.SMPTELabel[8] = 0x01;
            mobID.SMPTELabel[9] = 0x01;
            mobID.SMPTELabel[10] = 0x15;
            mobID.SMPTELabel[11] = 0x10;

            return mobID;
        }

        /// <summary>
        /// Gets the SDK version information
        /// </summary>
        /// <param name="version">Output version</param>
        /// <returns>Result code</returns>
        public static AAFResult GetSDKVersion(out ProductVersion version)
        {
            version = new ProductVersion(1, 1, 5, 0, 0);
            return AAFResult.Success;
        }

        /// <summary>
        /// Gets the SDK version as a string
        /// </summary>
        /// <param name="versionString">Output version string</param>
        /// <returns>Result code</returns>
        public static AAFResult GetSDKVersionString(out string versionString)
        {
            versionString = "AAF SDK 1.1.5 C# Implementation";
            return AAFResult.Success;
        }
    }
}