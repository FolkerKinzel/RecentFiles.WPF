using System.IO;

namespace FolkerKinzel.RecentFiles.WPF.Intls.Tests;

[TestClass]
public class RecentFilesPersistenceTests
{
    [TestMethod]
    public void RecentFilesPersistenceTest1()
        => _ = Assert.ThrowsExactly<ArgumentNullException>(
                            () => new RecentFilesPersistence(null!));

    [TestMethod]
    public void RecentFilesPersistenceTest2()
        => _ = Assert.ThrowsExactly<ArgumentException>(
                            () => new RecentFilesPersistence("test.txt"));

    [TestMethod]
    public void RecentFilesPersistenceTest3()
    {
        string path = Path.GetTempFileName();
        Exception? exception = null;

        try
        {
            using var persistence = new RecentFilesPersistence(path);
        }
        catch (ArgumentException ex)
        {
            File.Delete(path);
            exception = ex;
        }

        _ = Assert.IsExactInstanceOfType<ArgumentException>(exception);

    }

    [TestMethod]
    public void RecentFilesPersistenceTest4()
    {
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        using var persistence = new RecentFilesPersistence(desktopPath);
    }

    [TestMethod]
    public void RecentFilesPersistenceTest5()
        => _ = Assert.ThrowsExactly<ArgumentException>(
                           () => new RecentFilesPersistence("C:\\te\"st.txt"));
}
