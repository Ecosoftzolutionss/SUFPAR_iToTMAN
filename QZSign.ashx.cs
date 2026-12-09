using System;
using System.Configuration;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Web.SessionState;

namespace IERP
{
    public class QZSign : IHttpHandler, IRequiresSessionState
    {
        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext c)
        {
            c.Response.ContentType = "text/plain";
            c.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            if (c.Session["id"] == null)
            {
                c.Response.StatusCode = 401;
                c.Response.Write("Login session missing.");
                return;
            }

            string action = (c.Request["action"] ?? "").Trim().ToLowerInvariant();

            try
            {
                string certPath = c.Server.MapPath("~/App_Data/digital-certificate.txt"); // 👈 NEW (shared paths)
                string pfxPath = c.Server.MapPath("~/App_Data/qz.pfx");                   // 👈 NEW

                if (action == "cert")
                {
                    if (!File.Exists(certPath))
                    {
                        c.Response.StatusCode = 500;
                        c.Response.Write("Certificate file not found.");
                        return;
                    }

                    c.Response.Write(File.ReadAllText(certPath));
                    return;
                }

                if (action == "sign")
                {
                    string request = c.Request["request"] ?? "";

                    if (string.IsNullOrWhiteSpace(request))
                    {
                        c.Response.StatusCode = 400;
                        c.Response.Write("Signing request is empty.");
                        return;
                    }

                    using (var pfx = LoadPfx(pfxPath)) 
                    using (RSA rsa = pfx.GetRSAPrivateKey())
                    {
                        if (rsa == null)
                            throw new Exception("Certificate has no RSA private key.");

                        byte[] signature = rsa.SignData(
                            Encoding.UTF8.GetBytes(request),
                            HashAlgorithmName.SHA512,
                            RSASignaturePadding.Pkcs1);

                        c.Response.Write(Convert.ToBase64String(signature));
                    }

                    return;
                }

  
                if (action == "diag")
                {
                    var sb = new StringBuilder();

                    using (var pub = new X509Certificate2(ReadPemBytes(certPath)))
                    using (var pfx = LoadPfx(pfxPath))
                    {
                        sb.AppendLine("Public cert subject : " + pub.Subject);
                        sb.AppendLine("Public cert thumb   : " + pub.Thumbprint);
                        sb.AppendLine("PFX cert thumb      : " + pfx.Thumbprint);
                        sb.AppendLine("Thumbprints match   : " + (pub.Thumbprint == pfx.Thumbprint));
                        sb.AppendLine("Valid until         : " + pub.NotAfter.ToString("dd-MMM-yyyy"));

                        using (RSA priv = pfx.GetRSAPrivateKey())
                        using (RSA pubKey = pub.GetRSAPublicKey())
                        {
                            byte[] data = Encoding.UTF8.GetBytes("qz-diag");
                            byte[] sig = priv.SignData(data, HashAlgorithmName.SHA512, RSASignaturePadding.Pkcs1);
                            bool ok = pubKey.VerifyData(data, sig, HashAlgorithmName.SHA512, RSASignaturePadding.Pkcs1);
                            sb.AppendLine("Sign/verify test    : " + (ok ? "OK" : "FAILED"));
                        }
                    }

                    c.Response.Write(sb.ToString());
                    return;
                }

                c.Response.StatusCode = 400;
                c.Response.Write("Unknown action.");
            }
            catch (Exception ex)
            {
                Utilities.LogErrors(ex); // 👈 NEW: mee normal error log loki
                c.Response.StatusCode = 500;
                c.Response.Write("Certificate/signing operation failed.");
            }
        }

        // 👈 NEW: PFX load (password web.config appSettings nundi)
        private static X509Certificate2 LoadPfx(string pfxPath)
        {
            if (!File.Exists(pfxPath))
                throw new FileNotFoundException("PFX file not found.", pfxPath);

            string pwd = ConfigurationManager.AppSettings["QzPfxPassword"];
            if (string.IsNullOrEmpty(pwd))
                throw new Exception("QzPfxPassword missing in web.config appSettings.");

            return new X509Certificate2(
                pfxPath,
                pwd,
                X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);
        }

        // 👈 NEW: PEM text nundi DER bytes
        private static byte[] ReadPemBytes(string certPath)
        {
            if (!File.Exists(certPath))
                throw new FileNotFoundException("Certificate file not found.", certPath);

            string pem = File.ReadAllText(certPath)
                .Replace("-----BEGIN CERTIFICATE-----", "")
                .Replace("-----END CERTIFICATE-----", "")
                .Replace("\r", "").Replace("\n", "").Trim();

            return Convert.FromBase64String(pem);
        }
    }
}