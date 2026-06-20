$c = [IO.File]::ReadAllText('HANDOFF.md', [Text.Encoding]::UTF8)
$lines = $c.Split([string[]]@("`r`n","`n"), [StringSplitOptions]::None)
for ($i=49; $i -lt 65; $i++) {
    $bytes = [Text.Encoding]::UTF8.GetBytes($lines[$i])
    $hex = ($bytes | ForEach-Object { '{0:X2}' -f $_ }) -join ' '
    Write-Host ("[{0}] {1}" -f $i, $lines[$i])
    Write-Host ("     hex: {0}" -f $hex)
}
