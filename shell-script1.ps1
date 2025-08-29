$filepath = "./output.txt"

"Hello from Powershell script." | Out-File -FilePath $filepath -Encoding utf8

Write-Host "Wrote Message to $filepath."