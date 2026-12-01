function Expand-Template {
    param (
        [string]$TemplateName,
        $Context
    )

    $templatePath = Join-Path $Context.TemplateDirectory $TemplateName
    $template = [System.IO.File]::ReadAllText($templatePath)

    $template = $template.Replace('{{YEAR}}', [string]$Context.Year)
    $template = $template.Replace('{{DAY}}', [string]$Context.Day)
    $template.Replace('{{DAY_PADDED}}', $Context.DayPadded)
}
