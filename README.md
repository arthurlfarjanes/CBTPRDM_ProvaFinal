# 📚 CBTPRDM_ProvaFinal - Cadastro de Livros em .NET MAUI com SQLite e GPS

> Prova Final desenvolvida para a disciplina de **CBTPRDM - ADS 671** (Professor: Wellington Tuler Moraes).
> Aplicação multiplataforma desenvolvida em **.NET MAUI** para gerenciamento de livros (CRUD completo), com persistência local em banco de dados **SQLite**, layout estilizado e recurso de geolocalização (GPS) para exibir a posição atual do dispositivo.

## 👨‍💻 Autores

| Nome | Prontuário |
| :--- | :--- |
| **ADRIANO JÚNIOR DE SOUZA ALMEIDA** | CB3030644 |
| **ARTHUR LANZILOTTI FARJANES** | CB3031306 |

## ✨ Funcionalidades

- [x] **CRUD Completo de Livros:** Criação, listagem, edição e exclusão de registros contendo **Nome do Livro**, **Nome do Autor**, **E-mail do Autor** e **ISBN**.
- [x] **Banco de Dados Local (SQLite):** Persistência de dados utilizando `sqlite-net-pcl`, com o arquivo `livros_cbtprdm.db3` salvo automaticamente na raiz do projeto no Windows (e no armazenamento interno do app no Android).
- [x] **Geolocalização (GPS):** Botão dedicado para obter e exibir a localização atual do aparelho (Latitude, Longitude e precisão), além da opção para abrir as coordenadas diretamente no aplicativo de Mapas.
- [x] **Layout Estilizado:** Interface moderna organizada em cards, formulário dedicado para cadastro/edição e feedback visual para lista vazia e confirmações de exclusão.
- [x] **Créditos da Dupla:** Identificação permanente dos autores no rodapé da tela principal.

## 🛠️ Tecnologias Utilizadas

- **Framework:** .NET MAUI (.NET 8.0)
- **Linguagens:** C# e XAML
- **Banco de Dados:** SQLite (`sqlite-net-pcl` e `SQLitePCLRaw.bundle_green`)
- **Recursos Nativos:** .NET MAUI Essentials (`Geolocation`, `Permissions` e `Map`)

## 🚀 Como Executar

1. Clone este repositório em sua máquina local.
2. Abra a solução `CBTPRDM_ProvaFinal.sln` no **Visual Studio 2022**.
3. Na barra superior, selecione o destino de execução desejado: **Windows Machine** (executável local sem MSIX) ou um **Emulador Android**.
4. Clique em **Executar (F5)** ou no botão **Iniciar**.
5. Utilize o botão **+ Novo Livro** para cadastrar registros (ou edite/exclua os itens exibidos na lista).
6. Clique em **Local Atual (GPS)** para autorizar a permissão de localização, visualizar as coordenadas atuais e testar a abertura no mapa.