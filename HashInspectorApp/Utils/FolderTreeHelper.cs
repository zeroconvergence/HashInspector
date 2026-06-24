using HashInspectorApp.Models;
using HashInspectorApp.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashInspectorApp.Utils
{
    public class FolderTreeHelper
    {
        private readonly HashContext _hashContext;

        public FolderTreeHelper(HashContext hashContext)
        {
            _hashContext = hashContext;
        }

        public FolderTreeNode BuildTree(string folderPath)
        {
            var dir = new DirectoryInfo(folderPath);
            return BuildDirectory(dir);
        }

        private FolderTreeNode BuildDirectory(DirectoryInfo dir)
        {
            var node = new FolderTreeNode
            {
                Name = dir.Name,
                FullPath = dir.FullName,
                IsFile = false,
                LastModified = dir.LastWriteTime
            };

            foreach (var file in dir.GetFiles())
            {
                node.Children.Add(new FolderTreeNode
                {
                    Name = file.Name,
                    FullPath = file.FullName,
                    IsFile = true,
                    Size = file.Length,
                    LastModified = file.LastWriteTime,
                    Hash = _hashContext.ComputeHash(file.FullName)
                });
            }

            foreach (var sub in dir.GetDirectories())
            {
                node.Children.Add(BuildDirectory(sub));
            }

            return node;
        }
    }
}