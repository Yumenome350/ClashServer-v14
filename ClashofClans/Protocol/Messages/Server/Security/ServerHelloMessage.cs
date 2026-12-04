using System.Text;

using ClashofClans.Logic;

namespace ClashofClans.Protocol.Messages.Server.Security
{
	class ServerHelloMessage : PiranhaMessage
	{
		public ServerHelloMessage(Device device) : base(device)
		{
			Id = 20100;
		}

		public override void EncodeAsync()
		{
			byte[] nonce = Encoding.UTF8.GetBytes(Resources.Configuration.EncryptionNonce);
			Writer.WriteInt(nonce.Length);
			Writer.WriteBytes(nonce);
		}
	}
}