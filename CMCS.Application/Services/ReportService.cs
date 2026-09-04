using System.Text;
using CMCS.Application.Interfaces;
using CMCS.Domain.Entities;

namespace CMCS.Application.Services;

public class ReportService : IReportService
{
    public Task<byte[]> ExportClaimsToCsvAsync(IEnumerable<Claim> claims)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ClaimId,LecturerId,LecturerName,Email,HoursWorked,HourlyRate,TotalAmount,Status,CreatedDate,Notes");

        foreach (var c in claims)
        {
            var name = c.Lecturer != null ? $"{c.Lecturer.FirstName} {c.Lecturer.LastName}" : c.LecturerId;
            var email = c.Lecturer != null ? c.Lecturer.Email : "";
            var notesEscaped = c.Notes.Replace("\"", "\"\"");

            sb.AppendLine($"{c.Id},\"{c.LecturerId}\",\"{name}\",\"{email}\",{c.HoursWorked},{c.HourlyRate},{c.TotalAmount},{c.Status},\"{c.CreatedDate:yyyy-MM-dd HH:mm}\",\"{notesEscaped}\"");
        }

        return Task.FromResult(Encoding.UTF8.GetBytes(sb.ToString()));
    }

    public Task<string> GenerateHtmlReportAsync(IEnumerable<Claim> claims)
    {
        var list = claims.ToList();
        var totalPayout = list.Sum(c => c.TotalAmount);
        var totalHours = list.Sum(c => c.HoursWorked);

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'/><title>Approved Claims Report</title>");
        sb.AppendLine("<style>body{font-family:Arial,sans-serif;margin:40px;color:#333;} table{width:100%;border-collapse:collapse;margin-top:20px;} th,td{border:1px solid #ddd;padding:10px;text-align:left;} th{background:#0d6efd;color:#fff;} .header{border-bottom:2px solid #0d6efd;padding-bottom:10px;} .summary{background:#f8f9fa;padding:15px;border-radius:8px;margin-top:20px;}</style>");
        sb.AppendLine("</head><body>");
        sb.AppendLine("<div class='header'><h2>Contract Monthly Claim System (CMCS)</h2><h3>Approved Payout Summary Report</h3></div>");
        sb.AppendLine($"<p><strong>Generated Date:</strong> {DateTime.UtcNow:MMMM dd, yyyy HH:mm} UTC</p>");
        
        sb.AppendLine("<div class='summary'>");
        sb.AppendLine($"<p><strong>Total Approved Claims:</strong> {list.Count}</p>");
        sb.AppendLine($"<p><strong>Total Billable Hours:</strong> {totalHours:N1} hrs</p>");
        sb.AppendLine($"<p><strong>Total Institutional Payout:</strong> R{totalPayout:N2}</p>");
        sb.AppendLine("</div>");

        sb.AppendLine("<table><thead><tr><th>Claim ID</th><th>Lecturer</th><th>Date</th><th>Hours</th><th>Hourly Rate</th><th>Total Amount</th></tr></thead><tbody>");
        foreach (var c in list)
        {
            var lecturer = c.Lecturer != null ? $"{c.Lecturer.FirstName} {c.Lecturer.LastName}" : c.LecturerId;
            sb.AppendLine($"<tr><td>#{c.Id}</td><td>{lecturer}</td><td>{c.CreatedDate:MMM dd, yyyy}</td><td>{c.HoursWorked} hrs</td><td>R{c.HourlyRate:N2}</td><td><strong>R{c.TotalAmount:N2}</strong></td></tr>");
        }
        sb.AppendLine("</tbody></table></body></html>");

        return Task.FromResult(sb.ToString());
    }
}
