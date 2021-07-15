// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.IO;

namespace AWS.Deploy.Common.IO
{
    public interface IDirectoryManager
    {
        DirectoryInfo CreateDirectory(string path);
        DirectoryInfo GetDirectoryInfo(string path);
        bool Exists(string path);
        string[] GetFiles(string path, string? searchPattern = null, SearchOption searchOption = SearchOption.TopDirectoryOnly);
        string[] GetDirectories(string path, string? searchPattern = null, SearchOption searchOption = SearchOption.TopDirectoryOnly);
        bool IsEmpty(string path);
        bool ExistsInsideDirectory(string parentDirectoryPath, string childPath);
        void Delete(string path, bool recursive = false);
        string GetRelativePath(string referenceFullPath, string targetFullPath);
    }

    public class DirectoryManager : IDirectoryManager
    {
        public DirectoryInfo CreateDirectory(string path)
        {
            try
            {
                return Directory.CreateDirectory(path);
            }
            catch (Exception ex)
            {
                throw new FailedToCreateDirectoryException($"Failed to create a directory at path - {path}", ex);
            } 
        }

        public DirectoryInfo GetDirectoryInfo(string path)
        {
            try
            {
                return new DirectoryInfo(path);
            }
            catch (Exception ex)
            {
                throw new FailedToFindDirectoryInfo($"Failed to find directory info for the path - {path}", ex);
            }
        }

        public bool Exists(string path) => Directory.Exists(path);

        public string[] GetFiles(string path, string? searchPattern = null, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            try
            {
                return Directory.GetFiles(path, searchPattern ?? "*", searchOption);
            }
            catch (Exception ex)
            {
                throw new FailedToRetrieveFilesException($"Failed to retrieve files inside the specified directory path - {path}", ex);
            }
        }

        public string[] GetDirectories(string path, string? searchPattern = null, SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            try
            {
                return Directory.GetDirectories(path, searchPattern ?? "*", searchOption);
            }
            catch (Exception ex)
            {
                throw new FailedToRetrieveDirectoriesException($"Failed to retrieve directories inside the specified directory path - {path}", ex);
            }
        }

        public bool IsEmpty(string path) => GetFiles(path).Length == 0 && GetDirectories(path).Length == 0;

        public bool ExistsInsideDirectory(string parentDirectoryPath, string childPath)
        {
            var parentDirectoryFullPath = GetDirectoryInfo(parentDirectoryPath).FullName;
            var childFullPath = GetDirectoryInfo(childPath).FullName;
            return childFullPath.Contains(parentDirectoryFullPath + Path.DirectorySeparatorChar, StringComparison.InvariantCulture);
        }

        public void Delete(string path, bool recursive = false)
        {
            try
            {
                Directory.Delete(path, recursive);
            }
            catch (Exception ex)
            {
                throw new FailedToDeleteDirectoryException($"Failed to delete the directory at the specified path - {path}", ex);
            }
        }

        public string GetRelativePath(string referenceFullPath, string targetFullPath)
        {
            try
            {
               return Path.GetRelativePath(referenceFullPath, targetFullPath);
            }
            catch (Exception ex)
            {
                throw new FailedToFindRelativePathException("Failed to find a relative path " +
                    $"from '{referenceFullPath}' to '{targetFullPath}'", ex);
            }
        }
    }
}
