using AI_Workforce_HR_Assistant.Application_Layer.DTOs;
using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Models.ServiceModels;
using AI_Workforce_HR_Assistant.Repositories.FileRepository;
using AI_Workforce_HR_Assistant.Repositories.ProjectJobDescriptionRepository;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace AI_Workforce_HR_Assistant.Services.JobDescriptionsService
{
    public class Workflow2_AdvancedCopilotCapabilitiesAssessmentService
    {
        private readonly IFileRepository _fileRepository;
        private readonly IValidator<IFormFile> _fileValidator;
        private readonly JobDescriptionInferenceAgents _agents;
        private readonly BlobStorageService _blobStorageService;
        private readonly IProjectJobDescriptionRepository _repository;
        private readonly ILogger<JobDescriptionDownloadService> _logger;

        public Workflow2_AdvancedCopilotCapabilitiesAssessmentService(
            IFileRepository fileRepository,
            IValidator<IFormFile> fileValidator,
            JobDescriptionInferenceAgents agents,
            BlobStorageService blobStorageService,
            ILogger<JobDescriptionDownloadService> logger,
            IProjectJobDescriptionRepository jobDescriptionRepository
        )
        {
            _blobStorageService = blobStorageService;
            _repository = jobDescriptionRepository;
            _fileRepository = fileRepository;
            _fileValidator = fileValidator;
            _agents = agents;
            _logger = logger;
        }

        public async Task<IActionResult> CreateBatchJobDescriptions(JobDescriptionsRequest request)
        {

            FluentValidation.Results.ValidationResult validationResult = await _fileValidator.ValidateAsync(request.File);
            if (!validationResult.IsValid)
            {
                _logger.LogError("uploaded file is invalid", validationResult.Errors.ToArray());
                return new BadRequestResult();
            }
            string tempFilePath = await _fileRepository.SaveTemporaryFileAsync(request.File);
            try
            {
                string containerName = "csv-uploads";
                string projectId = request.ProjectId.Trim();
                DateTime uploadDate = DateTime.UtcNow;
                // Upload to Azure Blob Storage under project-specific folder
                await _blobStorageService.UploadFileAsync(tempFilePath, containerName, projectId, uploadDate);
                var headers = new List<string> { };
                var results = new List<object>();
                using var reader = new StreamReader(tempFilePath);
                int lineNumber = 0;
                var (endpointId, templateId) = await _agents.preflightConfiguration(request.ProjectId);

                string batchId = $"{Guid.NewGuid():N}";

                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();
                    lineNumber++;
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    if (lineNumber == 1)
                    {
                        headers = line.Split(',').ToList();
                        continue;
                    }


                    var columns = line.Split(',');
                    if (columns.Length < 5)
                    {
                        results.Add(new { lineNumber, error = "Invalid header row format. 'Department', 'Team Name', 'Role Title', 'Grade' and 'User JD Description Context' required." });
                        continue;
                    }

                    string department = columns[0].Trim();
                    string teamName = columns[1].Trim();
                    string roleTitle = columns[2].Trim();
                    string grade = columns[3].Trim();
                    string userDescriptionContext = columns[4].Trim();


                    var index = 0;
                    List<JobAttributes> profile = [];
                    headers.ForEach(item =>
                        profile.Add(new JobAttributes { Key = item, Value = columns[index++].Trim() }
                    ));


                    string skills = "";
                    string tasks = "";
                    string assessment = "";
                    string error = "";
                    string jobDescriptionId = "";
                    string jobDecsriptionText = "";

                    try
                    {
                        (jobDescriptionId, jobDecsriptionText) = await _agents.GenerateDescriptionDetailsAsync(projectId, profile);
                        skills = await _agents.GenerateSkillsAsync(projectId, jobDescriptionId, jobDecsriptionText);
                        var (tasksContent, taskSummaries) = await _agents.GenerateTasks3Async(projectId, jobDescriptionId, jobDecsriptionText);
                        tasks = tasksContent;
                        assessment = await _agents.GenerateAdvancedCopilotCapabilitiesAssessmentAsync(projectId, jobDescriptionId, taskSummaries, roleTitle);

                        //TODO :: saving each response individually (this is a temp workaround)
                        await _repository.CreateJobDescriptionAsync(projectId, new NewJobDescription
                        {
                            Title = profile.FirstOrDefault(attr => attr.Key.ToLower().Contains("role") || attr.Key.ToLower().Contains("title"))?.Value,
                            Department = profile.FirstOrDefault(attr => attr.Key.ToLower().Contains("department"))?.Value,
                            Grade = profile.FirstOrDefault(attr => attr.Key.ToLower().Contains("grade"))?.Value,
                            Team = profile.FirstOrDefault(attr => attr.Key.ToLower().Contains("team"))?.Value,
                            JobDescription = jobDecsriptionText,
                            BatchId = batchId,
                            JobProfile = profile,
                            Skills = skills,
                            Tasks = tasks,
                            Assessment = assessment
                        });
                    }
                    catch (Exception ex)
                    {
                        error = ex.Message;
                    }
                    results.Add(new
                    {
                        tasks,
                        skills,
                        assessment,
                        jobDescriptionId,
                        jobDecsriptionText,
                        error
                    });

                }
                return new OkObjectResult(results);
            }
            catch (Exception ex)
            {
                _logger.LogError($"failed to save and/or read file contents - {ex.Message}");
                return new StatusCodeResult(500);
            }
            finally
            {
                await _fileRepository.DeleteTemporaryFileAsync(tempFilePath);
            }
        }
    }
}

