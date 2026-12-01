// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using NUnit.Framework;
using Xamarin.Messaging.Build;

namespace Xamarin.MacDev.Tasks {
	[TestFixture]
	public class TaskRunnerTests {
		[Test]
		public void RemoveTaskEnvironment ()
		{
			var inputs = "{\"TaskEnvironment\":{\"ProjectDirectory\":\"C:\\\\Projects\\\\App\"},\"Value\":\"2020-01-01T00:00:00\",\"Items\":[{\"ItemSpec\":\"a\"}]}";

			Assert.That (TaskRunner.RemoveTaskEnvironment (inputs), Is.EqualTo ("{\"Value\":\"2020-01-01T00:00:00\",\"Items\":[{\"ItemSpec\":\"a\"}]}"));
		}
	}
}
