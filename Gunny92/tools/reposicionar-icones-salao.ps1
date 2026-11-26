Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

[System.Windows.Forms.Application]::EnableVisualStyles()

$gameRoot = Split-Path -Parent $PSScriptRoot
$xmlDirectory = Join-Path $gameRoot 'Flash\ui\spain\xml'
$stylePath = Join-Path $xmlDirectory 'xml\xml\ddthallIcon.xml'
$packagePath = Join-Path $xmlDirectory 'xml.png'
$sourcePath = Join-Path $gameRoot 'flashbaseSrc\src\hall\HallStateView.as'
$stageWidth = 1000
$stageHeight = 600

if (!(Test-Path -LiteralPath $stylePath) -or !(Test-Path -LiteralPath $packagePath) -or !(Test-Path -LiteralPath $sourcePath)) {
    [System.Windows.Forms.MessageBox]::Show(
        "Não encontrei todos os arquivos do cliente em:`r`n$gameRoot",
        'Editor de ícones',
        [System.Windows.Forms.MessageBoxButtons]::OK,
        [System.Windows.Forms.MessageBoxIcon]::Error
    ) | Out-Null
    exit 1
}

$styleXml = [System.Xml.XmlDocument]::new()
$styleXml.Load($stylePath)
$eventPoint = $styleXml.SelectSingleNode('//custom[@stylename="hallIcon.hallRightIconViewPos"]')
$farmPoint = $styleXml.SelectSingleNode('//custom[@stylename="hallIcon.farmIconPos"]')
$sourceText = [System.IO.File]::ReadAllText($sourcePath)
$scaleMatch = [regex]::Match($sourceText, 'private\s+static\s+const\s+EVENT_ICON_SCALE:Number\s*=\s*([\d.]+)\s*;')

if (!$eventPoint -or !$farmPoint -or !$scaleMatch.Success) {
    [System.Windows.Forms.MessageBox]::Show(
        "Os pontos de posição ou a escala não foram encontrados. Nenhum arquivo foi alterado.",
        'Editor de ícones',
        [System.Windows.Forms.MessageBoxButtons]::OK,
        [System.Windows.Forms.MessageBoxIcon]::Error
    ) | Out-Null
    exit 1
}

$state = @{
    EventX = [int]$eventPoint.GetAttribute('x')
    EventY = [int]$eventPoint.GetAttribute('y')
    FarmX = [int]$farmPoint.GetAttribute('x')
    FarmY = [int]$farmPoint.GetAttribute('y')
    Scale = [int][math]::Round(([double]::Parse($scaleMatch.Groups[1].Value, [cultureinfo]::InvariantCulture) * 100))
    DragTarget = ''
    DragX = 0
    DragY = 0
    Background = $null
}

$form = New-Object System.Windows.Forms.Form
$form.Text = 'Reposicionar ícones do salão'
$form.StartPosition = 'CenterScreen'
$form.ClientSize = New-Object System.Drawing.Size(1320, 770)
$form.MinimumSize = New-Object System.Drawing.Size(1100, 700)
$form.Font = New-Object System.Drawing.Font('Segoe UI', 9)

$preview = New-Object System.Windows.Forms.Panel
$preview.Location = New-Object System.Drawing.Point(20, 20)
$preview.Size = New-Object System.Drawing.Size(960, 576)
$preview.BorderStyle = [System.Windows.Forms.BorderStyle]::FixedSingle
$preview.Anchor = [System.Windows.Forms.AnchorStyles]::Top -bor [System.Windows.Forms.AnchorStyles]::Bottom -bor [System.Windows.Forms.AnchorStyles]::Left -bor [System.Windows.Forms.AnchorStyles]::Right
$preview.BackColor = [System.Drawing.Color]::FromArgb(28, 35, 44)
$form.Controls.Add($preview)

