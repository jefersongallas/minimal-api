using MinimalAPI.Dominio.DTOs;
using MinimalAPI.Dominio.Entidades;
using System.Text.Json;
using System.Text;
using Test.Helpers;
using MinimalAPI.Dominio.ModelViews;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;

namespace Test.Requests;

[TestClass]
public class VeiculoRequestTest
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        Setup.ClassInit(testContext);
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        Setup.ClassCleanup();
    }

    private async Task<string> ObterTokenAsync(string email, string senha)
    {
        var loginDTO = new LoginDTO
        {
            Email = email,
            Senha = senha
        };

        var content = new StringContent(
            JsonSerializer.Serialize(loginDTO),
            System.Text.Encoding.UTF8,
            "application/json");

        var response = await Setup.client.PostAsync("administradores/login", content);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadAsStringAsync();
        var admLogado = JsonSerializer.Deserialize<AdministradorLogado>(
            result,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return admLogado?.Token ?? throw new Exception("Token não retornado");
    }

    [TestMethod]
    public async Task Adm_Deve_Listar_Veiculos()
    {
        var token = await ObterTokenAsync("teste@teste.com", "teste");
        Setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await Setup.client.GetAsync("veiculos");
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [TestMethod]
    public async Task Editor_Deve_Listar_Veiculos()
    {
        var token = await ObterTokenAsync("editor@teste.com", "teste");
        Setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await Setup.client.GetAsync("veiculos");
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [TestMethod]
    public async Task Adm_Deve_Criar_Veiculo()
    {
        var token = await ObterTokenAsync("teste@teste.com", "teste");
        Setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var veiculoDTO = new VeiculoDTO
        {
            Nome = "Corolla",
            Marca = "Toyota",
            Ano = 2022
        };

        var response = await Setup.client.PostAsJsonAsync("veiculos", veiculoDTO);
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
    }

    [TestMethod]
    public async Task Editor_Deve_Criar_Veiculo()
    {
        var token = await ObterTokenAsync("editor@teste.com", "teste");
        Setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var veiculoDTO = new VeiculoDTO
        {
            Nome = "Fiesta",
            Marca = "Ford",
            Ano = 2021
        };

        var response = await Setup.client.PostAsJsonAsync("veiculos", veiculoDTO);
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
    }

    [TestMethod]
    public async Task Adm_Deve_Atualizar_Veiculo()
    {
        var token = await ObterTokenAsync("teste@teste.com", "teste");
        Setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var veiculoDTO = new VeiculoDTO
        {
            Nome = "Onix Plus",
            Marca = "Chevrolet",
            Ano = 2023
        };

        var response = await Setup.client.PutAsJsonAsync("veiculos/1", veiculoDTO);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [TestMethod]
    public async Task Editor_Nao_Deve_Atualizar_Veiculo()
    {
        var token = await ObterTokenAsync("editor@teste.com", "teste");
        Setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var veiculoDTO = new VeiculoDTO
        {
            Nome = "Onix Plus",
            Marca = "Chevrolet",
            Ano = 2023
        };

        var response = await Setup.client.PutAsJsonAsync("veiculos/1", veiculoDTO);
        Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [TestMethod]
    public async Task Adm_Deve_Deletar_Veiculo()
    {
        var token = await ObterTokenAsync("teste@teste.com", "teste");
        Setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await Setup.client.DeleteAsync("veiculos/2");
        Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
    }

    [TestMethod]
    public async Task Editor_Nao_Deve_Deletar_Veiculo()
    {
        var token = await ObterTokenAsync("editor@teste.com", "teste");
        Setup.client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await Setup.client.DeleteAsync("veiculos/1");
        Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
