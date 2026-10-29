# TD1 Bhaskara Mobile

Calculadora de equações do segundo grau desenvolvida em **C# e .NET MAUI**, para **Android e Windows**, como parte do TDE 1 da disciplina de Programação para Dispositivos Móveis.

## Funcionalidades

- Entrada dos coeficientes A, B e C de `ax² + bx + c = 0`.
- Cálculo e exibição de `Δ = b² − 4ac`.
- Delta negativo: informa que a equação não possui raízes reais.
- Delta igual a zero: exibe somente uma raiz real.
- Delta positivo: exibe X1 e X2.
- Validação de campos vazios, entradas inválidas e A igual a zero.
- Suporte a números negativos e decimais com vírgula ou ponto.
- Botão para limpar os campos e resultados.
- Resultado anterior ocultado ao alterar qualquer coeficiente.

Os cálculos funcionam sem conexão com a internet.

## Executar no Visual Studio

1. Clone ou baixe o repositório e extraia todos os arquivos.
2. Abra **TD1-Bhaskara-Mobile.sln** no Visual Studio 2026 com o desenvolvimento .NET MAUI instalado.
3. Aguarde a restauração dos pacotes, que precisa de internet na primeira execução.
4. Defina **BhaskaraApp** como projeto de inicialização.
5. Selecione **Windows Machine**, um emulador Android ou um aparelho Android com depuração USB.
6. Execute com **F5**.

O projeto `Verificacao` contém verificações matemáticas e não deve ser selecionado como aplicativo de inicialização.

### Requisitos

- SDK .NET 10.0.403 ou patch compatível, conforme `global.json`.
- .NET MAUI Controls 10.0.110.
- Para Android: Android SDK, JDK e emulador ou aparelho configurado. Esses componentes podem ser instalados pelo instalador do Visual Studio.

### Caminhos longos no Windows

Mantenha `Directory.Build.props` ao lado da solução. Ele direciona os arquivos gerados para `%TEMP%\TDE1`, usando uma pasta própria para cada projeto/cópia, evitando os erros de caminho longo durante a compilação.

Se a configuração for atualizada com o Visual Studio aberto, feche e reabra a solução e use **Recompilar Solução**. Não é necessário alterar configurações de segurança do Windows.

## Exemplos para testar

| A | B | C | Resultado esperado |
|---:|---:|---:|---|
| 1 | −3 | 2 | Δ = 1; X1 = 2; X2 = 1 |
| 1 | 2 | 1 | Δ = 0; x = −1 |
| 1 | 0 | 1 | Δ = −4; nenhuma raiz real |
| −1 | 3 | −2 | Δ = 1; X1 = 1; X2 = 2 |
| 0,5 | −1,5 | 1 | Δ = 0,25; X1 = 2; X2 = 1 |
| 0 | 2 | 1 | Mensagem para corrigir A |

Teste também campos vazios, letras, a troca entre vírgula e ponto e o botão de limpar. Após um cálculo com duas raízes, calcule uma equação de delta negativo e confira que as raízes anteriores desaparecem.

Não use separador de milhar. Os resultados usam ponto flutuante (`double`) e são exibidos com até dez algarismos significativos; valores muito grandes ou pequenos podem aparecer em notação científica. Valores fora do limite de cálculo são tratados com uma mensagem.

## Organização do código

| Arquivo/pasta | Responsabilidade |
|---|---|
| `BhaskaraApp/MainPage.xaml` | Interface com campos, botões e resultados. |
| `BhaskaraApp/MainPage.xaml.cs` | Validação e atualização da tela. |
| `BhaskaraApp/Calculos.cs` | Conversão de números e cálculo de Bhaskara. |
| `BhaskaraApp/App.xaml` | Cores e estilos. |
| `BhaskaraApp/Platforms/Android` | Configuração Android. |
| `BhaskaraApp/Platforms/Windows` | Configuração Windows. |
| `Verificacao` | Verificações dos mesmos cálculos usados no aplicativo. |

O cálculo das duas raízes usa uma forma algebricamente equivalente à fórmula de Bhaskara para reduzir perda de precisão quando as raízes têm magnitudes muito diferentes. X1 corresponde ao sinal `+` e X2 ao sinal `−` da fórmula.

## Verificações matemáticas

Na raiz do repositório:

```powershell
dotnet run --project Verificacao/Verificacao.csproj
```

## Compilar por linha de comando

```powershell
# Windows
dotnet build BhaskaraApp/BhaskaraApp.csproj -f net10.0-windows10.0.19041.0

# Android: APK de depuração para aparelho ARM64
dotnet build BhaskaraApp/BhaskaraApp.csproj -f net10.0-android -r android-arm64 -p:AndroidBuildApplicationPackage=true -p:AndroidPackageFormats=apk -p:EmbedAssembliesIntoApk=true
```

Os arquivos gerados ficam na pasta de compilação indicada por `Directory.Build.props`.