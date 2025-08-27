using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

class Job
{
    public required string Id { get; set; }
    public required string Company { get; set; }
    public required string position { get; set; }
    public required string url { get; set; }
    public required string location { get; set; }
    public required string description { get; set; }
    public List<string> tags { get; set; } = new();
}

class Program
{
    static async Task Main()
    {
        string apiUrl = "https://remoteok.com/api";

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

        try
        {
            var json = await client.GetStringAsync(apiUrl);
            var jobsRaw = JsonConvert.DeserializeObject<List<Job>>(json);

            if (jobsRaw == null || jobsRaw.Count <= 1)
            {
                Console.WriteLine("❌ No jobs found.");
                return;
            }

            jobsRaw.RemoveAt(0); // remove metadata

            // Define categories
            var softwareJobs = new List<Job>();
            var marketingJobs = new List<Job>();
            var designJobs = new List<Job>();
            var otherJobs = new List<Job>();

            foreach (var job in jobsRaw)
            {
                string combined = (job.position + " " + string.Join(" ", job.tags)).ToLower();

                if (ContainsAny(combined, new[] { "software", "developer", "engineer", "fullstack", "backend", "frontend" }))
                    softwareJobs.Add(job);
                else if (ContainsAny(combined, new[] { "marketing", "seo", "advertising", "growth" }))
                    marketingJobs.Add(job);
                else if (ContainsAny(combined, new[] { "design", "ui", "ux", "graphic" }))
                    designJobs.Add(job);
                else
                    otherJobs.Add(job);
            }

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset='UTF-8'><title>RemoteOK Jobs</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: sans-serif; padding: 20px; }");
            sb.AppendLine("h2.section { margin-top: 50px; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-bottom: 30px; }");
            sb.AppendLine("th, td { padding: 10px; border: 1px solid #ccc; text-align: left; }");
            sb.AppendLine(".software { background-color: #e6f2ff; }");    // Light blue
            sb.AppendLine(".marketing { background-color: #e6ffe6; }");   // Light green
            sb.AppendLine(".design { background-color: #ffe6f0; }");      // Light pink
            sb.AppendLine(".other { background-color: #f2f2f2; }");       // Light gray
            sb.AppendLine("a { color: blue; text-decoration: none; }");
            sb.AppendLine("</style></head><body>");
            sb.AppendLine("<h1>Job Listings from RemoteOK</h1>");

            if (softwareJobs.Any()) sb.AppendLine(BuildJobTable("Software Jobs", softwareJobs, "software"));
            if (marketingJobs.Any()) sb.AppendLine(BuildJobTable("Marketing Jobs", marketingJobs, "marketing"));
            if (designJobs.Any()) sb.AppendLine(BuildJobTable("Design Jobs", designJobs, "design"));
            if (otherJobs.Any()) sb.AppendLine(BuildJobTable("Other Jobs", otherJobs, "other"));

            sb.AppendLine("</body></html>");

            File.WriteAllText("jobs.html", sb.ToString(), Encoding.UTF8);
            Console.WriteLine("✅ Jobs saved to jobs.html");

        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error: " + ex.Message);
        }
    }

    static string BuildJobTable(string title, List<Job> jobs, string cssClass)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"<h2 class='section'>{title}</h2>");
        sb.AppendLine($"<table class='{cssClass}'>");
        sb.AppendLine("<tr><th>Position</th><th>Company</th><th>Location</th><th>Description</th><th>Link</th></tr>");

        foreach (var job in jobs)
        {
            sb.AppendLine("<tr>");
            sb.AppendLine($"<td>{Escape(job.position)}</td>");
            sb.AppendLine($"<td>{Escape(job.Company)}</td>");
            sb.AppendLine($"<td>{Escape(job.location)}</td>");
            sb.AppendLine($"<td>{TruncateHtml(job.description, 150)}</td>");
            sb.AppendLine($"<td><a href='{job.url}' target='_blank'>View</a></td>");
            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</table>");
        return sb.ToString();
    }

    static string TruncateHtml(string html, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(html)) return "";
        var plain = Regex.Replace(html, "<.*?>", "");
        return plain.Length > maxLength ? plain.Substring(0, maxLength) + "..." : plain;
    }

    static bool ContainsAny(string text, string[] keywords)
    {
        foreach (var keyword in keywords)
        {
            if (text.Contains(keyword))
                return true;
        }
        return false;
    }

    static string Escape(string input)
    {
        return System.Net.WebUtility.HtmlEncode(input ?? "");
    }
}
