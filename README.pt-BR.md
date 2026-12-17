**Idiomas:** [Русский](README.md) · [English](README.en.md) · [Español](README.es.md) · **Português (BR)** · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Türkçe](README.tr.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md)

# Hvosty

Aplicativo em segundo plano para Windows que lembra o que ficou pela metade: arquivos baixados e nunca abertos. Ele observa em silêncio a pasta de downloads e, uma vez ao dia (18:00 por padrão), mostra uma lista para revisão. Para cada arquivo:

- **Abrir** — executar o arquivo e tirá-lo da lista;
- **Lixeira** — enviar para a lixeira (reversível, sem confirmações);
- **Amanhã** — adiar para a próxima revisão;
- **Não é pendente** — nunca mais lembrar deste arquivo.

Princípio: melhor deixar de mostrar um pendente real do que exibir um falso.
Todos os dados ficam neste computador (`%LOCALAPPDATA%\Hvosty`); nada é enviado para fora.
A interface está disponível em 10 idiomas e segue automaticamente o idioma do Windows.

## Como um pendente é detectado

- o arquivo foi baixado há mais de 24 horas e o tamanho não mudou desde então;
- depois de baixado, nunca foi aberto nem alterado (NTFS LastAccess);
- não é pendente: downloads incompletos (`.crdownload`, `.part`, `Unconfirmed *`),
  arquivos vazios, atalhos, arquivos ocultos e do sistema, placeholders do OneDrive;
- se o volume não atualiza a data de acesso, o aplicativo não arrisca e não mostra nada.

## Compilação

É necessário o SDK do .NET 10.

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

Binário pronto: `publish/Hvosty.exe` (arquivo único, sem instalação) — ou baixe na
[página de releases](https://github.com/freet371/hvosty/releases) (v0.2.0 ou mais recente).

## Execução

```
Hvosty.exe                    — roda em segundo plano, ícone na bandeja
Hvosty.exe --review           — mostra a revisão imediatamente
Hvosty.exe --settings <caminho> — usa outro arquivo de configuração
```

Configurações: `%LOCALAPPDATA%\Hvosty\settings.json` (horário da revisão, limites de idade).
A inicialização automática fica na caixinha do menu do ícone da bandeja.
Idioma da interface: `"Language": "auto"` por padrão (segue o idioma do Windows);
pode ser definido: ru, en, es, pt-BR, fr, de, it, tr, zh-CN, ja.
O idioma pode ser alterado diretamente no menu do ícone da bandeja → **Idioma** (muda na hora, sem reiniciar).

## Teste E2E em uma pasta de teste

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

O script imprime o comando pronto com `--settings`, um diretório de estado isolado
(`%LOCALAPPDATA%\Hvosty-test`) e a lista esperada de pendentes.
