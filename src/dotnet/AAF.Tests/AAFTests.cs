using System;
using System.IO;
using Xunit;
using AAF.Core;

namespace AAF.Tests
{
    /// <summary>
    /// Unit tests for AAF File operations
    /// </summary>
    public class AAFFileTests
    {
        [Fact]
        public void CreateFile_ShouldReturnValidFile()
        {
            // Arrange & Act
            var file = AAFFactory.CreateFile();
            
            // Assert
            Assert.NotNull(file);
            Assert.False(file.IsReadable);
            Assert.False(file.IsWritable);
            Assert.Equal(string.Empty, file.FileName);
        }

        [Fact]
        public void OpenNewModify_ShouldCreateWritableFile()
        {
            // Arrange
            var tempFile = Path.GetTempFileName();
            
            try
            {
                // Act
                var result = AAFFactory.OpenNewModify(tempFile, AAFFileKind.Aaf4KBinary, out var file);
                
                // Assert
                using (file)
                {
                    Assert.Equal(AAFResult.Success, result);
                    Assert.NotNull(file);
                    Assert.True(file.IsWritable);
                    Assert.Equal(tempFile, file.FileName);
                }
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public void OpenExistingRead_NonExistentFile_ShouldReturnError()
        {
            // Arrange
            var nonExistentFile = Path.Combine(Path.GetTempPath(), "nonexistent.aaf");
            
            // Act
            var result = AAFFactory.OpenExistingRead(nonExistentFile, out var file);
            
            // Assert
            Assert.Equal(AAFResult.FileNotReadable, result);
            Assert.NotNull(file); // File object is created but not opened
        }

        [Fact]
        public void FileOperations_SaveAndRetrieveRevision_ShouldWork()
        {
            // Arrange
            var tempFile = Path.GetTempFileName();
            
            try
            {
                // Act - Create and save file
                var result = AAFFactory.OpenNewModify(tempFile, AAFFileKind.Aaf4KBinary, out var file);
                Assert.Equal(AAFResult.Success, result);
                
                using (file)
                {
                    result = file.Save();
                    Assert.Equal(AAFResult.Success, result);
                    
                    // Get revision info
                    result = file.GetRevision(out var fileKind, out var lastModified);
                    Assert.Equal(AAFResult.Success, result);
                    Assert.Equal(AAFFileKind.Aaf4KBinary, fileKind);
                    Assert.True(lastModified > DateTime.MinValue);
                }
                
                // Assert - File should exist
                Assert.True(File.Exists(tempFile));
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public void GetHeader_ShouldReturnValidHeader()
        {
            // Arrange
            var tempFile = Path.GetTempFileName();
            
            try
            {
                var result = AAFFactory.OpenNewModify(tempFile, out var file);
                Assert.Equal(AAFResult.Success, result);
                
                using (file)
                {
                    // Act
                    result = file.GetHeader(out var header);
                    
                    // Assert
                    Assert.Equal(AAFResult.Success, result);
                    Assert.NotNull(header);
                    
                    // Test header operations
                    result = header.CountMobs(out var mobCount);
                    Assert.Equal(AAFResult.Success, result);
                    Assert.Equal(0u, mobCount);
                }
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }
    }

    /// <summary>
    /// Unit tests for AAF Mob operations
    /// </summary>
    public class AAFMobTests
    {
        [Fact]
        public void CreateMob_ShouldReturnValidMob()
        {
            // Arrange & Act
            var result = AAFFactory.CreateMob(out var mob);
            
            // Assert
            Assert.Equal(AAFResult.Success, result);
            Assert.NotNull(mob);
            
            // Test mob properties
            result = mob.GetMobID(out var mobID);
            Assert.Equal(AAFResult.Success, result);
            Assert.NotEqual(Guid.Empty, mobID.Material);
        }

        [Fact]
        public void SetAndGetMobName_ShouldWork()
        {
            // Arrange
            var result = AAFFactory.CreateMob(out var mob);
            Assert.Equal(AAFResult.Success, result);
            
            var testName = "Test Mob Name";
            
            // Act
            result = mob.SetName(testName);
            Assert.Equal(AAFResult.Success, result);
            
            result = mob.GetName(out var retrievedName);
            
            // Assert
            Assert.Equal(AAFResult.Success, result);
            Assert.Equal(testName, retrievedName);
        }

        [Fact]
        public void SetAndGetMobTimes_ShouldWork()
        {
            // Arrange
            var result = AAFFactory.CreateMob(out var mob);
            Assert.Equal(AAFResult.Success, result);
            
            var testTime = new DateTime(2023, 12, 25, 10, 30, 45, DateTimeKind.Utc);
            
            // Act & Assert - Creation time
            result = mob.SetCreationTime(testTime);
            Assert.Equal(AAFResult.Success, result);
            
            result = mob.GetCreationTime(out var retrievedCreationTime);
            Assert.Equal(AAFResult.Success, result);
            Assert.Equal(testTime, retrievedCreationTime);
            
            // Act & Assert - Modification time
            result = mob.SetModificationTime(testTime);
            Assert.Equal(AAFResult.Success, result);
            
            result = mob.GetModificationTime(out var retrievedModTime);
            Assert.Equal(AAFResult.Success, result);
            Assert.Equal(testTime, retrievedModTime);
        }
    }

    /// <summary>
    /// Unit tests for AAF Header operations
    /// </summary>
    public class AAFHeaderTests
    {
        [Fact]
        public void AddAndLookupMob_ShouldWork()
        {
            // Arrange
            var tempFile = Path.GetTempFileName();
            
            try
            {
                var result = AAFFactory.OpenNewModify(tempFile, out var file);
                Assert.Equal(AAFResult.Success, result);
                
                using (file)
                {
                    result = file.GetHeader(out var header);
                    Assert.Equal(AAFResult.Success, result);
                    
                    result = AAFFactory.CreateMob(out var mob);
                    Assert.Equal(AAFResult.Success, result);
                    
                    result = mob.GetMobID(out var mobID);
                    Assert.Equal(AAFResult.Success, result);
                    
                    // Act
                    result = header.AddMob(mob);
                    Assert.Equal(AAFResult.Success, result);
                    
                    // Assert
                    result = header.LookupMob(mobID, out var foundMob);
                    Assert.Equal(AAFResult.Success, result);
                    Assert.NotNull(foundMob);
                    Assert.Same(mob, foundMob);
                    
                    // Test mob count
                    result = header.CountMobs(out var mobCount);
                    Assert.Equal(AAFResult.Success, result);
                    Assert.Equal(1u, mobCount);
                }
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public void AddDuplicateMob_ShouldReturnError()
        {
            // Arrange
            var tempFile = Path.GetTempFileName();
            
            try
            {
                var result = AAFFactory.OpenNewModify(tempFile, out var file);
                using (file)
                {
                    result = file.GetHeader(out var header);
                    result = AAFFactory.CreateMob(out var mob);
                    
                    // Act - Add mob twice
                    result = header.AddMob(mob);
                    Assert.Equal(AAFResult.Success, result);
                    
                    result = header.AddMob(mob);
                    
                    // Assert
                    Assert.Equal(AAFResult.ObjectAlreadyExists, result);
                }
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }
    }

    /// <summary>
    /// Unit tests for AAF data types
    /// </summary>
    public class AAFTypesTests
    {
        [Fact]
        public void Rational_ShouldCalculateCorrectly()
        {
            // Arrange & Act
            var rational = new Rational(3, 4);
            
            // Assert
            Assert.Equal(3, rational.Numerator);
            Assert.Equal(4, rational.Denominator);
            Assert.Equal(0.75, rational.ToDouble());
            Assert.Equal("3/4", rational.ToString());
        }

        [Fact]
        public void MobID_Equality_ShouldWork()
        {
            // Arrange
            var mobID1 = AAFFactory.GenerateMobID();
            var mobID2 = mobID1; // Same struct
            var mobID3 = AAFFactory.GenerateMobID(); // Different
            
            // Act & Assert
            Assert.True(mobID1.Equals(mobID2));
            Assert.True(mobID1 == mobID2);
            Assert.False(mobID1.Equals(mobID3));
            Assert.False(mobID1 == mobID3);
        }

        [Fact]
        public void ProductVersion_ShouldFormatCorrectly()
        {
            // Arrange & Act
            var version = new ProductVersion(1, 2, 3, 4, 5);
            
            // Assert
            Assert.Equal("1.2.3.4 (5)", version.ToString());
        }
    }
}