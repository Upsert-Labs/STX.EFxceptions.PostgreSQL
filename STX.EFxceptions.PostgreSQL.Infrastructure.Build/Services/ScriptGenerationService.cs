// ----------------------------------------------------------------------------------
// Copyright (c) The Standard Organization: A coalition of the Good-Hearted Engineers
// ----------------------------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using ADotNet.Clients;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks.SetupDotNetTaskV3s;

namespace STX.EFxceptions.PostgreSQL.Infrastructure.Build.Services
{
    internal class ScriptGenerationService
    {
        private readonly ADotNetClient adotNetClient;

        public ScriptGenerationService() =>
            this.adotNetClient = new ADotNetClient();

        public void GenerateBuildScript()
        {
            string branchName = "main";
            string projectName = "STX.EFxceptions.PostgreSQL";

            var githubPipeline = new GithubPipeline
            {
                Name = "Build",

                OnEvents = new Events
                {
                    Push = new PushEvent { Branches = [branchName] },
                    PullRequest = new PullRequestEvent { Branches = [branchName] }
                },

                Jobs = new Dictionary<string, Job>
                {
                    {
                        "build",
                        new Job
                        {
                            Name = "Build",
                            RunsOn = BuildMachines.UbuntuLatest,

                            // The acceptance tests run against a real PostgreSQL (see
                            // EFxceptionsContextTests), started below.
                            EnvironmentVariables = new Dictionary<string, string>
                            {
                                {
                                    "POSTGRESQL_CONNECTION_STRING",
                                    "Host=localhost;Port=5432;Database=stx_efxceptions_postgresql_tests;"
                                        + "Username=postgres;Password=postgres"
                                },
                                {
                                    "POSTGRESQL_IDENTITY_CONNECTION_STRING",
                                    "Host=localhost;Port=5432;Database=stx_efxceptions_identity_postgresql_tests;"
                                        + "Username=postgres;Password=postgres"
                                }
                            },

                            Steps = new List<GithubTask>
                            {
                                new CheckoutTaskV3
                                {
                                    Name = "Check out"
                                },

                                new SetupDotNetTaskV3
                                {
                                    Name = "Setup .Net",

                                    With = new TargetDotNetVersionV3
                                    {
                                        DotNetVersion = "8.0.302"
                                    }
                                },

                                new GithubTask
                                {
                                    Name = "Start PostgreSQL",

                                    Run =
                                        "docker run -d --name postgres -p 5432:5432 "
                                        + "-e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres "
                                        + "-e POSTGRES_DB=stx_efxceptions_postgresql_tests postgres:17 "
                                        + "&& timeout 60 bash -c 'until docker exec postgres "
                                        + "pg_isready -h 127.0.0.1 -U postgres -d stx_efxceptions_postgresql_tests; "
                                        + "do sleep 1; done' "
                                        + "&& docker exec postgres createdb -U postgres "
                                        + "stx_efxceptions_identity_postgresql_tests"
                                },

                                new RestoreTask
                                {
                                    Name = "Restore"
                                },

                                new DotNetBuildTask
                                {
                                    Name = "Build"
                                },

                                new TestTask
                                {
                                    Name = "Test"
                                }
                            }
                        }
                    },
                    {
                        "add_tag",
                        new TagJob(
                            runsOn: BuildMachines.UbuntuLatest,
                            dependsOn: "build",
                            projectRelativePath: $"{projectName}/{projectName}.csproj",
                            githubToken: "${{ secrets.PAT_FOR_TAGGING }}",
                            branchName: branchName)
                        {
                            Name = "Tag and Release"
                        }
                    },
                }
            };

            string buildScriptPath = "../../../../.github/workflows/build.yml";
            string directoryPath = Path.GetDirectoryName(buildScriptPath);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: buildScriptPath);
        }
    }
}