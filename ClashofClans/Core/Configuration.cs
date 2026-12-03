using System;
using System.IO;

using Newtonsoft.Json;

namespace ClashofClans.Core
{
	public class Configuration
	{
		[JsonIgnore]
		public static JsonSerializerSettings JsonSettings = new JsonSerializerSettings
		{
			ObjectCreationHandling = ObjectCreationHandling.Auto,
			MissingMemberHandling = MissingMemberHandling.Ignore,
			DefaultValueHandling = DefaultValueHandling.Ignore,
			NullValueHandling = NullValueHandling.Ignore,
			TypeNameHandling = TypeNameHandling.Auto,
			Formatting = Formatting.None
		};

		[JsonProperty("encryption_key")] public string EncryptionKey = "fhsd6f86f67rt8fw78fw789we78r9789wer6re";
		[JsonProperty("encryption_nonce")] public string EncryptionNonce = "nonce";

		[JsonProperty("mysql_database")] public string MySqlDatabase = "magic-database";
		[JsonProperty("mysql_password")] public string MySqlPassword = "";
		[JsonProperty("mysql_server")] public string MySqlServer = "127.0.0.1";
		[JsonProperty("mysql_user")] public string MySqlUserId = "root";

		[JsonProperty("server_port")] public int ServerPort = 9339;
		[JsonProperty("environment")] public string ServerEnvironment = "prod";
		[JsonProperty("update_url")] public string UpdateUrl = "https://github.com/";

		public void Initialize()
		{
			if (File.Exists("config.json"))
			{
				try
				{
					Configuration config = JsonConvert.DeserializeObject<Configuration>(File.ReadAllText("config.json"));

					EncryptionKey = config.EncryptionKey;
					EncryptionNonce = config.EncryptionNonce;

					MySqlUserId = config.MySqlUserId;
					MySqlServer = config.MySqlServer;
					MySqlPassword = config.MySqlPassword;
					MySqlDatabase = config.MySqlDatabase;

					ServerPort = config.ServerPort;
					ServerEnvironment = config.ServerEnvironment;
					UpdateUrl = config.UpdateUrl;
				}
				catch (Exception)
				{
					Console.WriteLine("Couldn't load configuration.");
				}
			}

			MySqlDatabase = Environment.GetEnvironmentVariable("mysql_database") ?? MySqlDatabase;
			MySqlPassword = Environment.GetEnvironmentVariable("mysql_password") ?? MySqlPassword;
			MySqlServer = Environment.GetEnvironmentVariable("mysql_server") ?? MySqlServer;
			MySqlUserId = Environment.GetEnvironmentVariable("mysql_user") ?? MySqlUserId;
			EncryptionKey = Environment.GetEnvironmentVariable("encryption_key") ?? EncryptionKey;
			EncryptionNonce = Environment.GetEnvironmentVariable("encryption_nonce") ?? EncryptionNonce;
			ServerEnvironment = Environment.GetEnvironmentVariable("environment") ?? ServerEnvironment;
			UpdateUrl = Environment.GetEnvironmentVariable("update_url") ?? UpdateUrl;

			if (int.TryParse(Environment.GetEnvironmentVariable("server_port"), out int port))
				ServerPort = port;
		}

		public void Save()
		{
			File.WriteAllText("config.json", JsonConvert.SerializeObject(this, Formatting.Indented));
		}
	}
}