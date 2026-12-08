using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using SGF;
using System;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace ErasableUnions.SourceGenerator;

[IncrementalGenerator]
public sealed class MyGenerator() : IncrementalGenerator("MyGenerator")
{
	public override void OnInitialize(SgfInitializationContext context)
	{
		//AttachDebugger();
		;
		// Add the marker attribute to the compilation
		context.RegisterPostInitializationOutput(ctx => ctx.AddSource(
			"EnumExtensionsAttribute.g.cs",
			SourceText.From(
				"""
				namespace ErasableUnions.SourceGenerator;
				
				[System.AttributeUsage(System.AttributeTargets.Assembly)]
				internal sealed class GenerateUnionsAttribute(int min, int max) : System.Attribute
				{
					public int Min => min;
					public int Max => max;
				}
				""",
				Encoding.UTF8)));

		var demo = context.SyntaxProvider
			.ForAttributeWithMetadataName(
				"ErasableUnions.SourceGenerator.GenerateUnionsAttribute",
				(s, x) => true,
				(s, x) => AAA(s));

		static (int first, int last) AAA(GeneratorAttributeSyntaxContext s)
		{
			var attribute = s.Attributes[0];

			var arguments = attribute.ConstructorArguments;
			var first = (int)arguments[0].Value!;
			var last = (int)arguments[1].Value!;

			return (first, last);
		}

		context.RegisterSourceOutput(demo,
			static (spc, source) =>
			{
				for (var i = source.first; i <= source.last; i++)
				{
					var types = Enumerable.Range(1, i).Select(x => $"T{x}").ToImmutableArray();
					var typeListString = string.Join(", ", types);

					spc.AddSource(
						$"Union{i}.g.cs",
						$$"""
						#nullable enable
						using System.Diagnostics;
						using System.Runtime.CompilerServices;

						namespace ErasableUnions;

						[Union]
						public closed class Union<{{typeListString}}> : IUnion
						{{string.Join("\r\n",
						from type in types
						select $"""
							where {type} : notnull
						""")}}
						{
						{{string.Join("\r\n",
						from type in types
						select $"""
							public Union({type} _) => throw new UnreachableException();
						""")}}

							public object? Value => this;

						{{string.Join("\r\n",
						from type in types
						select $"""
							public static implicit operator Union<{typeListString}>({type} value) => Unsafe.As<Union<{typeListString}>>(value);
						""")}}
						}
						""");
				}
			});
	}
}


//https://github.com/Tim-Maes/Facet/pull/446#issuecomment-6198132528
internal static class EmbeddedAssemblyPreloader
{
	[System.Runtime.CompilerServices.ModuleInitializer]
	internal static void Preload()
	{
		var asm = typeof(EmbeddedAssemblyPreloader).Assembly;
		var alcType = Type.GetType("System.Runtime.Loader.AssemblyLoadContext, System.Runtime.Loader");
		if (alcType == null) return; // .NET Framework host

		var alc = alcType.GetMethod("GetLoadContext", [typeof(Assembly)])!.Invoke(null, [asm]);
		var loadFromStream = alcType.GetMethod("LoadFromStream", [typeof(Stream)])!;
		var dir = Path.GetDirectoryName(asm.Location) ?? "";

		foreach (var res in asm.GetManifestResourceNames())
		{
			if (!res.StartsWith("SGF.Assembly::", StringComparison.Ordinal)) continue;
			var file = res.Substring("SGF.Assembly::".Length);
			//if (File.Exists(Path.Combine(dir, file))) continue; // e.g. Facet.Attributes.dll ships next to the analyzer
			using var stream = asm.GetManifestResourceStream(res)!;
			try { loadFromStream.Invoke(alc, [stream]); } catch { }
		}
	}
}
