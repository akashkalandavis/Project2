using AI_Workforce_HR_Assistant.Models.DocumentModels;
using AI_Workforce_HR_Assistant.Models.ServiceModels;
using AI_Workforce_HR_Assistant.Repositories.AgentPromptsRepository;
using AI_Workforce_HR_Assistant.Repositories.ProjectJobDescriptionRepository;
using AI_Workforce_HR_Assistant.Repositories.ProjectsRepository;
using AI_Workforce_HR_Assistant.Repositories.SystemConfigurationsRepository;
using FluentValidation;
using System.Globalization;
using System.Text;
using System.Text.Json;
using static AI_Workforce_HR_Assistant.Application_Layer.Enums.Statuses;

namespace AI_Workforce_HR_Assistant.Services.JobDescriptionsService
{
    public class JobDescriptionInferenceAgents
    {
        private readonly ActiveAgentsPromts _agentPrompts;
        private readonly JobDescriptionTemplate _template;
        private static LLMEndpointDetails? _projectPreferedLLM;
        private readonly IProjectRepository _projectRepository;
        private readonly LLMInvocationService _invocationService;
        private readonly LLMEndpointRepository _endpointRepository;
        private readonly AgentPromtsRepository _agentPromptrepository;
        private readonly IProjectJobDescriptionRepository _repository;
        private readonly ILogger<JobDescriptionInferenceAgents> _logger;
        private readonly JobDescriptionTemplateRepository _templateRepositoy;

        public JobDescriptionInferenceAgents(
            IProjectRepository projectRepository,
            LLMInvocationService invocationService,
            LLMEndpointRepository endpointRepository,
            AgentPromtsRepository agentPromptrepository,
            ILogger<JobDescriptionInferenceAgents> logger,
            JobDescriptionTemplateRepository templateRepositoy,
            IProjectJobDescriptionRepository jobDescriptionRepository)
        {
            _agentPromptrepository = agentPromptrepository;
            _endpointRepository = endpointRepository;
            _invocationService = invocationService;
            _templateRepositoy = templateRepositoy;
            _repository = jobDescriptionRepository;
            _projectRepository = projectRepository;
            _logger = logger;


            _agentPrompts = _agentPromptrepository.GetActiveAgentPromtVersionsAsync().Result;
            _template = _templateRepositoy.GetActiveJobDescriptionTemplatesAsync().Result;
        }

        public async Task<(string endpointId, string templateId)> preflightConfiguration(string projectId)
        {
            //Check first if project has a prefered endpoint
            var enpointId = await _projectRepository.GetProjectLLMEndpointAsync(projectId);

            //Default to system default if project has not preferd LLM endpoint set
            var status = string.IsNullOrEmpty(enpointId) ? AgentStatus.Active : AgentStatus.Archived;
            _projectPreferedLLM = await _endpointRepository.GetActiveLLMEndpointAsync(status, enpointId);

            return (_projectPreferedLLM.Id, _template.Id);
        }


        public async Task<(string jobDescriptionId, string jobDescriptionText)> GenerateDescriptionDetailsAsync(string projectId, List<JobAttributes> profile)
        {
            var systemPrompt = _agentPrompts.Agent_1.SystemRole
                .Replace("{{JD_TEMPLATE}}", _template.TemplateContent, (StringComparison)CompareOptions.IgnoreCase);
            var userPrompt = _agentPrompts.Agent_1.UserRole;

            profile.ForEach(attr => {
                var target = string.Format("{{{0}}}", attr.Key); // "{{" + attr.Key + "}}";
                userPrompt = userPrompt.Replace(target, attr.Value, (StringComparison)CompareOptions.IgnoreCase);
            });

            string jobDescriptionText = await _invocationService.CallLLMAsync(
                new PromptDetail { SystemRole = systemPrompt, UserRole = userPrompt },
                _projectPreferedLLM
            );

            jobDescriptionText = jobDescriptionText.Replace("\n", "").Replace("\r", "").Trim();

            var jobDescriptionObject = new NewJobDescription
            {
                JobProfile = profile,
                JobDescription = jobDescriptionText
            };
            //var jobDescriptionId = await _repository.CreateJobDescriptionAsync(projectId, jobDescriptionObject);
            //return (jobDescriptionId, jobDescriptionText);
            return ("", jobDescriptionObject.JobDescription);
        }



