using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;

namespace PlayerCheck
{
    /// <summary>For each Spike.*.dll: assembly references, type names, and custom attributes on fields.</summary>
    internal static class Program
    {
        private static int Main(string[] args)
        {
            var dir = args[0];
            var result = new List<object>();
            foreach (var path in Directory.GetFiles(dir, "Spike.*.dll"))
            {
                using var stream = File.OpenRead(path);
                using var pe = new PEReader(stream);
                var md = pe.GetMetadataReader();
                var refs = new List<string>();
                foreach (var h in md.AssemblyReferences)
                {
                    refs.Add(md.GetString(md.GetAssemblyReference(h).Name));
                }

                var types = new List<string>();
                var fieldAttributes = new List<string>();
                foreach (var th in md.TypeDefinitions)
                {
                    var td = md.GetTypeDefinition(th);
                    var name = md.GetString(td.Namespace) + "." + md.GetString(td.Name);
                    types.Add(name);
                    foreach (var fh in td.GetFields())
                    {
                        var fd = md.GetFieldDefinition(fh);
                        foreach (var ah in fd.GetCustomAttributes())
                        {
                            var ca = md.GetCustomAttribute(ah);
                            fieldAttributes.Add(name + "." + md.GetString(fd.Name) + " <- " + AttributeTypeName(md, ca));
                        }
                    }
                }

                result.Add(new
                {
                    assembly = Path.GetFileName(path),
                    referencesUnityEditor = refs.Contains("UnityEditor") || refs.Exists(r => r.StartsWith("UnityEditor.", StringComparison.Ordinal)),
                    assemblyReferences = refs,
                    types,
                    fieldAttributes,
                });
            }

            Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
            return 0;
        }

        private static string AttributeTypeName(MetadataReader md, CustomAttribute ca)
        {
            if (ca.Constructor.Kind == HandleKind.MemberReference)
            {
                var mr = md.GetMemberReference((MemberReferenceHandle)ca.Constructor);
                if (mr.Parent.Kind == HandleKind.TypeReference)
                {
                    var tr = md.GetTypeReference((TypeReferenceHandle)mr.Parent);
                    return md.GetString(tr.Namespace) + "." + md.GetString(tr.Name);
                }
            }
            else if (ca.Constructor.Kind == HandleKind.MethodDefinition)
            {
                var mdef = md.GetMethodDefinition((MethodDefinitionHandle)ca.Constructor);
                var td = md.GetTypeDefinition(mdef.GetDeclaringType());
                return md.GetString(td.Namespace) + "." + md.GetString(td.Name);
            }

            return "?";
        }
    }
}
