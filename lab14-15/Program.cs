using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
    private const string ContainerName = "RsaContainer";
    private const string PublicKeyFile = "publicKey.xml";
    private const string PrivateKeyFile = "privateKey.xml";

    static void Main()
    {
        string message = "Laboratorna robota po informatsijnij bezpeci";
        byte[] data = Encoding.UTF8.GetBytes(message);

        ExportKeys();
        byte[] signature = SignData(data);
        bool isValid = VerifySignature(data, signature);

        Console.WriteLine($"Підпис вірний: {isValid}");

        data[0] ^= 1;
        bool isValidAfterTamper = VerifySignature(data, signature);
        Console.WriteLine($"Підпис після зміни даних: {isValidAfterTamper}");
    }

    static RSACryptoServiceProvider CreateSignerRsa()
    {
        if (OperatingSystem.IsWindows())
        {
            var cspParams = new CspParameters
            {
                KeyContainerName = ContainerName,
                Flags = CspProviderFlags.UseMachineKeyStore
            };
            return new RSACryptoServiceProvider(2048, cspParams) { PersistKeyInCsp = true };
        }

        var rsa = new RSACryptoServiceProvider(2048);
        if (File.Exists(PrivateKeyFile))
        {
            rsa.FromXmlString(File.ReadAllText(PrivateKeyFile));
        }
        return rsa;
    }

    static void ExportKeys()
    {
        using var rsa = CreateSignerRsa();
        File.WriteAllText(PublicKeyFile, rsa.ToXmlString(false));
        if (!OperatingSystem.IsWindows())
        {
            File.WriteAllText(PrivateKeyFile, rsa.ToXmlString(true));
        }
    }

    static byte[] SignData(byte[] data)
    {
        using var rsa = CreateSignerRsa();
        byte[] hash = SHA512.HashData(data);
        var formatter = new RSAPKCS1SignatureFormatter(rsa);
        formatter.SetHashAlgorithm(nameof(SHA512));
        return formatter.CreateSignature(hash);
    }

    static bool VerifySignature(byte[] data, byte[] signature)
    {
        using var rsa = new RSACryptoServiceProvider(2048);
        rsa.PersistKeyInCsp = false;
        rsa.FromXmlString(File.ReadAllText(PublicKeyFile));
        byte[] hash = SHA512.HashData(data);
        var deformatter = new RSAPKCS1SignatureDeformatter(rsa);
        deformatter.SetHashAlgorithm(nameof(SHA512));
        return deformatter.VerifySignature(hash, signature);
    }
}