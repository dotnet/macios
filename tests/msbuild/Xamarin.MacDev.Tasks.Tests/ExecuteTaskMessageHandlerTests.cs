// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Build.Framework;
using NUnit.Framework;
using Xamarin.Messaging;
using Xamarin.Messaging.Build;
using Xamarin.Messaging.Build.Contracts;

namespace Xamarin.MacDev.Tasks {
	// Mimics MSBuild 18.7's TaskEnvironment: a public property on built-in tasks whose type has no public constructor.
	public sealed class TestTaskEnvironment {
		internal TestTaskEnvironment (string projectDirectory) => ProjectDirectory = projectDirectory;

		public string ProjectDirectory { get; }

		public static TestTaskEnvironment Fallback => new TestTaskEnvironment (Directory.GetCurrentDirectory ());
	}

	public class WriteFileWithTaskEnvironment : Microsoft.Build.Utilities.Task {
		public TestTaskEnvironment TaskEnvironment { get; set; } = TestTaskEnvironment.Fallback;

		[Required]
		public string File { get; set; } = "";

		public override bool Execute ()
		{
			System.IO.File.WriteAllText (Path.Combine (TaskEnvironment.ProjectDirectory, File), "content");
			return true;
		}
	}

	[TestFixture]
	public class ExecuteTaskMessageHandlerTests {
		class TestTaskRunner : ITaskRunner {
			public bool Executed { get; private set; }
			public string TaskName { get; private set; } = "";
			public string Inputs { get; private set; } = "";
			public string WorkingDirectory { get; private set; } = "";
			public ExecuteTaskResult Result { get; } = new ExecuteTaskResult ();

			public ExecuteTaskResult Execute (string taskName, string inputs)
			{
				Executed = true;
				TaskName = taskName;
				Inputs = inputs;
				WorkingDirectory = Directory.GetCurrentDirectory ();
				return Result;
			}
		}

		class TestMessageHandler : ExecuteTaskMessageHandler {
			public TestMessageHandler (ITaskRunner runner) : base (runner)
			{
			}

			public Task<ExecuteTaskResult> Execute (ExecuteTaskMessage message) => ExecuteAsync (message);
		}

		[Test]
		public void MissingAppName ()
		{
			var runner = new TestTaskRunner ();
			var handler = new TestMessageHandler (runner);
			var message = new ExecuteTaskMessage {
				TaskName = "Xamarin.MacDev.Tasks.ReadAppManifest",
				SessionId = "test-build-session",
				AppName = null,
			};
			var currentDirectory = Directory.GetCurrentDirectory ();

			var exception = Assert.ThrowsAsync<ArgumentNullException> (async () => await handler.Execute (message));

			Assert.Multiple (() => {
				Assert.That (exception?.ParamName, Is.EqualTo ("AppName"));
				Assert.That (exception?.Message, Does.Contain ($"Cannot execute task '{message.TaskName}' remotely"));
				Assert.That (exception?.Message, Does.Contain ("application name (AppName) is missing"));
				Assert.That (exception?.Message, Does.Contain ($"build session '{message.SessionId}'"));
				Assert.That (exception?.Message, Does.Contain ("Ensure the task runs while its remote build session is connected."));
				Assert.That (runner.Executed, Is.False, "The runner must not execute an invalid request.");
				Assert.That (Directory.GetCurrentDirectory (), Is.EqualTo (currentDirectory), "The working directory must not change.");
			});
		}

		[Test]
		public async Task ValidAppName ()
		{
			var runner = new TestTaskRunner ();
			var handler = new TestMessageHandler (runner);
			var message = new ExecuteTaskMessage {
				TaskName = "Xamarin.MacDev.Tasks.ReadAppManifest",
				SessionId = "test-build-session",
				AppName = "test-application",
				Inputs = "test-inputs",
			};
			var currentDirectory = Directory.GetCurrentDirectory ();
			var previousBasePath = MessagingContext.BasePath;
			var basePath = Cache.CreateTemporaryDirectory ();

			try {
				MessagingContext.BasePath = basePath;
				var buildDirectory = Path.Combine (MessagingContext.BuildsPath, message.AppName, message.SessionId);
				var result = await handler.Execute (message);

				Assert.Multiple (() => {
					Assert.That (result, Is.SameAs (runner.Result));
					Assert.That (runner.Executed, Is.True);
					Assert.That (runner.TaskName, Is.EqualTo (message.TaskName));
					Assert.That (runner.Inputs, Is.EqualTo (message.Inputs));
					Assert.That (runner.WorkingDirectory, Is.EqualTo (buildDirectory));
					Assert.That (Directory.GetCurrentDirectory (), Is.EqualTo (currentDirectory), "The working directory must be restored.");
				});
			} finally {
				MessagingContext.BasePath = previousBasePath;
				Directory.Delete (basePath, true);
			}
		}

		[Test]
		public async Task ExecuteTaskWithWindowsTaskEnvironment ()
		{
			var message = new ExecuteTaskMessage {
				TaskName = "Xamarin.MacDev.Tasks.WriteFileWithTaskEnvironment",
				SessionId = "test-build-session",
				AppName = "test-application",
				Inputs = "{\"TaskEnvironment\":{\"ProjectDirectory\":\"C:\\\\Projects\\\\App\"},\"File\":\"output.txt\"}",
			};
			var previousBasePath = MessagingContext.BasePath;
			var variables = new [] { "PATH", "DOTNET_HOST_PATH", "DOTNET_CUSTOM_PATH", "DOTNET_CUSTOM_HOME" };
			var previousVariables = Array.ConvertAll (variables, Environment.GetEnvironmentVariable);
			var basePath = Cache.CreateTemporaryDirectory ();

			try {
				MessagingContext.BasePath = basePath;
				var runner = new TaskRunner (new Xamarin.Messaging.Build.Serialization.TaskSerializer ());
				runner.LoadTasks (typeof (WriteFileWithTaskEnvironment).Assembly);
				var handler = new TestMessageHandler (runner);
				var buildDirectory = Path.Combine (MessagingContext.BuildsPath, message.AppName, message.SessionId);

				var result = await handler.Execute (message);

				Assert.That (result.Result, Is.True, "Result");
				Assert.That (Path.Combine (buildDirectory, "output.txt"), Does.Exist, "Output file");
			} finally {
				MessagingContext.BasePath = previousBasePath;
				for (var i = 0; i < variables.Length; i++)
					Environment.SetEnvironmentVariable (variables [i], previousVariables [i]);
				Directory.Delete (basePath, true);
			}
		}
	}
}
