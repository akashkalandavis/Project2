using AI_Workforce_HR_Assistant.Models.ServiceModels;
using AI_Workforce_HR_Assistant.Repositories.ProjectJobDescriptionRepository;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace AI_Workforce_HR_Assistant.Services.JobDescriptionsService
{
    public class JobDescriptionDetails
    {
        private readonly IProjectJobDescriptionRepository _repository;
        private readonly ILogger<JobDescriptionDetails> _logger;

        public JobDescriptionDetails(IProjectJobDescriptionRepository jobDescriptionRepository, ILogger<JobDescriptionDetails> logger)
        {
            _repository = jobDescriptionRepository;
            _logger = logger;
        }

        public async Task<DetailedJobDescriptionView?> GetSingleDetailedJobDescriptionAsync(string projectId, string jobProfileId)
        {
            try
            {
                var item = await _repository.GetProjectJobDescriptionAsync(projectId, jobProfileId);
                var data = new DetailedJobDescriptionView()
                {
                    ImpactAssessment = CreateTableObject(item.ImpactAssessment),
                    Skills = CreateTableObject(item.Skills),
                    Tasks = CreateTableObject(item.Tasks),
                    Description = item.Description,
                    Department = item.Department,
                    ProjectId = item.ProjectId,
                    BatchId = item.BatchId,
                    Grade = item.Grade,
                    Title = item.Title,
                    Team = item.Team,
                    Id = item.Id
                };
                return data;
            }
            catch (Exception error)
            {
                _logger.LogError($"Failed to fetch job description summary id {jobProfileId} for project {projectId}", error.Message);
                throw new Exception("Internal Server Error");
            }
        }

        public async Task<string?> DeleteSingleJobDescriptionAsync(string projectId, string jobProfileId)
        {
            try
            {
                //return await _repository.DeletejobdescriptionAsync(projectId, jobProfileId);
                return jobProfileId ;
            }
            catch (Exception error)
            {
                _logger.LogError($"Failed to fetch job description summary id {jobProfileId} for project {projectId}", error.Message);
                 throw new Exception("Internal Server Error");
            }
        }


        public TableMappedCSV? CreateTableObject(string? csvData)
        {
            if (string.IsNullOrEmpty(csvData)) 
                return null;

            List<string> documentLines = csvData.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            string[] headers = documentLines[0].Split(",");
            List<string[]> rowData = [];
            documentLines.Remove(documentLines[0]);

            documentLines.ForEach((line) => {
                if (!string.IsNullOrEmpty(line) || !line.Contains("```"))
                {
                    string[] rowCells = line.Split(",");
                    if(rowCells.Length > 2)
                        rowData.Add(rowCells);
                }
            });

            return new TableMappedCSV
            {
                Headers = headers,
                Rows = rowData
            };

        }
    }
}