$sidebar = New-Object System.Windows.Forms.Panel
$sidebar.Location = New-Object System.Drawing.Point(1000, 20)
$sidebar.Size = New-Object System.Drawing.Size(300, 730)
$sidebar.Anchor = [System.Windows.Forms.AnchorStyles]::Top -bor [System.Windows.Forms.AnchorStyles]::Right -bor [System.Windows.Forms.AnchorStyles]::Bottom
$form.Controls.Add($sidebar)

$help = New-Object System.Windows.Forms.Label
$help.Location = New-Object System.Drawing.Point(4, 4)
$help.Size = New-Object System.Drawing.Size(288, 70)
$help.Text = 'Arraste os blocos na prévia ou ajuste X/Y. As posições usam o palco do jogo (1000 x 600).'
$help.AutoSize = $false
$sidebar.Controls.Add($help)

$loadImage = New-Object System.Windows.Forms.Button
$loadImage.Location = New-Object System.Drawing.Point(4, 80)
$loadImage.Size = New-Object System.Drawing.Size(288, 34)
$loadImage.Text = 'Carregar captura do salão...'
$sidebar.Controls.Add($loadImage)

function New-CoordinateInput {
    param(
        [string]$LabelText,
        [int]$Top,
        [int]$Maximum,
        [int]$InitialValue
    )

    $label = New-Object System.Windows.Forms.Label
    $label.Location = New-Object System.Drawing.Point(4, $Top)
    $label.Size = New-Object System.Drawing.Size(180, 22)
    $label.Text = $LabelText
    $sidebar.Controls.Add($label)

    $input = New-Object System.Windows.Forms.NumericUpDown
    $input.Location = [System.Drawing.Point]::new(190, ($Top - 2))
    $input.Size = New-Object System.Drawing.Size(98, 24)
    $input.Minimum = 0
    $input.Maximum = $Maximum
    $input.Value = [math]::Min($Maximum, [math]::Max(0, $InitialValue))
    $sidebar.Controls.Add($input)
    return $input
}

$eventHeader = New-Object System.Windows.Forms.Label
$eventHeader.Location = New-Object System.Drawing.Point(4, 132)
$eventHeader.Size = New-Object System.Drawing.Size(288, 24)
$eventHeader.Font = New-Object System.Drawing.Font('Segoe UI', 10, [System.Drawing.FontStyle]::Bold)
$eventHeader.Text = 'Guerra / eventos (âncora direita)'
$sidebar.Controls.Add($eventHeader)
$eventX = New-CoordinateInput 'X' 164 $stageWidth $state.EventX
$eventY = New-CoordinateInput 'Y' 194 $stageHeight $state.EventY

$farmHeader = New-Object System.Windows.Forms.Label
$farmHeader.Location = New-Object System.Drawing.Point(4, 238)
$farmHeader.Size = New-Object System.Drawing.Size(288, 24)
$farmHeader.Font = New-Object System.Drawing.Font('Segoe UI', 10, [System.Drawing.FontStyle]::Bold)
$farmHeader.Text = 'Fazenda (canto superior esquerdo)'
$sidebar.Controls.Add($farmHeader)
$farmX = New-CoordinateInput 'X' 270 $stageWidth $state.FarmX
$farmY = New-CoordinateInput 'Y' 300 $stageHeight $state.FarmY

$scaleLabel = New-Object System.Windows.Forms.Label
$scaleLabel.Location = New-Object System.Drawing.Point(4, 344)
$scaleLabel.Size = New-Object System.Drawing.Size(180, 22)
$scaleLabel.Text = 'Escala dos dois ícones (%)'
$sidebar.Controls.Add($scaleLabel)
$scaleInput = New-Object System.Windows.Forms.NumericUpDown
$scaleInput.Location = New-Object System.Drawing.Point(190, 342)
$scaleInput.Size = New-Object System.Drawing.Size(98, 24)
$scaleInput.Minimum = 50
$scaleInput.Maximum = 120
$scaleInput.Value = [math]::Min(120, [math]::Max(50, $state.Scale))
$sidebar.Controls.Add($scaleInput)

