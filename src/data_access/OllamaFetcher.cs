using System;
using DotNetEnv;
using Microsoft.VisualBasic;

namespace first_net_api.src.data_access;

public class EnvManager
{
	public EnvManager()
	{
		// Load environment variables from .env file
		Env.Load();
	}

	public string GetVariableThrow(string key)
	{
		return Environment.GetEnvironmentVariable(key)
			?? throw new Exception($"Environment variable '{key}' not found.");
	}

	public string? GetVariable(string key)
	{
		return Environment.GetEnvironmentVariable(key) ?? null;
	}

	public string GetVariableWithDefault(string key, string defaultValue)
	{
		return Environment.GetEnvironmentVariable(key) ?? defaultValue;
	}
}

public record ModelDetails(
	string parent_model,
	string format,
	string family,
	string[] families,
	string parameter_size,
	string quantization_level
);

public record ModelFromREST(
	string name,
	string model,
	string modified_at,
	long size,
	string digest,
	ModelDetails model_details
);

public record API_TAGS_RESPONSE(List<ModelFromREST> models);

public record API_GENERATE_RESPONSE(string response);

public class OllamaFetcher
{
	public string OllamaBaseUrl { get; init; }

	public OllamaFetcher()
	{
		var envManager = new EnvManager();
		OllamaBaseUrl = envManager.GetVariableWithDefault(
			"OLLAMA_BASE_URL",
			"http://localhost:11434"
		);
	}

	public OllamaFetcher(string ollamaBaseUrl)
	{
		this.OllamaBaseUrl = ollamaBaseUrl;
	}

	public HttpClient httpClient = new HttpClient();

	public async Task<string> generateResponse(
		string modelName,
		string prompt,
		bool think = false,
		bool stream = false,
		string? systemPrompt = null
	)
	{
		var requestBody = new
		{
			model = modelName,
			prompt = prompt,
			stream = stream,
			think = think,
			system = systemPrompt,
		};
		// var jsonRequestBody = System.Text.Json.JsonSerializer.Serialize(requestBody);
		// var content = new StringContent(
		// 	jsonRequestBody,
		// 	System.Text.Encoding.UTF8,
		// 	"application/json"
		// );
		var response = await httpClient.PostAsJsonAsync(
			$"{OllamaBaseUrl}/api/generate",
			requestBody
		);
		response.EnsureSuccessStatusCode();
		var jsonResponse = await response.Content.ReadAsStringAsync();
		var ollamaReturn = System.Text.Json.JsonSerializer.Deserialize<API_GENERATE_RESPONSE>(
			jsonResponse
		);
		if (ollamaReturn == null)
		{
			throw new Exception("Failed to deserialize response from Ollama API.");
		}
		return ollamaReturn.response;
	}

	public async Task<List<ModelFromREST>> GetAllModels()
	{
		var response = await httpClient.GetAsync($"{OllamaBaseUrl}/api/tags");
		response.EnsureSuccessStatusCode();
		var content = await response.Content.ReadAsStringAsync();
		// .ContinueWith(contentTask =>
		// {
		// 	var content = contentTask.Result;
		// 	return System.Text.Json.JsonSerializer.Deserialize<List<ModelFromREST>>(content);
		// });
		Console.WriteLine($"Received response from Ollama API: {content}");
		var models = System
			.Text.Json.JsonSerializer.Deserialize<API_TAGS_RESPONSE>(content)
			?.models;
		// .ContinueWith(modelsTask =>
		// {
		// 	var models = modelsTask.Result;
		// 	if (models == null)
		// 	{
		// 		throw new Exception("Failed to deserialize response from Ollama API.");
		// 	}
		// 	return models;
		// });
		// var models = System.Text.Json.JsonSerializer.Deserialize<List<string>>(content);
		if (models == null)
		{
			throw new Exception("Failed to deserialize response from Ollama API.");
		}
		return models;
	}
}
