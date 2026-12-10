using System.IO;

using EntityFrameworkCore.Generator.Extensions;

using Xunit;

namespace EntityFrameworkCore.Generator.Core.Tests;

public class StringExtensionsTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void NormalizePathEmpty(string? path)
    {
        Assert.Equal(path, path.NormalizePath());
    }

    [Fact]
    public void NormalizePathUsesPlatformSeparator()
    {
        var result = @"Core\..\Shared\Mapping\IMapper.cs".NormalizePath();

        var separator = Path.DirectorySeparatorChar;
        Assert.Equal($"Core{separator}..{separator}Shared{separator}Mapping{separator}IMapper.cs", result);
    }
}
