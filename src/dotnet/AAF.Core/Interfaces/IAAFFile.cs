using System;

namespace AAF.Core
{
    /// <summary>
    /// Interface for AAF file operations
    /// C# equivalent of IAAFFile COM interface
    /// </summary>
    public interface IAAFFile : IDisposable
    {
        /// <summary>
        /// Opens an AAF file for reading or writing
        /// </summary>
        /// <param name="filename">Path to the AAF file</param>
        /// <param name="mode">File access mode</param>
        /// <param name="fileKind">Type of AAF file</param>
        AAFResult Open(string filename, AAFFileAccessMode mode, AAFFileKind fileKind);
        
        /// <summary>
        /// Saves the file if it was opened for write or modify
        /// </summary>
        AAFResult Save();
        
        /// <summary>
        /// Saves the file to a new location
        /// </summary>
        /// <param name="filename">New file path</param>
        AAFResult SaveAs(string filename);
        
        /// <summary>
        /// Closes the file
        /// </summary>
        AAFResult Close();
        
        /// <summary>
        /// Gets the file header
        /// </summary>
        /// <param name="header">Output header interface</param>
        AAFResult GetHeader(out IAAFHeader header);
        
        /// <summary>
        /// Gets file revision information
        /// </summary>
        /// <param name="fileRev">File revision</param>
        /// <param name="lastModified">Last modification timestamp</param>
        AAFResult GetRevision(out AAFFileKind fileRev, out DateTime lastModified);
        
        /// <summary>
        /// Checks if file is readable
        /// </summary>
        bool IsReadable { get; }
        
        /// <summary>
        /// Checks if file is writable
        /// </summary>
        bool IsWritable { get; }
        
        /// <summary>
        /// Gets the file name
        /// </summary>
        string FileName { get; }
    }
    
    /// <summary>
    /// Interface for AAF header operations
    /// C# equivalent of IAAFHeader COM interface
    /// </summary>
    public interface IAAFHeader
    {
        /// <summary>
        /// Looks up a mob by its MobID
        /// </summary>
        /// <param name="mobID">Unique mob identifier</param>
        /// <param name="mob">Output mob interface</param>
        AAFResult LookupMob(MobID mobID, out IAAFMob mob);
        
        /// <summary>
        /// Counts the number of mobs in the file
        /// </summary>
        /// <param name="numMobs">Number of mobs</param>
        AAFResult CountMobs(out uint numMobs);
        
        /// <summary>
        /// Gets all mobs in the file
        /// </summary>
        /// <param name="mobs">Enumeration of mobs</param>
        AAFResult GetMobs(out IAAFMobEnumerator mobs);
        
        /// <summary>
        /// Adds a mob to the header
        /// </summary>
        /// <param name="mob">Mob to add</param>
        AAFResult AddMob(IAAFMob mob);
        
        /// <summary>
        /// Removes a mob from the header
        /// </summary>
        /// <param name="mob">Mob to remove</param>
        AAFResult RemoveMob(IAAFMob mob);
        
        /// <summary>
        /// Gets the dictionary for this file
        /// </summary>
        /// <param name="dictionary">Output dictionary interface</param>
        AAFResult GetDictionary(out IAAFDictionary dictionary);
        
        /// <summary>
        /// Gets identification information
        /// </summary>
        /// <param name="identification">Output identification interface</param>
        AAFResult GetLastIdentification(out IAAFIdentification identification);
        
        /// <summary>
        /// Sets the toolkit version
        /// </summary>
        /// <param name="toolkitVersion">Version information</param>
        AAFResult SetToolkitRevisionCurrent();
    }
    
    /// <summary>
    /// Interface for AAF Mob operations
    /// </summary>
    public interface IAAFMob
    {
        /// <summary>
        /// Gets the mob ID
        /// </summary>
        /// <param name="mobID">Mob identifier</param>
        AAFResult GetMobID(out MobID mobID);
        
