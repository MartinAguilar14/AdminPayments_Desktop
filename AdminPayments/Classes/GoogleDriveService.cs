using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace AdminPayments.Classes
{
    public class GoogleDriveService
    {
        private readonly DriveService _service;

        public GoogleDriveService()
        {
            UserCredential credential;

            using (var stream =
                new FileStream(
                    "client_secret.json",
                    FileMode.Open,
                    FileAccess.Read))
            {
                string credPath =
                    Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.ApplicationData),
                        "AdminPayments.Token"
                    );

                credential =
                    GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets.FromStream(stream).Secrets,
                        new[] { DriveService.Scope.Drive },
                        "user",
                        CancellationToken.None,
                        new FileDataStore(credPath, true)
                    ).Result;
            }

            _service = new DriveService(
                new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "CobranzaSync"
                });
        }

        public string BuscarCarpeta(string nombre, string parentId = null)
        {
            string query =
                $"mimeType='application/vnd.google-apps.folder' " +
                $"and name='{nombre}' " +
                $"and trashed=false";

            if (!string.IsNullOrEmpty(parentId))
            {
                query += $" and '{parentId}' in parents";
            }

            var request = _service.Files.List();

            request.Q = query;

            request.Fields = "files(id, name)";

            var result = request.Execute();

            return result.Files.FirstOrDefault()?.Id;
        }

        public string CrearCarpeta(string nombre, string parentId = null)
        {
            var metadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = nombre,
                MimeType = "application/vnd.google-apps.folder"
            };

            if (!string.IsNullOrEmpty(parentId))
            {
                metadata.Parents = new List<string>()
            {
                parentId
            };
            }

            var request = _service.Files.Create(metadata);

            request.Fields = "id";

            var folder = request.Execute();

            return folder.Id;
        }

        public string ObtenerOCrearCarpeta(string nombre, string parentId = null)
        {
            string folderId = BuscarCarpeta(nombre, parentId);

            if (string.IsNullOrEmpty(folderId))
            {
                folderId = CrearCarpeta(nombre, parentId);
            }

            return folderId;
        }

        public string SubirArchivo(string filePath, string folderId)
        {
            var metadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = Path.GetFileName(filePath),
                Parents = new List<string>()
                {
                    folderId
                }
            };

            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                var request = _service.Files.Create(
                    metadata,
                    stream,
                    "application/json"
                );

                request.Fields = "id";

                var result = request.Upload();

                if (result.Status != Google.Apis.Upload.UploadStatus.Completed)
                {
                    throw new Exception(
                        "Error al subir archivo: " +
                        result.Exception?.Message
                    );
                }

                var file = request.ResponseBody;

                if (file == null)
                {
                    throw new Exception(
                        "Google Drive no devolvió información del archivo."
                    );
                }

                return file.Id;
            }
        }

        public Google.Apis.Drive.v3.Data.File ObtenerUltimoArchivoJson(string folderId)
        {
            var request = _service.Files.List();

            request.Q =
                $"'{folderId}' in parents " +
                $"and mimeType='application/json' " +
                $"and trashed=false";

            request.OrderBy = "modifiedTime desc";

            request.PageSize = 1;

            request.Fields = "files(id,name,modifiedTime)";

            var result = request.Execute();

            return result.Files.FirstOrDefault();
        }

        public string DescargarArchivoTexto(string fileId)
        {
            using (var stream = new MemoryStream())
            {
                _service.Files.Get(fileId).Download(stream);

                stream.Position = 0;

                using (var reader =
                    new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        public void MoverArchivo(string fileId, string sourceFolderId, string destinationFolderId)
        {
            var file = new Google.Apis.Drive.v3.Data.File();

            var updateRequest = _service.Files.Update(file, fileId);

            updateRequest.AddParents = destinationFolderId;

            updateRequest.RemoveParents = sourceFolderId;

            updateRequest.Fields = "id, parents";

            updateRequest.Execute();
        }
    }
}
