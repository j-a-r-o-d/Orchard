using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Orchard.FileSystems.Media;

namespace Orchard.Azure.Services.FileSystems {

    public class AzureFileSystem {

        public const string FolderEntry = "$$$ORCHARD$$$.$$$";

        private readonly bool _isPrivate;
        private readonly IMimeTypeProvider _mimeTypeProvider;

        protected string _root;
        protected string _absoluteRoot;
        protected string _publicHostName;

        private BlobServiceClient _blobServiceClient;
        private BlobContainerClient _containerClient;

        public string StorageConnectionString {
            get;
            protected set;
        }

        public string ContainerName {
            get;
            protected set;
        }

        public BlobServiceClient BlobServiceClient {
            get {
                EnsureInitialized();
                return _blobServiceClient;
            }
        }

        public BlobContainerClient Container {
            get {
                EnsureInitialized();
                return _containerClient;
            }
        }

        public AzureFileSystem(string storageConnectionString, string containerName, string root, bool isPrivate, IMimeTypeProvider mimeTypeProvider, string publicHostName = null) {
            _isPrivate = isPrivate;
            _mimeTypeProvider = mimeTypeProvider;
            StorageConnectionString = storageConnectionString;
            ContainerName = containerName;
            _root = String.IsNullOrEmpty(root) ? "" : root + "/";
            _publicHostName = publicHostName;
        }

        protected void EnsureInitialized() {
            if (_blobServiceClient != null) {
                return;
            }

            _blobServiceClient = new BlobServiceClient(StorageConnectionString);
            _containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);

            var accessType = _isPrivate ? PublicAccessType.None : PublicAccessType.Blob;
            _containerClient.CreateIfNotExists(accessType);

            _absoluteRoot = Combine(Combine(_containerClient.Uri.AbsoluteUri, ContainerName), _root);
            // Recompute using the service URI so it does not double-include the container name
            _absoluteRoot = Combine(_blobServiceClient.Uri.AbsoluteUri.TrimEnd('/') + "/" + ContainerName, _root);
        }

