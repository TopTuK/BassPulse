using BassPulse.AppDomain.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.AppDomain.Models.AudioProject
{
    public static class AudioProjectFactory
    {
        private class AudioProjectBase : IAudioProjectBase
        {
            public int Id { get; init; }
            public string ProjectId { get; init; }
            public string Title { get; init; }
            public string Description { get; init; }
            public DateTime CreatedDate { get; init; }

            public AudioProjectBase(int id, string projectId, 
                string title, string description, 
                DateTime createdDate)
            {
                Id = id;
                ProjectId = projectId;
                Title = title;
                Description = description;
                CreatedDate = createdDate;
            }

            public AudioProjectBase(AudioProjectEntity dbProject)
            {
                Id = dbProject.Id;
                ProjectId = dbProject.ProjectId;
                Title = dbProject.Title;
                Description = dbProject.Description;
                CreatedDate = dbProject.CreatedDate;
            }
        }

        private class AudioProject : AudioProjectBase, IAudioProject
        {
            public string FileName { get; init; }
            public string FilePath { get; init; }
            public string WebPath { get; init; }


            public AudioProject(
                int id, string projectId, 
                string title, string description, 
                string fileName, string filePath, string webPath, 
                DateTime createdDate)
                : base(id, projectId, title, description, createdDate)
            {
                FileName = fileName;
                FilePath = filePath;
                WebPath = webPath;
            }

            public AudioProject(AudioProjectEntity dbProject)
                : base(dbProject)
            {
                FileName = dbProject.FileName;
                FilePath = dbProject.FilePath;
                WebPath = dbProject.WebPath;
            }
        }

        public static IAudioProject CreateAudioProject(AudioProjectEntity dbProject)
        {
            return new AudioProject(dbProject);
        }

        public static IAudioProjectBase CreateAudioProject(
            int id, string projectId,
            string title, string description,
            DateTime createdDate)
        {
            return new AudioProjectBase(id, projectId, title, description, createdDate);
        }

        public static IAudioProject CreateAudioProject(
            int id, string projectId,
            string title, string description,
            string fileName, string filePath, string webPath,
            DateTime createdDate)
        {
            return new AudioProject(id, projectId, title, description, fileName, filePath, webPath, createdDate);
        }
    }
}
