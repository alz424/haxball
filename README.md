# HaxBall Performance Launcher

Launcher nativo para Windows 10/11 usando WinForms + Microsoft Edge WebView2.

## Recursos
- Janela própria para jogar HaxBall.
- Perfil de WebView2 dedicado ao launcher.
- Argumentos Chromium para evitar limite artificial de FPS e throttling em segundo plano.
- Aceleração de hardware mantida habilitada.
- Atalhos F11 (tela cheia), Ctrl+R (recarregar), Esc (sair da tela cheia).
- Não injeta código no jogo, não altera arquivos do HaxBall e não promete FPS ilimitado.

## Requisitos
- Windows 10/11 x64.
- .NET 8 SDK para compilar.
- Microsoft Edge WebView2 Runtime (Evergreen). O instalador oficial está em:
  https://developer.microsoft.com/microsoft-edge/webview2/

## Compilar
Abra PowerShell nesta pasta e execute:

```powershell
dotnet restore
dotnet publish .\HaxBallLauncher.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -o .\publish
```

O executável será `publish\HaxBallLauncher.exe`.

O WebView2 Runtime continua sendo um requisito separado. Para distribuição a outros PCs, instale o Evergreen Runtime.

## Nota de desempenho
`--disable-frame-rate-limit` remove um limitador do Chromium, mas não força o HaxBall a renderizar acima do que o jogo, a GPU, o compositor e a tela suportam. Não existe garantia de FPS infinito. O launcher não modifica a lógica interna do HaxBall.