        private static string ConvertToRelativeUriPath(string path) {
            var newPath = path.Replace(@"\", "/");

            if (newPath.StartsWith("/", StringComparison.OrdinalIgnoreCase) || newPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || newPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) {
                throw new ArgumentException("Path must be relative");
            }

            return newPath;
        }

        private static string GetFolderName(string path) => path.Substring(path.LastIndexOf('/') + 1);

        public string Combine(string path1, string path2) {
            if (path1 == null) {
                throw new ArgumentNullException("path1");
            }

            if (path2 == null) {
                throw new ArgumentNullException("path2");
            }

            if (String.IsNullOrEmpty(path2)) {
                return path1;
            }

            if (String.IsNullOrEmpty(path1)) {
                return path2;
            }

            if (path2.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || path2.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) {
                return path2;
            }

            return (path1.TrimEnd('/') + '/' + path2.TrimStart('/'));
        }

        public IStorageFile GetFile(string path) {
            path = ConvertToRelativeUriPath(path);
            Container.EnsureBlobExists(String.Concat(_root, path));
            return new AzureBlobFileStorage(Container.GetBlobClient(String.Concat(_root, path)), _absoluteRoot);
        }

        public bool FileExists(string path) {
            return Container.BlobExists(String.Concat(_root, path));
        }

        public bool FolderExists(string path) {
            return Container.DirectoryExists(String.Concat(_root, path));
        }

        public IEnumerable<IStorageFile> ListFiles(string path) {
            path = path ?? String.Empty;
            path = ConvertToRelativeUriPath(path);

            string prefix = Combine(Combine(ContainerName, _root), path);
            if (!prefix.EndsWith("/")) {
                prefix += "/";
            }

            // prefix for listing is relative to the container, not including container name
            string listPrefix = Combine(_root, path);
            if (!listPrefix.EndsWith("/")) {
                listPrefix += "/";
            }
            if (listPrefix == "/") listPrefix = "";

            return Container.GetBlobs(prefix: listPrefix)
                .Where(b => !b.Name.EndsWith(FolderEntry))
                .Select(b => new AzureBlobFileStorage(Container.GetBlobClient(b.Name), _absoluteRoot))
                .ToArray();
        }

        public IEnumerable<IStorageFolder> ListFolders(string path) {
            path = path ?? String.Empty;
            if (!String.IsNullOrEmpty(path)) {
                path = ConvertToRelativeUriPath(path);
            }

            string listPrefix = Combine(_root, path);
            if (!listPrefix.EndsWith("/")) {
                listPrefix += "/";
            }
            if (listPrefix == "/") listPrefix = "";

            // return root folders
            if (String.Concat(_root, path) == String.Empty) {
                return Container.GetBlobsByHierarchy(delimiter: "/", prefix: listPrefix)
                    .Where(item => item.IsPrefix)
                    .Select(item => new AzureBlobFolderStorage(item.Prefix, _absoluteRoot))
                    .ToList();
            }

            if (!Container.DirectoryExists(String.Concat(_root, path))) {
                try {
                    CreateFolder(path);
                }
                catch (Exception ex) {
                    throw new ArgumentException(string.Format("The folder could not be created at path: {0}. {1}",
                                                                path, ex));
                }
            }

            return Container.GetBlobsByHierarchy(delimiter: "/", prefix: listPrefix)
                .Where(item => item.IsPrefix)
                .Select(item => new AzureBlobFolderStorage(item.Prefix, _absoluteRoot))
                .ToList();
        }

        public bool TryCreateFolder(string path) {
            try {
                if (!Container.DirectoryExists(String.Concat(_root, path))) {
                    CreateFolder(path);
                    return true;
                }

                // return false to be consistent with FileSystemProvider's implementation
                return false;
            }
            catch {
                return false;
            }
        }

        public void CreateFolder(string path) {
            path = ConvertToRelativeUriPath(path);

            if (FileSystemStorageProvider.FolderNameContainsInvalidCharacters(GetFolderName(path))) {
                throw new InvalidNameCharacterException("The directory name contains invalid character(s)");
            }

            Container.EnsureDirectoryDoesNotExist(String.Concat(_root, path));

            // Creating a virtually hidden file to make the directory an existing concept
            CreateFile(Combine(path, FolderEntry));

            int lastIndex;
            while ((lastIndex = path.LastIndexOf('/')) > 0) {
                path = path.Substring(0, lastIndex);
                if (!Container.DirectoryExists(String.Concat(_root, path))) {
                    CreateFile(Combine(path, FolderEntry));
                }
            }
        }

        public void DeleteFolder(string path) {
            path = ConvertToRelativeUriPath(path);

            Container.EnsureDirectoryExists(String.Concat(_root, path));

            string listPrefix = String.Concat(_root, path);
            if (!listPrefix.EndsWith("/")) listPrefix += "/";

            foreach (var blobItem in Container.GetBlobsByHierarchy(delimiter: "/", prefix: listPrefix)) {
                if (blobItem.IsBlob) {
                    Container.GetBlobClient(blobItem.Blob.Name).Delete();
                }
                if (blobItem.IsPrefix) {
                    // Strip container-relative prefix back to a path relative to _root
                    var subPath = blobItem.Prefix.Substring(_root.Length).TrimEnd('/');
                    DeleteFolder(subPath);
                }
            }
        }

        public void RenameFolder(string path, string newPath) {
            path = ConvertToRelativeUriPath(path);
            newPath = ConvertToRelativeUriPath(newPath);

            if (FileSystemStorageProvider.FolderNameContainsInvalidCharacters(GetFolderName(newPath))) {
                throw new InvalidNameCharacterException("The new directory name contains invalid character(s)");
            }

            // Workaround: renaming a folder by only changing the casing corrupts all the files in the folder.
            if (path.Equals(newPath, StringComparison.OrdinalIgnoreCase)) {
                var tempPath = Guid.NewGuid().ToString() + "/";
                RenameFolder(path, tempPath);
                path = tempPath;
            }

            if (!path.EndsWith("/")) path += "/";
            if (!newPath.EndsWith("/")) newPath += "/";

            string listPrefix = _root + path;
            foreach (var blobItem in Container.GetBlobsByHierarchy(delimiter: "/", prefix: listPrefix)) {
                if (blobItem.IsBlob) {
                    string blobName = blobItem.Blob.Name;
                    string filename = Path.GetFileName(blobName);
                    string source = path + filename;
                    string destination = newPath + filename;
                    RenameFile(source, destination);
                }
                if (blobItem.IsPrefix) {
                    string foldername = blobItem.Prefix.Substring((_root + path).Length);
                    string source = path + foldername;
                    string destination = newPath + foldername;
                    RenameFolder(source, destination);
                }
            }
        }

        public void DeleteFile(string path) {
            path = ConvertToRelativeUriPath(path);
            Container.EnsureBlobExists(Combine(_root, path));
            Container.GetBlobClient(Combine(_root, path)).DeleteIfExists();
        }

        public void RenameFile(string path, string newPath) {
            path = ConvertToRelativeUriPath(path);
            newPath = ConvertToRelativeUriPath(newPath);

            if (FileSystemStorageProvider.FileNameContainsInvalidCharacters(Path.GetFileName(newPath))) {
                throw new InvalidNameCharacterException("The new file name contains invalid character(s)");
            }

            Container.EnsureBlobExists(String.Concat(_root, path));
            Container.EnsureBlobDoesNotExist(String.Concat(_root, newPath));

            var sourceBlob = Container.GetBlobClient(String.Concat(_root, path));
            var destBlob = Container.GetBlobClient(String.Concat(_root, newPath));
            var copyOperation = destBlob.StartCopyFromUri(sourceBlob.Uri);
            copyOperation.WaitForCompletion();
            sourceBlob.Delete();
        }

        public void CopyFile(string path, string newPath) {
            path = ConvertToRelativeUriPath(path);
            newPath = ConvertToRelativeUriPath(newPath);

            Container.EnsureBlobExists(String.Concat(_root, path));
            Container.EnsureBlobDoesNotExist(String.Concat(_root, newPath));

            var sourceBlob = Container.GetBlobClient(String.Concat(_root, path));
            var destBlob = Container.GetBlobClient(String.Concat(_root, newPath));
            var copyOperation = destBlob.StartCopyFromUri(sourceBlob.Uri);
            copyOperation.WaitForCompletion();
        }

        public IStorageFile CreateFile(string path) {
            path = ConvertToRelativeUriPath(path);

            if (FileSystemStorageProvider.FileNameContainsInvalidCharacters(Path.GetFileName(path))) {
                throw new InvalidNameCharacterException("The file name contains invalid character(s)");
            }

            if (Container.BlobExists(String.Concat(_root, path))) {
                throw new ArgumentException("File " + path + " already exists");
            }

            // create all folder entries in the hierarchy
            int lastIndex;
            var localPath = path;
            while ((lastIndex = localPath.LastIndexOf('/')) > 0) {
                localPath = localPath.Substring(0, lastIndex);
                var folderBlob = Container.GetBlobClient(String.Concat(_root, Combine(localPath, FolderEntry)));
                folderBlob.Upload(new MemoryStream(Array.Empty<byte>()), overwrite: true);
            }

            var blob = Container.GetBlobClient(String.Concat(_root, path));
            var headers = new BlobHttpHeaders();
            var contentType = _mimeTypeProvider.GetMimeType(path);
            if (!String.IsNullOrWhiteSpace(contentType)) {
                headers.ContentType = contentType;
            }
            blob.Upload(new MemoryStream(Array.Empty<byte>()), overwrite: true);
            if (!String.IsNullOrWhiteSpace(contentType)) {
                blob.SetHttpHeaders(headers);
            }
            return new AzureBlobFileStorage(blob, _absoluteRoot);
        }

        public string GetPublicUrl(string path) {
            path = ConvertToRelativeUriPath(path);
            var blobUri = Container.GetBlobClient(String.Concat(_root, path)).Uri;
            var uriBuilder = new UriBuilder(blobUri);
            if (!string.IsNullOrEmpty(_publicHostName)) uriBuilder.Host = _publicHostName;
            return uriBuilder.Uri.ToString();
        }

        private class AzureBlobFileStorage : IStorageFile {
            private readonly BlobClient _blob;
            private readonly string _rootPath;

            public AzureBlobFileStorage(BlobClient blob, string rootPath) {
                _blob = blob;
                _rootPath = rootPath;
            }

            public string GetPath() {
                return _blob.Uri.ToString().Substring(_rootPath.Length).Trim('/');
            }

            public string GetName() {
                return Path.GetFileName(GetPath());
            }

            public long GetSize() {
                var properties = _blob.GetProperties();
                return properties.Value.ContentLength;
            }

            public DateTime GetLastUpdated() {
                var properties = _blob.GetProperties();
                return properties.Value.LastModified.DateTime;
            }

            public string GetFileType() {
                return Path.GetExtension(GetPath());
            }

            public Stream OpenRead() {
                return _blob.OpenRead();
            }

            public Stream OpenWrite() {
                return _blob.OpenWrite(overwrite: true);
            }

            public Stream CreateFile() {
                // Truncate: delete and recreate, then return a write stream
                _blob.DeleteIfExists();
                _blob.Upload(new MemoryStream(Array.Empty<byte>()), overwrite: true);
                return OpenWrite();
            }
        }

        private class AzureBlobFolderStorage : IStorageFolder {
            private readonly string _prefix;
            private readonly string _rootPath;

            public AzureBlobFolderStorage(string prefix, string rootPath) {
                _prefix = prefix.TrimEnd('/');
                _rootPath = rootPath;
            }

            public string GetName() => GetFolderName(GetPath());

            public string GetPath() {
                // _rootPath ends with the container base URI; strip to get relative path
                // _prefix is container-relative, e.g. "root/subfolder/"
                return _prefix.Substring(_prefix.LastIndexOf('/') > 0
                    ? _prefix.Substring(0, _prefix.LastIndexOf('/')).Length + 1
                    : 0).Trim('/');
            }

            public long GetSize() {
                return 0; // Size calculation requires listing all blobs; return 0 for performance
            }

            public DateTime GetLastUpdated() {
                return DateTime.MinValue;
            }

            public IStorageFolder GetParent() {
                var trimmed = _prefix.TrimEnd('/');
                var lastSlash = trimmed.LastIndexOf('/');
                if (lastSlash >= 0) {
                    return new AzureBlobFolderStorage(trimmed.Substring(0, lastSlash) + "/", _rootPath);
                }
                throw new ArgumentException("Directory " + _prefix + " does not have a parent directory");
            }
        }
    }
}
