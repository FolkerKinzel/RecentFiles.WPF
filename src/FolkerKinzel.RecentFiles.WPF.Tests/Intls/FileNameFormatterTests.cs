using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FolkerKinzel.RecentFiles.WPF.Intls.Tests;

[TestClass]
public class FileNameFormatterTests
{
    [TestMethod]
    public void GetMenuItemHeaderFromFilenameTest1()
    {
        const string input = "C:\\one\\two\\three\\four\\five\\six\\seven\\eight\\nine\\ten\\eleven\\twelve\\thirteen\\fourteen\\fifteen\\sixteen";

        string output = FileNameFormatter.GetMenuItemHeaderFromFilename(input, 0);

        Assert.StartsWith("_1: C:\\one", output);
        Assert.EndsWith("fifteen\\sixteen", output);
        Assert.Contains(FileNameFormatter.GetReplacement(), output);
    }

    [TestMethod]
    public void GetMenuItemHeaderFromFilenameTest2()
    {
        string output = FileNameFormatter.GetMenuItemHeaderFromFilename("C:\\test.txt", 9);
        Assert.AreEqual("1_0: C:\\test.txt", output, false);
    }
}
