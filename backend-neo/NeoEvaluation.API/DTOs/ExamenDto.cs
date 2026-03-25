public class ExamenDto
{
    public List<ModuleDto> ExamStructure { get; set; }
    public List<SecurityDto> SecurityOptions { get; set; }
}

public class ModuleDto
{
    public string Name { get; set; }
    public string Type { get; set; }
    public string Icon { get; set; }
    public string Color { get; set; }
    public int QCount { get; set; }
    public int Points { get; set; }
}

public class SecurityDto
{
    public string Title { get; set; }
    public bool Active { get; set; }
}