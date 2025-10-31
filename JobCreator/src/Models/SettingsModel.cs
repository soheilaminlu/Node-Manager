using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JobCreator.Models;

    public class SettingsModel
    {
    public const string SectionName = "SettingSection";
    public string ConnectionStrings { get; set; }
    }