$resetButton = New-Object System.Windows.Forms.Button
$resetButton.Location = New-Object System.Drawing.Point(4, 386)
$resetButton.Size = New-Object System.Drawing.Size(288, 34)
$resetButton.Text = 'Recarregar posições salvas'
$sidebar.Controls.Add($resetButton)

$status = New-Object System.Windows.Forms.Label
$status.Location = New-Object System.Drawing.Point(4, 434)
$status.Size = New-Object System.Drawing.Size(288, 104)
$status.ForeColor = [System.Drawing.Color]::FromArgb(70, 70, 70)
$status.Text = 'Dica: carregue uma captura para comparar os botões com o salão.'
$sidebar.Controls.Add($status)

$applyButton = New-Object System.Windows.Forms.Button
$applyButton.Location = New-Object System.Drawing.Point(4, 556)
$applyButton.Size = New-Object System.Drawing.Size(288, 46)
$applyButton.Text = 'Salvar posições nos arquivos'
$applyButton.BackColor = [System.Drawing.Color]::FromArgb(35, 118, 78)
$applyButton.ForeColor = [System.Drawing.Color]::White
$applyButton.FlatStyle = [System.Windows.Forms.FlatStyle]::Flat
$sidebar.Controls.Add($applyButton)

$scaleLabel2 = New-Object System.Windows.Forms.Label
$scaleLabel2.Location = New-Object System.Drawing.Point(4, 612)
$scaleLabel2.Size = New-Object System.Drawing.Size(288, 96)
$scaleLabel2.Text = 'O editor guarda backups e atualiza o XML publicado. A nova posição da Fazenda no jogo exige recompilar/publicar o SWF hall.'
$scaleLabel2.AutoSize = $false
$sidebar.Controls.Add($scaleLabel2)

function Get-PreviewScale {
    return [math]::Min(($preview.ClientSize.Width / $stageWidth), ($preview.ClientSize.Height / $stageHeight))
}

function Get-EventBounds {
    $factor = $state.Scale / 100.0
    $width = 210 * $factor
    $height = 78 * $factor
    return @{
        X = $state.EventX - $width
        Y = $state.EventY
        Width = $width
        Height = $height
    }
}

function Get-FarmBounds {
    $size = 78 * ($state.Scale / 100.0)
    return @{
        X = $state.FarmX
        Y = $state.FarmY
        Width = $size
        Height = $size
    }
}

function New-RoundedPath {
    param(
        [System.Drawing.RectangleF]$Rectangle,
        [single]$Radius
    )

    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $diameter = [math]::Min(($Radius * 2), [math]::Min($Rectangle.Width, $Rectangle.Height))
    $arc = New-Object System.Drawing.SizeF($diameter, $diameter)
    $path.AddArc($Rectangle.X, $Rectangle.Y, $arc.Width, $arc.Height, 180, 90)
    $path.AddArc(($Rectangle.Right - $arc.Width), $Rectangle.Y, $arc.Width, $arc.Height, 270, 90)
    $path.AddArc(($Rectangle.Right - $arc.Width), ($Rectangle.Bottom - $arc.Height), $arc.Width, $arc.Height, 0, 90)
    $path.AddArc($Rectangle.X, ($Rectangle.Bottom - $arc.Height), $arc.Width, $arc.Height, 90, 90)
    $path.CloseFigure()
    return $path
}

