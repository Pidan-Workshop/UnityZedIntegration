using NUnit.Framework;

namespace Unity.Zed.Editor.Tests
{
    public class ZedProcessTests
    {
        private const string ProjectDirectory = @"C:\Unity Projects\Window Game";
        private const string SourceFile = ProjectDirectory + @"\Assets\Scripts\Player Controller.cs";

        [Test]
        public void BuildProjectArguments_Smart_MatchesExistingProject()
        {
            var args = ZedProcess.BuildProjectArguments(ProjectDirectory, ZedWindowBehavior.Smart);

            Assert.That(args, Is.EqualTo(@"--existing ""C:\Unity Projects\Window Game"""));
        }

        [Test]
        public void BuildProjectArguments_ReuseCurrentWindow_OpensInExistingWindow()
        {
            var args = ZedProcess.BuildProjectArguments(ProjectDirectory, ZedWindowBehavior.ReuseCurrentWindow);

            Assert.That(args, Is.EqualTo(@"--existing ""C:\Unity Projects\Window Game"""));
        }

        [Test]
        public void BuildProjectArguments_AlwaysNewWorkspace_OpensProjectInNewWorkspace()
        {
            var args = ZedProcess.BuildProjectArguments(ProjectDirectory, ZedWindowBehavior.AlwaysNewWorkspace);

            Assert.That(args, Is.EqualTo(@"--new ""C:\Unity Projects\Window Game"""));
        }

        [TestCase(12, 4, ":12:4")]
        [TestCase(12, -1, ":12")]
        [TestCase(-1, 4, "")]
        public void BuildFileArguments_OpensAbsolutePathInExistingWorkspace(int line, int column, string position)
        {
            var args = ZedProcess.BuildFileArguments(SourceFile, line, column);

            Assert.That(args, Is.EqualTo($"--existing \"{SourceFile}{position}\""));
        }
    }
}
