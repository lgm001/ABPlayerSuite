namespace ABPlayerSuite.Annotations;

/// <summary>Maps a CLR property to a tag / atom name for metadata import pipelines.</summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class TagMapAttribute : Attribute
{
    public string TagName { get; }
    public string? Description { get; }

    public TagMapAttribute(string tagName, string? description = null)
    {
        TagName = tagName;
        Description = description;
    }
}
