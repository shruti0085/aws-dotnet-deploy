// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AWS.Deploy.Common.IO;
using Newtonsoft.Json;

namespace AWS.Deploy.Common.DeploymentManifest
{
    /// <summary>
    /// This class contains the helper methods to update the deployment manifest file
    /// that keeps track of the save CDK deployment projects.
    /// </summary>
    public class DeploymentManifestDriver
    {
        private readonly IDirectoryManager _directoryManager;
        private readonly IFileManager _fileManager;
        private readonly string _targetApplicationFullPath;
        private readonly string _saveCdkDirectoryFullPath;

        public DeploymentManifestDriver(string targetApplicationFullPath, string saveCdkDirectoryFullPath)
        {
            _directoryManager = new DirectoryManager();
            _fileManager = new FileManager();
            _targetApplicationFullPath = targetApplicationFullPath;
            _saveCdkDirectoryFullPath = saveCdkDirectoryFullPath;
        }

        /// <summary>
        /// This method updates the deployment manifest json file by adding the directory path at which the CDK deployment project is saved.
        /// If the manifest file does not exists then a new file is generated.
        /// </summary>
        /// <returns></returns>
        public async Task UpdateDeploymentManifestFile()
        {
            var deploymentManifestFilePath = GetDeploymentManifestFilePath();
            var saveCdkDirectoryRelativePath = _directoryManager.GetRelativePath(_targetApplicationFullPath, _saveCdkDirectoryFullPath);

            DeploymentManifestModel deploymentManifestModel;
            
            if (_fileManager.Exists(deploymentManifestFilePath))
            {
                deploymentManifestModel = await ReadManifestFile(deploymentManifestFilePath);
                deploymentManifestModel.DeploymentManifestEntries.Add(new DeploymentManifestEntry(saveCdkDirectoryRelativePath));
            }
            else
            {
                var deploymentManifestEntries = new List<DeploymentManifestEntry> { new DeploymentManifestEntry(saveCdkDirectoryRelativePath) };
                deploymentManifestModel = new DeploymentManifestModel(deploymentManifestEntries);
            }

            var manifestFileJsonString = SerializeManifestModel(deploymentManifestModel);
            await _fileManager.WriteAllTextAsync(deploymentManifestFilePath, manifestFileJsonString);
        }

        /// <summary>
        /// This method parses the deployment-manifest file into a <see cref="DeploymentManifestModel"/>
        /// </summary>
        /// <param name="filePath">The path to the deployment-manifest file</param>
        /// <returns>An instance of <see cref="DeploymentManifestModel"/></returns>
        private async Task<DeploymentManifestModel> ReadManifestFile(string filePath)
        {
            try
            {
                var manifestFilejsonString = await _fileManager.ReadAllTextAsync(filePath);
                return JsonConvert.DeserializeObject<DeploymentManifestModel>(manifestFilejsonString);
            }
            catch (Exception ex)
            {
                throw new FailedToUpdateDeploymentManifestFileException("An error occured while trying to " +
                    "while trying to read and deserialize the deployment manifest file", ex);
            }
        }

        /// <summary>
        /// This method parses the <see cref="DeploymentManifestModel"/> into a string
        /// </summary>
        /// <param name="deploymentManifestModel"><see cref="DeploymentManifestModel"/></param>
        /// <returns>A formatted string representation of <see cref="DeploymentManifestModel"></returns>
        private string SerializeManifestModel(DeploymentManifestModel deploymentManifestModel)
        {
            try
            {
                return JsonConvert.SerializeObject(deploymentManifestModel, Formatting.Indented);
            }
            catch (Exception ex)
            {
                throw new FailedToUpdateDeploymentManifestFileException("An error occured while trying to " +
                    $"serialize the {nameof(deploymentManifestModel)} into a JSON string", ex);
            }
        }

        /// <summary>
        /// This method returns the path at which the deployment-manifest file will be stored.
        /// </summary>
        /// <returns>The path to the deployment-manifest file.</returns>
        private string GetDeploymentManifestFilePath()
        {
            var projectDirectoryFullPath = _directoryManager.GetDirectoryInfo(_targetApplicationFullPath).Parent.FullName;
            var deploymentManifestFileFullPath = Path.Combine(projectDirectoryFullPath, "aws-deployments.json");
            return deploymentManifestFileFullPath;
        }
    }
}
