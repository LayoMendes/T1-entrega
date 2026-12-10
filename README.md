# Clínica Veterinária

Trabalho prático da disciplina de Desenvolvimento em C# e .NET Core - Sistemas de Informação (UNIPAM).

**Aluno:** Layo Henrique da Silva Mendes

**Domínio:** Clínica Veterinária

O sistema faz o cadastro de tutores (donos) e dos animais de cada tutor. Um tutor pode ter vários animais e cada animal pertence a um único tutor (relacionamento 1:N).

- **Tutor:** Id, Nome, Telefone, Email, DataCadastro
- **Animal:** Id, Nome, Especie, DataNascimento, Peso, TutorId

## Estrutura do projeto

- `ClinicaVet.Domain` - entidades, interfaces dos repositórios e exceções
- `ClinicaVet.Infrastructure` - DbContext, mapeamentos, migrations e repositórios
- `ClinicaVet.Application` - services com as regras de negócio
- `ClinicaVet.Web` - projeto MVC com as telas (Razor) e a API

## Regras de negócio

Ficam nos services (`TutorService` e `AnimalService`):

1. Não deixa excluir um tutor que tenha animais cadastrados.
2. Não deixa cadastrar dois tutores com o mesmo e-mail.
3. A data de nascimento do animal não pode ser uma data futura.
4. O peso do animal tem que ser maior que zero (e no máximo 1000 kg).

Quando alguma regra é quebrada o service lança uma `BusinessException`. Na tela aparece a mensagem de erro e na API volta 400.

## Como rodar

Precisa ter o .NET 8 SDK e o PostgreSQL instalados. A conexão está no `src/ClinicaVet.Web/appsettings.json`:

```
Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

Se a senha do seu postgres for diferente é só trocar ali.

Na pasta raiz do projeto:

```bash
dotnet tool restore
dotnet ef database update --project src/ClinicaVet.Infrastructure --startup-project src/ClinicaVet.Web
dotnet run --project src/ClinicaVet.Web
```

(se já tiver o dotnet-ef instalado global não precisa do `dotnet tool restore`)

Depois é só abrir:

- Sistema: http://localhost:5080
- Swagger: http://localhost:5080/swagger

## API

| Método | Rota | Retorno |
|---|---|---|
| GET | /api/animais | 200 |
| GET | /api/animais/{id} | 200 ou 404 |
| POST | /api/animais | 201 ou 400 |
| PUT | /api/animais/{id} | 200, 400 ou 404 |
| DELETE | /api/animais/{id} | 204 ou 404 |

Também fiz as mesmas rotas para `/api/tutores`.

### Exemplos

Primeiro precisa ter um tutor cadastrado (pode ser pela tela ou pela API):

POST `/api/tutores`
```json
{
  "nome": "Maria Silva",
  "telefone": "(34) 99999-0000",
  "email": "maria.silva@email.com"
}
```

POST `/api/animais`
```json
{
  "nome": "Rex",
  "especie": "Cão",
  "dataNascimento": "2021-03-15",
  "peso": 18.5,
  "tutorId": 1
}
```

PUT `/api/animais/1`
```json
{
  "nome": "Rex",
  "especie": "Cão",
  "dataNascimento": "2021-03-15",
  "peso": 20.3,
  "tutorId": 1
}
```

Esses exemplos também estão no arquivo `ClinicaVet.http`.