$preview.Add_Paint({
    param($sender, $eventArgs)

    $graphics = $eventArgs.Graphics
    $factor = Get-PreviewScale
    $offsetX = ($preview.ClientSize.Width - ($stageWidth * $factor)) / 2
    $offsetY = ($preview.ClientSize.Height - ($stageHeight * $factor)) / 2
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $graphics.Clear([System.Drawing.Color]::FromArgb(28, 35, 44))

    $stageRect = New-Object System.Drawing.RectangleF($offsetX, $offsetY, ($stageWidth * $factor), ($stageHeight * $factor))
    if ($state.Background) {
        $graphics.DrawImage($state.Background, $stageRect)
        $shade = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(35, 0, 0, 0))
        $graphics.FillRectangle($shade, $stageRect)
        $shade.Dispose()
    } else {
        $stageBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(43, 53, 65))
        $graphics.FillRectangle($stageBrush, $stageRect)
        $stageBrush.Dispose()
    }

    $gridPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(35, 220, 230, 240), 1)
    for ($x = 0; $x -le $stageWidth; $x += 100) {
        $px = $offsetX + ($x * $factor)
        $graphics.DrawLine($gridPen, [single]$px, [single]$offsetY, [single]$px, [single]($offsetY + ($stageHeight * $factor)))
    }
    for ($y = 0; $y -le $stageHeight; $y += 100) {
        $py = $offsetY + ($y * $factor)
        $graphics.DrawLine($gridPen, [single]$offsetX, [single]$py, [single]($offsetX + ($stageWidth * $factor)), [single]$py)
    }
    $gridPen.Dispose()

    $eventBounds = Get-EventBounds
    $eventRect = New-Object System.Drawing.RectangleF(
        ($offsetX + ($eventBounds.X * $factor)),
        ($offsetY + ($eventBounds.Y * $factor)),
        ($eventBounds.Width * $factor),
        ($eventBounds.Height * $factor)
    )
    $eventFill = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(215, 54, 111, 177))
    $eventBorder = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 190, 225, 255), 2)
    $eventPath = New-RoundedPath $eventRect ([single](8 * $factor))
    $graphics.FillPath($eventFill, $eventPath)
    $graphics.DrawPath($eventBorder, $eventPath)
    $labelFont = New-Object System.Drawing.Font('Segoe UI', [single](12 * $factor), [System.Drawing.FontStyle]::Bold)
    $graphics.DrawString('GUERRA / EVENTOS', $labelFont, [System.Drawing.Brushes]::White, ($eventRect.X + 8), ($eventRect.Y + 7))
    $anchorX = $offsetX + ($state.EventX * $factor)
    $anchorY = $offsetY + ($state.EventY * $factor)
    $anchorPen = New-Object System.Drawing.Pen([System.Drawing.Color]::White, 1)
    $graphics.DrawLine($anchorPen, [single]($anchorX - 6), [single]$anchorY, [single]($anchorX + 6), [single]$anchorY)
    $graphics.DrawLine($anchorPen, [single]$anchorX, [single]($anchorY - 6), [single]$anchorX, [single]($anchorY + 6))
    $graphics.DrawString(("X {0}, Y {1}" -f $state.EventX, $state.EventY), $labelFont, [System.Drawing.Brushes]::White, ($eventRect.X + 8), ($eventRect.Bottom - 24))
    $eventFill.Dispose()
    $eventBorder.Dispose()
    $eventPath.Dispose()
    $anchorPen.Dispose()
    $labelFont.Dispose()

    $farmBounds = Get-FarmBounds
    $farmRect = New-Object System.Drawing.RectangleF(
        ($offsetX + ($farmBounds.X * $factor)),
        ($offsetY + ($farmBounds.Y * $factor)),
        ($farmBounds.Width * $factor),
        ($farmBounds.Height * $factor)
    )
    $farmFill = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(225, 58, 135, 80))
    $farmBorder = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 200, 245, 180), 2)
    $graphics.FillEllipse($farmFill, $farmRect)
    $graphics.DrawEllipse($farmBorder, $farmRect)
    $farmFont = New-Object System.Drawing.Font('Segoe UI', [single](11 * $factor), [System.Drawing.FontStyle]::Bold)
    $graphics.DrawString('FAZENDA', $farmFont, [System.Drawing.Brushes]::White, ($farmRect.X + 3), ($farmRect.Y + ($farmRect.Height / 2) - 8))
    $graphics.DrawString(("X {0}, Y {1}" -f $state.FarmX, $state.FarmY), $farmFont, [System.Drawing.Brushes]::White, ($farmRect.X - 2), ($farmRect.Bottom + 3))
    $farmFill.Dispose()
    $farmBorder.Dispose()
    $farmFont.Dispose()

    $graphics.DrawRectangle([System.Drawing.Pens]::White, $stageRect.X, $stageRect.Y, $stageRect.Width, $stageRect.Height)
})

