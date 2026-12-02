# Build and signing (v2.3.2)
1. Generate a self-signed code-signing certificate (RSA 3072, SHA-256, EKU codeSigning) with openssl. Keep the private key OFFLINE. It is not part of this repository.
2. Put the SHA-256 of src/index.html and the SHA-256 of the certificate (DER) into Program.cs (the two @@ placeholders / constants).
3. `dotnet build -c Release` (net48, builds on Linux with Microsoft.NETFramework.ReferenceAssemblies).
4. Sign "Reaction Bench.exe" with osslsigncode, copy it into installer/, build setup.nsi with makensis, then sign the Setup too.
5. Verify: `osslsigncode verify -CAfile ReactionBench-signing-cert.crt <file>`.
Only the public certificate (ReactionBench-signing-cert.crt) is included here.
Program.cs in this folder shows the placeholders for the released values: see the Certificate of Integrity PDF for the real hashes.
