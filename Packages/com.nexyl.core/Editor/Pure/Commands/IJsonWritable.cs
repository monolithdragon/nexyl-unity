namespace Nexyl.Core.Editor.Commands
{
    /// <summary>Command-specific result data that can write itself as one JSON value (DATA_DICTIONARY 3.3 <c>data</c>).</summary>
    /// <remarks>Write an object that starts with a <c>schema</c> property, for example <c>nexyl.setup-plan/1</c>.</remarks>
    public interface IJsonWritable
    {
        /// <summary>Writes this value as exactly one JSON value.</summary>
        /// <param name="writer">The writer.</param>
        void WriteJson(JsonWriter writer);
    }
}