$eventX.Add_ValueChanged({ $state.EventX = [int]$eventX.Value; $preview.Invalidate() })
$eventY.Add_ValueChanged({ $state.EventY = [int]$eventY.Value; $preview.Invalidate() })
$farmX.Add_ValueChanged({ $state.FarmX = [int]$farmX.Value; $preview.Invalidate() })
$farmY.Add_ValueChanged({ $state.FarmY = [int]$farmY.Value; $preview.Invalidate() })
$scaleInput.Add_ValueChanged({ $state.Scale = [int]$scaleInput.Value; $preview.Invalidate() })

$preview.Add_MouseDown({
    param($sender, $eventArgs)

    if ($eventArgs.Button -ne [System.Windows.Forms.MouseButtons]::Left) {
        return
    }

    $factor = Get-PreviewScale
    $offsetX = ($preview.ClientSize.Width - ($stageWidth * $factor)) / 2
    $offsetY = ($preview.ClientSize.Height - ($stageHeight * $factor)) / 2
    $x = ($eventArgs.X - $offsetX) / $factor
    $y = ($eventArgs.Y - $offsetY) / $factor
    $eventBounds = Get-EventBounds
    $farmBounds = Get-FarmBounds

    if ($x -ge $farmBounds.X -and $x -le ($farmBounds.X + $farmBounds.Width) -and $y -ge $farmBounds.Y -and $y -le ($farmBounds.Y + $farmBounds.Height)) {
        $state.DragTarget = 'Farm'
    } elseif ($x -ge $eventBounds.X -and $x -le ($eventBounds.X + $eventBounds.Width) -and $y -ge $eventBounds.Y -and $y -le ($eventBounds.Y + $eventBounds.Height)) {
        $state.DragTarget = 'Event'
    } else {
        $state.DragTarget = ''
    }
    $state.DragX = [int][math]::Round($x)
    $state.DragY = [int][math]::Round($y)
})

$preview.Add_MouseMove({
    param($sender, $eventArgs)

    if (!$state.DragTarget -or $eventArgs.Button -ne [System.Windows.Forms.MouseButtons]::Left) {
        return
    }

    $factor = Get-PreviewScale
    $offsetX = ($preview.ClientSize.Width - ($stageWidth * $factor)) / 2
    $offsetY = ($preview.ClientSize.Height - ($stageHeight * $factor)) / 2
    $x = [int][math]::Round(($eventArgs.X - $offsetX) / $factor)
    $y = [int][math]::Round(($eventArgs.Y - $offsetY) / $factor)
    $deltaX = $x - $state.DragX
    $deltaY = $y - $state.DragY

    if ($state.DragTarget -eq 'Event') {
        $eventX.Value = [math]::Min($stageWidth, [math]::Max(0, ($state.EventX + $deltaX)))
        $eventY.Value = [math]::Min($stageHeight, [math]::Max(0, ($state.EventY + $deltaY)))
    } else {
        $farmX.Value = [math]::Min($stageWidth, [math]::Max(0, ($state.FarmX + $deltaX)))
        $farmY.Value = [math]::Min($stageHeight, [math]::Max(0, ($state.FarmY + $deltaY)))
    }
    $state.DragX = $x
    $state.DragY = $y
})
$preview.Add_MouseUp({ $state.DragTarget = '' })

