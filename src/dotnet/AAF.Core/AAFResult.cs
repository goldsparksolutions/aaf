using System;

namespace AAF.Core
{
    /// <summary>
    /// AAF result codes based on HRESULT values from the original C++ implementation
    /// </summary>
    public enum AAFResult : uint
    {
        /// <summary>Success</summary>
        Success = 0x00000000,

        /// <summary>Generic failure</summary>
        Failed = 0x80004005,
        
        /// <summary>One or more arguments are invalid</summary>
        InvalidArgument = 0x80070057,
        
        /// <summary>Not enough memory available</summary>
        OutOfMemory = 0x8007000E,
        
        /// <summary>Object was not found</summary>
        ObjectNotFound = 0x80040201,
        
        /// <summary>Object already exists</summary>
        ObjectAlreadyExists = 0x80040202,
        
        /// <summary>File is not readable</summary>
        FileNotReadable = 0x80040203,
        
        /// <summary>File is not writable</summary>  
        FileNotWritable = 0x80040204,
        
        /// <summary>End of data reached</summary>
        EndOfData = 0x80040205,
        
        /// <summary>Property not found</summary>
        PropertyNotFound = 0x80040206,
        
        /// <summary>Not implemented</summary>
        NotImplemented = 0x80004001,
        
        /// <summary>No interface</summary>
        NoInterface = 0x80004002,
        
        /// <summary>Invalid pointer</summary>
        InvalidPointer = 0x80004003
    }
    
    /// <summary>
    /// Exception thrown when AAF operations fail
    /// </summary>
    public class AAFException : Exception
    {
        public AAFResult ResultCode { get; }
        
        public AAFException(AAFResult resultCode) : base($"AAF operation failed with result: {resultCode}")
        {
            ResultCode = resultCode;
        }
        
        public AAFException(AAFResult resultCode, string message) : base(message)
        {
            ResultCode = resultCode;
        }
        
        public AAFException(AAFResult resultCode, string message, Exception innerException) 
            : base(message, innerException)
        {
            ResultCode = resultCode;
        }
    }
}