        public async Task<string> GenerateSkillsAsync(string projectId, string jobDescriptionId, string jobDescription)
        {
            var systemPrompt = _agentPrompts.Agent_2.SystemRole;
            var userPrompt = _agentPrompts.Agent_2.UserRole.Replace("{{JD}}", jobDescription, (StringComparison)CompareOptions.IgnoreCase);

            string responseText = await _invocationService.CallLLMAsync(new PromptDetail
            {
                SystemRole = systemPrompt,
                UserRole = userPrompt
            }, _projectPreferedLLM);

            var lines = responseText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("Job,Function,Skill Name,Skill Definition,Skill Importance,Proficiency,Entry Definition,Intermediate Definition,Advanced Definition,Expert Definition");

            foreach (string line in lines)
            {
                var cleanedLine = string.Join(",", line.Split('|').Select(x => x.Trim().Replace(",", " ")));
                csvBuilder.AppendLine(cleanedLine);
            }

            var skillsObject = new JobDescriptionInference { Content = csvBuilder.ToString(), JobDescriptionId = jobDescriptionId };

            //return await _repository.AddProjectJobDescriptionSkillsAsync(projectId, skillsObject);
            return skillsObject.Content;
        }


        public async Task<string> GenerateTasksAsync(string projectId, string jobDescriptionId, string jobDescription)
        {
            var systemPrompt = _agentPrompts.Agent_3.SystemRole;
            var userPrompt = _agentPrompts.Agent_3.UserRole
                .Replace("{{JD}}", jobDescription, (StringComparison)CompareOptions.IgnoreCase).Replace("{{}}", jobDescription);

            string responseText = await _invocationService.CallLLMAsync(new PromptDetail
            {
                SystemRole = systemPrompt,
                UserRole = userPrompt
            }, _projectPreferedLLM);

            var lines = responseText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("Job,Sector,Task Name,Task Definition,Task Rationale,Total Gen AI automation percentage,Copilot (Mature) percentage automation,Rationale,Total Gen AI automation percentage,Rationale,Summarising Info percentage,Creating Content percentage,Code Generation percentage,Data Processing percentage,Calendar Management percentage,Translation percentage,Conversational Agents percentage");

            foreach (string line in lines)
            {
                var cleanedLine = string.Join(",", line.Split('|').Select(x => x.Trim().Replace(",", " ")));
                csvBuilder.AppendLine(cleanedLine);
            }

            var tasksObject = new JobDescriptionInference { Content = csvBuilder.ToString(), JobDescriptionId = jobDescriptionId };

            // return await _repository.AddProjectJobDescriptionTasksAsync(projectId, tasksObject);
            return tasksObject.Content;
        }

        public async Task<(string, List<TaskSummary> TaskSummaries)> GenerateTasks2Async(string projectId, string jobDescriptionId, string jobDescription)
        {
            var systemPrompt = _agentPrompts.Agent_3.SystemRole;
            var userPrompt = _agentPrompts.Agent_3.UserRole.Replace("{{JD}}", jobDescription, (StringComparison)CompareOptions.IgnoreCase).Replace("{{}}", jobDescription);

            string responseText = await _invocationService.CallLLMAsync(new PromptDetail
            {
                SystemRole = systemPrompt,
                UserRole = userPrompt
            }, _projectPreferedLLM);

            var lines = responseText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            var csvBuilder = new StringBuilder();
            //csvBuilder.AppendLine("Job,Sector,Task Name,Task Definition,Task Rationale,Total Gen AI automation percentage,Copilot (Mature) percentage automation,Rationale,Total Gen AI automation percentage,Rationale,Summarising Info percentage,Creating Content percentage,Code Generation percentage,Data Processing percentage,Calendar Management percentage,Translation percentage,Conversational Agents percentage");
            csvBuilder.AppendLine("Job,Sector,Task Name,Task Definition,Task Proportion,Copilot (Today) percentage automation,Copilot (Mature) percentage automation,Rationale,Total Gen AI automation percentage,Rationale,Summarising Info percentage,Creating Content percentage,Code Generation percentage,Data Interpretation percentage,Calendar Management percentage,Translation percentage,Conversational Agents percentage");
            var taskSummaries = new List<TaskSummary>();

            foreach (string line in lines)
            {
                //better clean up?
                var cleaned = line.Trim('|', ' ', '\t');
                var cells = line.Split('|').Select(x => x.Trim()).ToArray();

                // Task Name and Task Definition are at index 2 and 3
                if (cells.Length >= 4)
                {
                    taskSummaries.Add(new TaskSummary
                    {
                        TaskName = cells[2],
                        TaskDefinition = cells[3]
                    });
                }

                var cleanedLine = string.Join(",", cells.Select(x => x.Replace(",", " ")));
                csvBuilder.AppendLine(cleanedLine);
            }

            var tasksObject = new JobDescriptionInference { Content = csvBuilder.ToString(), JobDescriptionId = jobDescriptionId };

            // return await _repository.AddProjectJobDescriptionTasksAsync(projectId, tasksObject);

            return (tasksObject.Content, taskSummaries);
        }

