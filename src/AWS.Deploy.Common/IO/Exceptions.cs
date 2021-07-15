// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Text;

namespace AWS.Deploy.Common.IO
{
    /// <summary>
    /// Exception thrown if failed to create a directory at a specified path.
    /// </summary>
    [AWSDeploymentExpectedException]
    public class FailedToCreateDirectoryException : Exception
    {
        public FailedToCreateDirectoryException(string message, Exception? innerException = null) : base(message, innerException) { }
    }

    /// <summary>
    /// Throw if failed to create an instance of the DirectoryInfo class for the specified string path.
    /// </summary>
    [AWSDeploymentExpectedException]
    public class FailedToFindDirectoryInfo : Exception
    {
        public FailedToFindDirectoryInfo(string message, Exception? innerException = null) : base(message, innerException) { }
    }

    /// <summary>
    /// Throw if failed to retrieve files inside a specified directory path.
    /// </summary>
    [AWSDeploymentExpectedException]
    public class FailedToRetrieveFilesException : Exception
    {
        public FailedToRetrieveFilesException(string message, Exception? innerException = null) : base(message, innerException) { }
    }

    /// <summary>
    /// Throw if failed to retrieve directories inside a specified directory path.
    /// </summary>
    [AWSDeploymentExpectedException]
    public class FailedToRetrieveDirectoriesException : Exception
    {
        public FailedToRetrieveDirectoriesException(string message, Exception? innerException = null) : base(message, innerException) { }
    }

    /// <summary>
    /// Throw if failed to delete a directory.
    /// </summary>
    [AWSDeploymentExpectedException]
    public class FailedToDeleteDirectoryException : Exception
    {
        public FailedToDeleteDirectoryException(string message, Exception? innerException = null) : base(message, innerException) { }
    }

    /// <summary>
    /// Throw if failed to find a relative path.
    /// </summary>
    [AWSDeploymentExpectedException]
    public class FailedToFindRelativePathException : Exception
    {
        public FailedToFindRelativePathException(string message, Exception? innerException = null) : base(message, innerException) { }
    }
}
