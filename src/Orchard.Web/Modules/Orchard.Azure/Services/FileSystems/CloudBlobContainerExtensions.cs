using System;
using System.Linq;
using Azure.Storage.Blobs;

namespace Orchard.Azure.Services.FileSystems {

    public static class CloudBlobContainerExtensions {

        public static bool BlobExists(this BlobContainerClient container, string path) {
            if (String.IsNullOrEmpty(path) || path.Trim() == String.Empty)
                throw new ArgumentException("Path can't be empty");
            return container.GetBlobClient(path).Exists();
        }

        public static void EnsureBlobExists(this BlobContainerClient container, string path) {
            if (!BlobExists(container, path)) {
                throw new ArgumentException("File " + path + " does not exist");
            }
        }

        public static void EnsureBlobDoesNotExist(this BlobContainerClient container, string path) {
            if (BlobExists(container, path)) {
                throw new ArgumentException("File " + path + " already exists");
            }
        }

        public static bool DirectoryExists(this BlobContainerClient container, string path) {
            if (String.IsNullOrEmpty(path) || path.Trim() == String.Empty) {
                throw new ArgumentException("Path can't be empty");
            }

            string prefix = path.TrimEnd('/') + "/";
            return container.GetBlobs(prefix: prefix).Any();
        }

        public static void EnsureDirectoryExists(this BlobContainerClient container, string path) {
            if (!DirectoryExists(container, path)) {
                throw new ArgumentException("Directory " + path + " does not exist");
            }
        }

        public static void EnsureDirectoryDoesNotExist(this BlobContainerClient container, string path) {
            if (DirectoryExists(container, path)) {
                throw new ArgumentException("Directory " + path + " already exists");
            }
        }
    }
}