        public async Task<(string, List<TaskSummary> TaskSummaries)> GenerateTasks3Async(string projectId, string jobDescriptionId, string jobDescription)
        {
            var systemPrompt = _agentPrompts.Agent_3.SystemRole;
            var userPrompt = _agentPrompts.Agent_3.UserRole.Replace("{{JD}}", jobDescription, (StringComparison)CompareOptions.IgnoreCase).Replace("{{}}", jobDescription);

            string responseText = await _invocationService.CallLLMAsync(new PromptDetail
            {
                SystemRole = systemPrompt,
                UserRole = userPrompt
            }, _projectPreferedLLM);

            var lines = responseText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            var csvBuilder = new StringBuilder();
            var taskSummaries = new List<TaskSummary>();

            int counter = 0;
            foreach (string line in lines)
            {
                counter++;
                var cleaned = line.Trim('|', ' ', '\t');
                var replaceComma = cleaned.Replace(',', ';');
                var cells = replaceComma.Split('|').Select(x => x.Trim()).ToArray();

                // Task Name and Task Definition are at index 2 and 3
                if (cells.Length >= 4 && counter > 1)
                {
                    taskSummaries.Add(new TaskSummary
                    {
                        TaskName = cells[2],
                        TaskDefinition = cells[3]
                    });
                }

                var replaceSlash = replaceComma.Replace('|', ',');
                csvBuilder.AppendLine(replaceSlash);
            }

            var tasksObject = new JobDescriptionInference { Content = csvBuilder.ToString(), JobDescriptionId = jobDescriptionId };

            // return await _repository.AddProjectJobDescriptionTasksAsync(projectId, tasksObject);

            return (tasksObject.Content, taskSummaries);
        }

        public async Task<string> GenerateAssessmentAsync(string projectId, string jobDescriptionId, List<TaskSummary> taskSummaries, string jobTitle)
        {

            var allCapabilityKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var allRows = new List<Dictionary<string, string>>();

            foreach (var task in taskSummaries)
            {
                for (int run = 1; run <= 5; run++)
                {

                    var systemPrompt = _agentPrompts.Agent_4.SystemRole;
                    var userPrompt = _agentPrompts.Agent_4.UserRole
                        .Replace("{{Role Title}}", jobTitle)
                        .Replace("{{Task Name}}", task.TaskName)
                        .Replace("{{Task Definition}}", task.TaskDefinition);

                    try
                    {
                        string responseText = await _invocationService.CallLLMAsync(new PromptDetail
                        {
                            SystemRole = systemPrompt,
                            UserRole = userPrompt
                        }, _projectPreferedLLM);

                        var json = JsonSerializer.Deserialize<JsonElement>(responseText);

                        var capabilities = json.GetProperty("Capabilities");

                        var row = new Dictionary<string, string>
                        {
                            ["Task Name"] = task.TaskName,
                            ["Task Definition"] = task.TaskDefinition,
                            ["Ensemble Run"] = run.ToString()
                        };

                        foreach (var prop in capabilities.EnumerateObject())
                        {
                            row[prop.Name] = prop.Value.ToString() ?? "0";
                            allCapabilityKeys.Add(prop.Name);
                        }

                        allRows.Add(row);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error during ensemble run {run} for task: {task.TaskName}");
                        continue;
                    }

                }
            }

            // Write CSV with dynamic headers
            var csvBuilder = new StringBuilder();
            var orderedHeaders = new List<string> { "Task Name", "Task Definition" }
                .Concat(allCapabilityKeys.OrderBy(k => k))
                .Concat(new[] { "Ensemble Run" })
                .ToList();

            csvBuilder.AppendLine(string.Join(",", orderedHeaders));

            foreach (var row in allRows)
            {
                var values = orderedHeaders.Select(h => row.TryGetValue(h, out var val) ? val.Replace(",", " ") : "0");
                csvBuilder.AppendLine(string.Join(",", values));
            }

            var assessmentObject = new JobDescriptionInference { Content = csvBuilder.ToString(), JobDescriptionId = jobDescriptionId };

            // return await _repository.AddProjectJobDescriptionTasksAsync(projectId, tasksObject);

            return assessmentObject.Content;
        }

