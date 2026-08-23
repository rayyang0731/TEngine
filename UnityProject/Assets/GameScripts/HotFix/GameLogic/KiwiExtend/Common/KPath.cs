using System.IO;

using UnityEngine;

namespace GameLogic.Kiwi
{
	/// <summary>
	/// 路径工具
	/// </summary>
	public static class KPath
	{
		/// <summary>
		/// 转换为相对路径
		/// </summary>
		/// <param name="absolutePath">要转换的绝对路径</param>
		/// <param name="rootPath">根路径(默认 Application.dataPath)</param>
		public static string ConvertToRelativePath(string absolutePath, string rootPath = null)
		{
			if (string.IsNullOrEmpty(absolutePath))
			{
				Debug.LogError($"要转换的路径存在错误, absolutePath : {absolutePath}");
				return string.Empty;
			}

			return Path.GetRelativePath(ResolveRootPath(rootPath), absolutePath);
		}

		/// <summary>
		/// 转换为绝对路径(以 rootPath 的父目录为基准,即项目根)
		/// </summary>
		/// <param name="relativePath">要转换的相对路径</param>
		/// <param name="rootPath">根路径(默认 Application.dataPath)</param>
		public static string ConvertToAbsolutePath(string relativePath, string rootPath = null)
		{
			if (string.IsNullOrEmpty(relativePath))
			{
				Debug.LogError($"要转换的路径存在错误, relativePath : {relativePath}");
				return string.Empty;
			}

			var projectPath = Path.GetFullPath(Path.Combine(ResolveRootPath(rootPath), ".."));
			return Path.GetFullPath(Path.Combine(projectPath, relativePath));
		}

		/// <summary>
		/// 解析根路径,空值回填 Application.dataPath
		/// </summary>
		private static string ResolveRootPath(string rootPath)
		{
			return string.IsNullOrEmpty(rootPath) ? Application.dataPath : rootPath;
		}
	}
}
