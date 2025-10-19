
using System.Text.Json;

public sealed record AddVariableRequest(string Key, JsonElement Value);