$loadImage.Add_Click({
    $dialog = New-Object System.Windows.Forms.OpenFileDialog
    $dialog.Filter = 'Imagens|*.png;*.jpg;*.jpeg;*.bmp|Todos os arquivos|*.*'
    $dialog.Title = 'Selecione uma captura do salão'
    if ($dialog.ShowDialog() -eq [System.Windows.Forms.DialogResult]::OK) {
        try {
            $newImage = [System.Drawing.Image]::FromFile($dialog.FileName)
            if ($state.Background) {
                $state.Background.Dispose()
            }
            $state.Background = New-Object System.Drawing.Bitmap($newImage)
            $newImage.Dispose()
            $status.Text = 'Captura carregada. Arraste os blocos para comparar as posições.'
            $preview.Invalidate()
        } catch {
            [System.Windows.Forms.MessageBox]::Show(
                "Não foi possível abrir a imagem:`r`n$($_.Exception.Message)",
                'Editor de ícones',
                [System.Windows.Forms.MessageBoxButtons]::OK,
                [System.Windows.Forms.MessageBoxIcon]::Error
            ) | Out-Null
        }
    }
    $dialog.Dispose()
})

$resetButton.Add_Click({
    try {
        $styleXml.Load($stylePath)
        $eventPoint = $styleXml.SelectSingleNode('//custom[@stylename="hallIcon.hallRightIconViewPos"]')
        $farmPoint = $styleXml.SelectSingleNode('//custom[@stylename="hallIcon.farmIconPos"]')
        $currentSource = [System.IO.File]::ReadAllText($sourcePath)
        $currentScale = [regex]::Match($currentSource, 'private\s+static\s+const\s+EVENT_ICON_SCALE:Number\s*=\s*([\d.]+)\s*;')
        if (!$eventPoint -or !$farmPoint -or !$currentScale.Success) {
            throw 'Não foi possível reler as posições salvas.'
        }
        $eventX.Value = [int]$eventPoint.GetAttribute('x')
        $eventY.Value = [int]$eventPoint.GetAttribute('y')
        $farmX.Value = [int]$farmPoint.GetAttribute('x')
        $farmY.Value = [int]$farmPoint.GetAttribute('y')
        $scaleInput.Value = [int][math]::Round(([double]::Parse($currentScale.Groups[1].Value, [cultureinfo]::InvariantCulture) * 100))
        $status.Text = 'Posições recarregadas dos arquivos.'
    } catch {
        [System.Windows.Forms.MessageBox]::Show(
            $_.Exception.Message,
            'Editor de ícones',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Error
        ) | Out-Null
    }
})