        public async Task<string> GenerateAdvancedCopilotCapabilitiesAssessmentAsync(string projectId, string jobDescriptionId, List<TaskSummary> taskSummaries, string jobTitle)
        {

            var allCapabilityKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var allRows = new List<Dictionary<string, string>>();

            foreach (var task in taskSummaries)
            {
                for (int run = 1; run <= 5; run++)
                {

                    var systemPrompt = _agentPrompts.Agent_5.SystemRole;
                    var userPrompt = _agentPrompts.Agent_5.UserRole
                        .Replace("{{Role Title}}", jobTitle)
                        .Replace("{{Task Name}}", task.TaskName)
                        .Replace("{{Task Definition}}", task.TaskDefinition);

                    try
                    {
                        string responseText = await _invocationService.CallLLMAsync(new PromptDetail
                        {
                            SystemRole = systemPrompt,
                            UserRole = userPrompt
                        }, _projectPreferedLLM);

                        var json = JsonSerializer.Deserialize<JsonElement>(responseText);

                        var capabilities = json.GetProperty("Capabilities");

                        var row = new Dictionary<string, string>
                        {
                            ["Task Name"] = task.TaskName,
                            ["Task Definition"] = task.TaskDefinition,
                            ["Ensemble Run"] = run.ToString()
                        };

                        foreach (var prop in capabilities.EnumerateObject())
                        {
                            row[prop.Name] = prop.Value.ToString() ?? "0";
                            allCapabilityKeys.Add(prop.Name);
                        }

                        allRows.Add(row);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error during ensemble run {run} for task: {task.TaskName}");
                        continue;
                    }

                }
            }

            // Write CSV with dynamic headers
            var csvBuilder = new StringBuilder();
            var orderedHeaders = new List<string> { "Task Name", "Task Definition" }
                .Concat(allCapabilityKeys.OrderBy(k => k))
                .Concat(new[] { "Ensemble Run" })
                .ToList();

            csvBuilder.AppendLine(string.Join(",", orderedHeaders));

            foreach (var row in allRows)
            {
                var values = orderedHeaders.Select(h => row.TryGetValue(h, out var val) ? val.Replace(",", " ") : "0");
                csvBuilder.AppendLine(string.Join(",", values));
            }

            var assessmentObject = new JobDescriptionInference { Content = csvBuilder.ToString(), JobDescriptionId = jobDescriptionId };

            // return await _repository.AddProjectJobDescriptionTasksAsync(projectId, tasksObject);

            return assessmentObject.Content;
        }

        public async Task<string> GenerateWorkdayCapabilitiesAssessmentAsync(string projectId, string jobDescriptionId, List<TaskSummary> taskSummaries, string jobTitle)
        {

            var allCapabilityKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var allRows = new List<Dictionary<string, string>>();

            foreach (var task in taskSummaries)
            {
                for (int run = 1; run <= 5; run++)
                {

                    var systemPrompt = _agentPrompts.Agent_6.SystemRole;
                    var userPrompt = _agentPrompts.Agent_6.UserRole
                        .Replace("{{Role Title}}", jobTitle)
                        .Replace("{{Task Name}}", task.TaskName)
                        .Replace("{{Task Definition}}", task.TaskDefinition);

                    try
                    {
                        string responseText = await _invocationService.CallLLMAsync(new PromptDetail
                        {
                            SystemRole = systemPrompt,
                            UserRole = userPrompt
                        }, _projectPreferedLLM);

                        var json = JsonSerializer.Deserialize<JsonElement>(responseText);

                        var capabilities = json.GetProperty("Capabilities");

                        var row = new Dictionary<string, string>
                        {
                            ["Task Name"] = task.TaskName,
                            ["Task Definition"] = task.TaskDefinition,
                            ["Ensemble Run"] = run.ToString()
                        };

                        foreach (var prop in capabilities.EnumerateObject())
                        {
                            row[prop.Name] = prop.Value.ToString() ?? "0";
                            allCapabilityKeys.Add(prop.Name);
                        }

                        allRows.Add(row);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error during ensemble run {run} for task: {task.TaskName}");
                        continue;
                    }

                }
            }

            // Write CSV with dynamic headers
            var csvBuilder = new StringBuilder();
            var orderedHeaders = new List<string> { "Task Name", "Task Definition" }
                .Concat(allCapabilityKeys.OrderBy(k => k))
                .Concat(new[] { "Ensemble Run" })
                .ToList();

            csvBuilder.AppendLine(string.Join(",", orderedHeaders));

            foreach (var row in allRows)
            {
                var values = orderedHeaders.Select(h => row.TryGetValue(h, out var val) ? val.Replace(",", " ") : "0");
                csvBuilder.AppendLine(string.Join(",", values));
            }

            var assessmentObject = new JobDescriptionInference { Content = csvBuilder.ToString(), JobDescriptionId = jobDescriptionId };

            // return await _repository.AddProjectJobDescriptionTasksAsync(projectId, tasksObject);

            return assessmentObject.Content;
        }
    }

}
