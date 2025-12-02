<Query Kind="Statements">
  <Reference>&lt;RuntimeDirectory&gt;\WPF\PresentationCore.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\System.Drawing.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\System.Net.Http.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\System.Web.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\System.Windows.Forms.dll</Reference>
  <Reference>&lt;RuntimeDirectory&gt;\WPF\WindowsBase.dll</Reference>
  <Namespace>Microsoft.CSharp</Namespace>
  <Namespace>Microsoft.Win32</Namespace>
  <Namespace>System.CodeDom.Compiler</Namespace>
  <Namespace>System.Collections.Concurrent</Namespace>
  <Namespace>System.Collections.Generic</Namespace>
  <Namespace>System.Diagnostics</Namespace>
  <Namespace>System.Drawing</Namespace>
  <Namespace>System.Drawing.Drawing2D</Namespace>
  <Namespace>System.Drawing.Imaging</Namespace>
  <Namespace>System.Drawing.Text</Namespace>
  <Namespace>System.Globalization</Namespace>
  <Namespace>System.Net</Namespace>
  <Namespace>System.Net.Http</Namespace>
  <Namespace>System.Net.Sockets</Namespace>
  <Namespace>System.Runtime.InteropServices</Namespace>
  <Namespace>System.Security.Cryptography</Namespace>
  <Namespace>System.Threading</Namespace>
  <Namespace>System.Threading.Tasks</Namespace>
  <Namespace>System.Web</Namespace>
  <Namespace>System.Windows.Forms</Namespace>
</Query>

{
	var docPath = Path.Combine(Path.GetDirectoryName(Util.CurrentQueryPath), "SharedResource.ar.resx");
	var doc = XElement.Load(docPath);
	doc.Add(Directory.EnumerateFiles(
		Path.Combine(Path.GetDirectoryName(Util.CurrentQueryPath), "..\\Views"), "*.cshtml", SearchOption.AllDirectories
		)
		.Select(f => File.ReadAllText(f))
		.SelectMany(s =>
		{
			int idx = 0;
			var list = new List<string>();
			while ((idx = s.IndexOf("Html.Localize(", idx)) >= 0)
			{
				idx = s.IndexOf('"', idx);
				list.Add(s.Substring(idx + 1, s.IndexOf('"', idx + 1) - idx - 1));
				++idx;
			}
			return list;
		})
		.Distinct()
		.Where(s => !doc.Elements()
			.Where(x => x.Name == "data")
			.Select(x => x.Attributes("name").First().Value.ToLowerInvariant())
			.Contains(s.ToLowerInvariant()))
		.Select(s => 
		{
			var elm = new XElement("data", 
				new XAttribute("name", s), 
				new XAttribute((XNamespace)"http://www.w3.org/XML/1998/namespace" + "space", "preserve"));
			elm.Add(new XElement("value", ""));
			return elm;
		}));
	doc.Dump();
	doc.Save(docPath);
}
{
	var dir = Path.GetDirectoryName(Util.CurrentQueryPath);
	var docPath = Path.Combine(dir, "SharedResource.en.resx");
	var doc = XElement.Load(docPath);
	var docAr = XElement.Load(Path.Combine(dir, "SharedResource.ar.resx"));
	doc.Add(
	docAr.Elements()
			.Where(x => x.Name == "data" && !doc.Elements().Any(xx => xx.Name == "data" && x.Attributes("name").First().Value.ToLowerInvariant() == xx.Attributes("name").First().Value.ToLowerInvariant()))
			.Select(s => 
			{
				var elm = new XElement("data", 
					new XAttribute("name", s.Attributes("name").First().Value), 
					new XAttribute((XNamespace)"http://www.w3.org/XML/1998/namespace" + "space", "preserve"));
				elm.Add(new XElement("value", s.Attributes("name").First().Value));
				return elm;
			}));
	doc.Dump();
	doc.Save(docPath);
}