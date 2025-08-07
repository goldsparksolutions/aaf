using System;

namespace AAF.Core.Implementation
{
    /// <summary>
    /// Basic implementation of IAAFMob interface
    /// </summary>
    public class AAFMob : IAAFMob
    {
        private MobID _mobID;
        private string _name;
        private DateTime _creationTime;
        private DateTime _modificationTime;

        public AAFMob(MobID mobID)
        {
            _mobID = mobID;
            _name = string.Empty;
            _creationTime = DateTime.UtcNow;
            _modificationTime = DateTime.UtcNow;
        }

        public AAFResult GetMobID(out MobID mobID)
        {
            mobID = _mobID;
            return AAFResult.Success;
        }

        public AAFResult SetMobID(MobID mobID)
        {
            _mobID = mobID;
            _modificationTime = DateTime.UtcNow;
            return AAFResult.Success;
        }

        public AAFResult GetName(out string name)
        {
            name = _name;
            return AAFResult.Success;
        }

        public AAFResult SetName(string name)
        {
            _name = name ?? string.Empty;
            _modificationTime = DateTime.UtcNow;
            return AAFResult.Success;
        }

        public AAFResult GetCreationTime(out DateTime creationTime)
        {
            creationTime = _creationTime;
            return AAFResult.Success;
        }

        public AAFResult SetCreationTime(DateTime creationTime)
        {
            _creationTime = creationTime;
            return AAFResult.Success;
        }

        public AAFResult GetModificationTime(out DateTime modTime)
        {
            modTime = _modificationTime;
            return AAFResult.Success;
        }

        public AAFResult SetModificationTime(DateTime modTime)
        {
            _modificationTime = modTime;
            return AAFResult.Success;
        }
    }
}