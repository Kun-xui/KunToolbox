using System.Management;
using KunToolbox.Models;

namespace KunToolbox.Services;

public class HardwareInfoService
{
    public List<HardwareInfoEntry> GetBasicInfo()
    {
        var list = new List<HardwareInfoEntry>
        {
            new() { Title = "系统", Value = $"{Environment.OSVersion} / {RuntimeInformationHelper()}" },
            new() { Title = "CPU", Value = QueryFirst("Win32_Processor", "Name") },
            new() { Title = "显卡", Value = string.Join("\n", QueryAll("Win32_VideoController", "Name")) },
            new() { Title = "主板", Value = $"{QueryFirst("Win32_BaseBoard", "Manufacturer")} {QueryFirst("Win32_BaseBoard", "Product")}".Trim() },
            new() { Title = "内存", Value = GetMemoryInfo() },
            new() { Title = "磁盘", Value = string.Join("\n", QueryAll("Win32_DiskDrive", "Model")) }
        };

        return list;
    }

    private string QueryFirst(string cls, string prop)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher($"SELECT {prop} FROM {cls}");
            foreach (ManagementObject obj in searcher.Get())
            {
                return obj[prop]?.ToString() ?? "未知";
            }
        }
        catch { }
        return "未知";
    }

    private List<string> QueryAll(string cls, string prop)
    {
        var result = new List<string>();
        try
        {
            using var searcher = new ManagementObjectSearcher($"SELECT {prop} FROM {cls}");
            foreach (ManagementObject obj in searcher.Get())
            {
                string? value = obj[prop]?.ToString();
                if (!string.IsNullOrWhiteSpace(value))
                    result.Add(value);
            }
        }
        catch { }

        return result.Count == 0 ? new List<string> { "未知" } : result;
    }

    private string GetMemoryInfo()
    {
        try
        {
            double total = 0;
            using var searcher = new ManagementObjectSearcher("SELECT Capacity FROM Win32_PhysicalMemory");
            foreach (ManagementObject obj in searcher.Get())
            {
                if (double.TryParse(obj["Capacity"]?.ToString(), out double cap))
                    total += cap;
            }

            return $"{total / 1024 / 1024 / 1024:F1} GB";
        }
        catch
        {
            return "未知";
        }
    }

    private string RuntimeInformationHelper()
    {
        return Environment.Is64BitOperatingSystem ? "64 位系统" : "32 位系统";
    }
}
