using System;
using System.Drawing;
using first_net_api.src.data_access;

namespace first_net_api.src.endpoints;

public record GetAllModelsReturn(string Name, long Size);

public record QuickGenerateRequestBody(string ModelName, string Prompt);

public record GenerateRequestBody(string ModelName, string SystemPrompt, string Prompt);

public static class OllamaEndpoints
{
	private static OllamaFetcher ollamaFetcher = new OllamaFetcher();

	public static void GetAllModels(this RouteGroupBuilder group)
	{
		group.MapGet(
			"/models",
			async () =>
			{
				var models = await ollamaFetcher.GetAllModels();
				Console.WriteLine($"Fetched {models.Count} models from Ollama API.");
				return models.Select(model =>
				{
					return new GetAllModelsReturn(model.name, model.size);
				});
				// .ToList();
			}
		);
	}

	public static void QuickGenerate(this RouteGroupBuilder group)
	{
		group.MapPost(
			"/quick-generate",
			async (QuickGenerateRequestBody requestBody) =>
			{
				var response = await ollamaFetcher.generateResponse(
					requestBody.ModelName,
					requestBody.Prompt
				);
				return new { response = response };
			}
		);
	}

	public static void QuickGenerateWithThink(this RouteGroupBuilder group)
	{
		group.MapPost(
			"/quick-generate/think",
			async (QuickGenerateRequestBody requestBody) =>
			{
				var response = await ollamaFetcher.generateResponse(
					modelName: requestBody.ModelName,
					prompt: requestBody.Prompt,
					think: true
				);
				return new { response = response };
			}
		);
	}

	public static void GenerateWithThink(this RouteGroupBuilder group)
	{
		group.MapPost(
			"/generate/think",
			async (GenerateRequestBody requestBody) =>
			{
				var response = await ollamaFetcher.generateResponse(
					modelName: requestBody.ModelName,
					prompt: requestBody.Prompt,
					think: true,
					systemPrompt: requestBody.SystemPrompt
				);
				return new { response = response };
			}
		);
	}

	public static void Generate(this RouteGroupBuilder group)
	{
		group.MapPost(
			"/generate",
			async (GenerateRequestBody requestBody) =>
			{
				var response = await ollamaFetcher.generateResponse(
					modelName: requestBody.ModelName,
					prompt: requestBody.Prompt,
					systemPrompt: requestBody.SystemPrompt
				);
				return new { response = response };
			}
		);
	}

	private static void _Generate(
		this RouteGroupBuilder group,
		string route,
		string SystemPrompt,
		bool think = false
	)
	{
		group.MapPost(
			route,
			async (GenerateRequestBody requestBody) =>
			{
				var response = await ollamaFetcher.generateResponse(
					modelName: requestBody.ModelName,
					prompt: requestBody.Prompt,
					systemPrompt: SystemPrompt,
					think: think
				);
				return new { response = response };
			}
		);
	}

	public static void Summarize(this RouteGroupBuilder group)
	{
		var SystemPrompt =
			"""You are a helpful assistant that summarizes text. Please provide a concise summary of any content the user gives you.""";
		// _Generate(group, "/summarize", SystemPrompt);
		group.MapPost(
			"/summarize",
			async (QuickGenerateRequestBody requestBody) =>
			{
				var response = await ollamaFetcher.generateResponse(
					modelName: requestBody.ModelName,
					prompt: requestBody.Prompt,
					systemPrompt: SystemPrompt
				);
				return new { response = response };
			}
		);
	}

	public static void Humanize(this RouteGroupBuilder group)
	{
		var SystemPrompt =
			"""You are a helpful assistant that humanizes text so that it seems like it was written by a person. Please rewrite any content the user gives you in a more human-like way, adding in natural phrasing, filler words, and small imperfections to make it seem less robotic.""";
		// _Generate(group, "/summarize", SystemPrompt);
		group.MapPost(
			"/humanize",
			async (QuickGenerateRequestBody requestBody) =>
			{
				var response = await ollamaFetcher.generateResponse(
					modelName: requestBody.ModelName,
					prompt: requestBody.Prompt,
					systemPrompt: SystemPrompt
				);
				return new { response = response };
			}
		);
	}
	// group.MapPost(
	// 	"/summarize",
	// 	async (GenerateRequestBody requestBody) =>
	// 	{
	// 		var response = await ollamaFetcher.generateResponse(
	// 			modelName: requestBody.ModelName,
	// 			prompt: requestBody.Prompt,
	// 			systemPrompt: """You are a helpful assistant that summarizes text. Please provide a concise summary of any content the user gives you."""
	// 		);
	// 		return new { response = response };
	// 	}
	// );
}