        /// <summary>
        /// Sets the mob ID
        /// </summary>
        /// <param name="mobID">Mob identifier</param>
        AAFResult SetMobID(MobID mobID);
        
        /// <summary>
        /// Gets the mob name
        /// </summary>
        /// <param name="name">Mob name</param>
        AAFResult GetName(out string name);
        
        /// <summary>
        /// Sets the mob name
        /// </summary>
        /// <param name="name">Mob name</param>
        AAFResult SetName(string name);
        
        /// <summary>
        /// Gets creation time
        /// </summary>
        /// <param name="creationTime">Creation timestamp</param>
        AAFResult GetCreationTime(out DateTime creationTime);
        
        /// <summary>
        /// Sets creation time
        /// </summary>
        /// <param name="creationTime">Creation timestamp</param>
        AAFResult SetCreationTime(DateTime creationTime);
        
        /// <summary>
        /// Gets last modified time
        /// </summary>
        /// <param name="modTime">Modification timestamp</param>
        AAFResult GetModificationTime(out DateTime modTime);
        
        /// <summary>
        /// Sets last modified time
        /// </summary>
        /// <param name="modTime">Modification timestamp</param>
        AAFResult SetModificationTime(DateTime modTime);
    }
    
    /// <summary>
    /// Interface for enumerating mobs
    /// </summary>
    public interface IAAFMobEnumerator
    {
        /// <summary>
        /// Gets the next mob in the enumeration
        /// </summary>
        /// <param name="mob">Next mob</param>
        AAFResult NextOne(out IAAFMob mob);
        
        /// <summary>
        /// Skips the specified number of mobs
        /// </summary>
        /// <param name="count">Number to skip</param>
        AAFResult Skip(uint count);
        
        /// <summary>
        /// Resets enumeration to the beginning
        /// </summary>
        AAFResult Reset();
        
        /// <summary>
        /// Clones the enumerator
        /// </summary>
        /// <param name="enumerator">Cloned enumerator</param>
        AAFResult Clone(out IAAFMobEnumerator enumerator);
    }
    
    /// <summary>
    /// Interface for AAF Dictionary operations
    /// </summary>
    public interface IAAFDictionary
    {
        /// <summary>
        /// Looks up a class definition by its AUID
        /// </summary>
        /// <param name="classID">Class identifier</param>
        /// <param name="classDef">Output class definition</param>
        AAFResult LookupClassDef(Guid classID, out IAAFClassDef classDef);
    }
    
    /// <summary>
    /// Interface for AAF Class Definition operations
    /// </summary>
    public interface IAAFClassDef
    {
        /// <summary>
        /// Gets the class AUID
        /// </summary>
        /// <param name="classID">Class identifier</param>
        AAFResult GetAUID(out Guid classID);
        
        /// <summary>
        /// Gets the class name
        /// </summary>
        /// <param name="name">Class name</param>
        AAFResult GetName(out string name);
    }
    
    /// <summary>
    /// Interface for AAF Identification operations
    /// </summary>
    public interface IAAFIdentification
    {
        /// <summary>
        /// Gets the company name
        /// </summary>
        /// <param name="companyName">Company name</param>
        AAFResult GetCompanyName(out string companyName);
        
        /// <summary>
        /// Gets the product name
        /// </summary>
        /// <param name="productName">Product name</param>
        AAFResult GetProductName(out string productName);
        
        /// <summary>
        /// Gets the product version
        /// </summary>
        /// <param name="version">Product version</param>
        AAFResult GetProductVersion(out ProductVersion version);
        
        /// <summary>
        /// Gets the product version string
        /// </summary>
        /// <param name="versionString">Version string</param>
        AAFResult GetProductVersionString(out string versionString);
        
        /// <summary>
        /// Gets the platform information
        /// </summary>
        /// <param name="platform">Platform string</param>
        AAFResult GetPlatform(out string platform);
    }
}