$applyButton.Add_Click({
    $confirmation = [System.Windows.Forms.MessageBox]::Show(
        "Salvar estas posições no código-fonte e atualizar o pacote XML do jogo?`r`n`r`nSerão criados backups antes da alteração.",
        'Confirmar posições',
        [System.Windows.Forms.MessageBoxButtons]::YesNo,
        [System.Windows.Forms.MessageBoxIcon]::Question
    )
    if ($confirmation -ne [System.Windows.Forms.DialogResult]::Yes) {
        return
    }

    $timestamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $styleBackup = "$stylePath.before-reposition-$timestamp.bak"
    $sourceBackup = "$sourcePath.before-reposition-$timestamp.bak"
    $packageBackup = "$packagePath.before-reposition-$timestamp.bak"
    $styleChanged = $false
    $sourceChanged = $false
    $packageRebuilt = $false

    try {
        Copy-Item -LiteralPath $stylePath -Destination $styleBackup -ErrorAction Stop
        Copy-Item -LiteralPath $sourcePath -Destination $sourceBackup -ErrorAction Stop
        Copy-Item -LiteralPath $packagePath -Destination $packageBackup -ErrorAction Stop

        $styleText = [System.IO.File]::ReadAllText($stylePath)
        foreach ($point in @(
            @{ Name = 'hallIcon.hallRightIconViewPos'; X = [int]$eventX.Value; Y = [int]$eventY.Value },
            @{ Name = 'hallIcon.farmIconPos'; X = [int]$farmX.Value; Y = [int]$farmY.Value }
        )) {
            $escapedName = [regex]::Escape($point.Name)
            $pattern = '<custom\b(?=[^>]*\bstylename\s*=\s*["'']' + $escapedName + '["''])[^>]*/>'
            $match = [regex]::Match($styleText, $pattern)
            if (!$match.Success) {
                throw "Ponto XML não encontrado: $($point.Name)"
            }
            $tag = $match.Value
            $tag = [regex]::Replace($tag, '(\bx\s*=\s*["''])[^"'']*(["''])', ('${1}' + $point.X + '${2}'), 1)
            $tag = [regex]::Replace($tag, '(\by\s*=\s*["''])[^"'']*(["''])', ('${1}' + $point.Y + '${2}'), 1)
            $styleText = $styleText.Substring(0, $match.Index) + $tag + $styleText.Substring($match.Index + $match.Length)
        }
        [System.IO.File]::WriteAllText($stylePath, $styleText, (New-Object System.Text.UTF8Encoding($false)))
        $styleChanged = $true

        $sourceText = [System.IO.File]::ReadAllText($sourcePath)
        $updatedScale = ($scaleInput.Value / 100.0).ToString('0.00', [cultureinfo]::InvariantCulture)
        $updatedSource = [regex]::Replace(
            $sourceText,
            'private\s+static\s+const\s+EVENT_ICON_SCALE:Number\s*=\s*[\d.]+\s*;',
            "private static const EVENT_ICON_SCALE:Number = $updatedScale;",
            1
        )
        if ($updatedSource -eq $sourceText) {
            throw 'Não foi possível atualizar a escala no código-fonte.'
        }
        [System.IO.File]::WriteAllText($sourcePath, $updatedSource, (New-Object System.Text.UTF8Encoding($false)))
        $sourceChanged = $true

        $packageRebuilt = $true
        Push-Location $xmlDirectory
        try {
            & (Join-Path $xmlDirectory 'build.bat')
            if ($LASTEXITCODE -ne 0) {
                throw "A criação do pacote XML falhou (código $LASTEXITCODE)."
            }
        } finally {
            Pop-Location
        }
        $archive = [System.IO.Compression.ZipFile]::OpenRead($packagePath)
        try {
            $entry = $archive.GetEntry('xml/xml/ddthallIcon.xml')
            if (!$entry) {
                throw 'O pacote XML atualizado não contém ddthallIcon.xml.'
            }
            $reader = New-Object System.IO.StreamReader($entry.Open())
            try {
                $packagedXml = [System.Xml.XmlDocument]::new()
                $packagedXml.LoadXml($reader.ReadToEnd())
            } finally {
                $reader.Dispose()
            }
        } finally {
            $archive.Dispose()
        }

        $status.Text = "Salvo. Backups:`r`n$styleBackup`r`n$sourceBackup`r`n$packageBackup`r`n`r`nRecompile/publique o SWF hall para atualizar a Fazenda no jogo."
        [System.Windows.Forms.MessageBox]::Show(
            "Posições salvas e pacote XML validado.`r`n`r`nA posição da Fazenda passa a valer no jogo após recompilar/publicar o SWF hall.",
            'Posições salvas',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Information
        ) | Out-Null
    } catch {
        if ($styleChanged -and (Test-Path -LiteralPath $styleBackup)) {
            Copy-Item -LiteralPath $styleBackup -Destination $stylePath -Force
        }
        if ($sourceChanged -and (Test-Path -LiteralPath $sourceBackup)) {
            Copy-Item -LiteralPath $sourceBackup -Destination $sourcePath -Force
        }
        if ($packageRebuilt -and (Test-Path -LiteralPath $packageBackup)) {
            Copy-Item -LiteralPath $packageBackup -Destination $packagePath -Force
        }
        $status.Text = "Falha ao salvar: $($_.Exception.Message)"
        [System.Windows.Forms.MessageBox]::Show(
            "Não foi possível salvar as posições. Os arquivos alterados foram restaurados quando necessário.`r`n`r`n$($_.Exception.Message)",
            'Erro ao salvar',
            [System.Windows.Forms.MessageBoxButtons]::OK,
            [System.Windows.Forms.MessageBoxIcon]::Error
        ) | Out-Null
    }
})

$form.Add_FormClosing({
    if ($state.Background) {
        $state.Background.Dispose()
    }
})

[void]$form.ShowDialog()
