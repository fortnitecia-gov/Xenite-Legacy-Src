using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using ou2NjDfPKQlEWnuU3UR;
using paWaV1S4wtmMraWlK52;

namespace Costura;

[CompilerGenerated]
internal static class AssemblyLoader
{
	private static object nullCacheLock;

	private static Dictionary<string, bool> nullCache;

	private static Dictionary<string, string> assemblyNames;

	private static Dictionary<string, string> symbolNames;

	private static int isAttached;

	private static AssemblyLoader wnLLAdTDyIUnqv44vwx;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string CultureToString(CultureInfo culture)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Assembly ReadExistingAssembly(AssemblyName name)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetAssemblyResourceName(AssemblyName requestedAssemblyName)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void CopyTo(Stream source, Stream destination)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Stream LoadStream(string fullName)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Stream LoadStream(Dictionary<string, string> resourceNames, string name)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] ReadStream(Stream stream)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Assembly ReadFromEmbeddedResources(Dictionary<string, string> assemblyNames, Dictionary<string, string> symbolNames, AssemblyName requestedAssemblyName)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Assembly ResolveAssembly(AssemblyLoadContext assemblyLoadContext, AssemblyName assemblyName)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static AssemblyLoader()
	{
		zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
		int num = 12;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0012;
							}
							goto case 9;
						}
						assemblyNames = new Dictionary<string, string>();
						num3 = 4;
						if (_003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_20bed5c1c1c741619f99dd8efbc29a5e == 0)
						{
							num3 = 6;
						}
						continue;
					case 12:
						zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
						num3 = 11;
						continue;
					case 9:
						assemblyNames.Add(zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x3FAFAB4F ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_b20b38ecc90d4453b332bea13da98df4), zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x15FF2578 ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_575bfa5e633e4566bebcdb616570b083));
						num3 = 1;
						if (_003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_66c38fda5dd442048359c7e017727c77 == 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						assemblyNames.Add(zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x31899A44 ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_592b9a8ab04548898425e8cd2e64980e), zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x192E47A7 ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_3d00f086cba741748a73820e732bbf3a));
						num3 = 8;
						continue;
					case 6:
						symbolNames = new Dictionary<string, string>();
						num3 = 3;
						continue;
					case 4:
						assemblyNames.Add(zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x37CBC02E ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_2d7482a2b1744f9094b4aa2078c279d2), zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x10D7DC32 ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_8776f04fadfb41e487606545198fb4df));
						num3 = 9;
						continue;
					case 2:
						symbolNames.Add(zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x10D7DDEE ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_8776f04fadfb41e487606545198fb4df), zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x3D2151A ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_3962c3978fd54a6da7bedb6f71824694));
						num3 = 4;
						continue;
					case 7:
						koaOCPfQEt4HlnwuVPX.CYAW17fy3M();
						num3 = 10;
						continue;
					case 8:
						assemblyNames.Add(zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x529CE3F1 ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_22e5dc35ae394ba28d4b804a33ff7410), zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x10D7DD3C ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_8776f04fadfb41e487606545198fb4df));
						num3 = 12;
						if (_003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_14476b04d4fd4e50b228f6058c0fe8bd != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						return;
					case 10:
						nullCacheLock = new object();
						num3 = 5;
						continue;
					case 5:
						break;
					case 11:
						zOBjNXSawZepQHpS3Rb.dIGSpdNtI1();
						num3 = 7;
						if (_003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_0a2fb8134f8348ebbd21b887610adb02 == 0)
						{
							num3 = 12;
						}
						continue;
					case 0:
						assemblyNames.Add(zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x1B7147DA ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_66c38fda5dd442048359c7e017727c77), zOBjNXSawZepQHpS3Rb.lPSShKrvLE(0x352115C5 ^ _003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_431b7e931c25412d96c6332a7c41ff79));
						num3 = 0;
						if (_003CModule_003E_007B803706c4_002Dc7d8_002D4438_002D9975_002Dba60766c9bf1_007D.m_e8e84688760542bf82f4f2c19f36b08c.m_273c57d3280e450383738834c0330d2a == 0)
						{
							num3 = 2;
						}
						continue;
					}
					goto end_IL_000e;
					continue;
					end_IL_0012:
					break;
				}
				continue;
				end_IL_000e:
				break;
			}
			nullCache = new Dictionary<string, bool>();
			num = 19;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Attach(bool subscribe)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool HUYKLQT2lw3o1eAKKKB()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static AssemblyLoader Vpu2VXTbLFJjXhO7vgJ()
	{
		return null;
	}
}
